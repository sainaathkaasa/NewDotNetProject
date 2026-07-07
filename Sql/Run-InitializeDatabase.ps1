param(
    [string] $Server = "DESKTOP-TB3I824",
    [string] $UserId = "sa",
    [string] $Password = "admin@123",
    [string] $ScriptPath = "$PSScriptRoot\InitializeDatabase.sql"
)

$ErrorActionPreference = "Stop"

$connectionString = "Data Source=$Server;Initial Catalog=master;User ID=$UserId;Password=$Password;Encrypt=True;TrustServerCertificate=True;"
$script = Get-Content -Path $ScriptPath -Raw
$batches = [regex]::Split($script, "(?im)^\s*GO\s*;?\s*$") |
    Where-Object { -not [string]::IsNullOrWhiteSpace($_) }

$connection = [System.Data.SqlClient.SqlConnection]::new($connectionString)
$connection.Open()

try {
    foreach ($batch in $batches) {
        $command = $connection.CreateCommand()
        $command.CommandTimeout = 120
        $command.CommandText = $batch
        [void] $command.ExecuteNonQuery()
    }

    Write-Host "NewDotNetDB, student-management tables, indexes, seed data, and stored procedures are ready."
}
finally {
    $connection.Dispose()
}
