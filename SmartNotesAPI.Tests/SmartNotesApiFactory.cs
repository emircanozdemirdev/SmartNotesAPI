using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SmartNotesAPI.Tests;

public class SmartNotesApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"smartnotes_test_{Guid.NewGuid():N}.db");
        builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data Source={dbPath}");
    }
}
