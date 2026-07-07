using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using NewDotNetRandomProject.Caching;
using NewDotNetRandomProject.Data;
using NewDotNetRandomProject.Logging;
using NewDotNetRandomProject.Middleware;
using NewDotNetRandomProject.Repositories;
using NewDotNetRandomProject.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddScoped<ControllerActionLoggingFilter>();
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ControllerActionLoggingFilter>();
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Student Management API",
        Version = "v1",
        Description = "Industrial-style .NET 8 API with Dapper, SQL Server stored procedures, JWT roles, logging, and middleware."
    });

    options.CustomSchemaIds(type => type.FullName?.Replace("+", "."));

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the JWT token returned by /api/auth/login."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
builder.Services.AddSingleton<IDatabaseInitializer, SqlServerDatabaseInitializer>();
builder.Services.Configure<CacheOptions>(builder.Configuration.GetSection("Cache"));

var cacheOptions = builder.Configuration.GetSection("Cache").Get<CacheOptions>() ?? new CacheOptions();
if (cacheOptions.Provider.Equals("Redis", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = cacheOptions.RedisConnectionString;
        options.InstanceName = cacheOptions.InstanceName;
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

var activeCacheProvider = cacheOptions.Provider.Equals("Redis", StringComparison.OrdinalIgnoreCase)
    ? "Redis"
    : "Memory";
Log.Information("Cache provider: {CacheProvider}", activeCacheProvider);

builder.Services.AddScoped<ICacheService, DistributedCacheService>();
builder.Services.AddLoggedScoped<IUserRepository, UserRepository>();
builder.Services.AddLoggedScoped<IStudentRepository, StudentRepository>();
builder.Services.AddLoggedScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddLoggedScoped<IFeeRepository, FeeRepository>();
builder.Services.AddLoggedScoped<IAuthService, AuthService>();
builder.Services.AddLoggedScoped<IPasswordHasher, PasswordHasher>();

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("JWT settings are missing.");

builder.Services.AddSingleton(jwtOptions);
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("TeacherOnly", policy => policy.RequireRole("Teacher"));
    options.AddPolicy("StudentOnly", policy => policy.RequireRole("Student"));
});

builder.Services.AddProblemDetails();

var app = builder.Build();

await app.Services.GetRequiredService<IDatabaseInitializer>().InitializeAsync();

app.UseSerilogRequestLogging();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

        if (exception is not null)
        {
            logger.LogError(exception, "Unhandled exception while processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path);
        }

        var statusCode = ExceptionResponseMapper.GetStatusCode(exception);

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = statusCode,
            Title = ExceptionResponseMapper.GetTitle(statusCode),
            Detail = ExceptionResponseMapper.GetDetail(exception, statusCode, app.Environment.IsDevelopment()),
            Instance = context.Request.Path
        });
    });
});

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseMiddleware<RequestTimingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
