using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TemplateDotNetProject.Domain.Interfaces;

namespace TemplateDotNetProject.IntegrationTests.Fixtures;

public class TemplateDotNetProjectApplicationFactory : WebApplicationFactory<Program>
{
    private readonly FakeEmailService _email;

    public TemplateDotNetProjectApplicationFactory(FakeEmailService email)
    {
        _email = email;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IEmailService>();
            services.AddSingleton<IEmailService>(_email);
        });
    }
}
