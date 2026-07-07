namespace NewDotNetRandomProject.Data;

public interface IDatabaseInitializer
{
    Task InitializeAsync();
}
