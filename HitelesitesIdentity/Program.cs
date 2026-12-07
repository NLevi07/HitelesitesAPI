using HitelesitesIdentity.Models;
using Microsoft.EntityFrameworkCore;
using HitelesitesIdentity;



public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<HitelesitContext>(options =>
        {
            string connstr = builder.Configuration.GetConnectionString("HitelesitConnection");
            options.UseMySQL(connstr);
        });
        builder.Services.AddIdentityServer(options =>
        {
            options.IssuerUri = "http://localhost:5000"; // <--- Ez lesz az "iss" (Issuer) a tokenben
        })
        .AddInMemoryApiScopes(Config.ApiScopes)
        .AddInMemoryApiResources(Config.ApiResources)   // <--- Ez adja az "aud" (Audience) mezőt
        .AddInMemoryClients(Config.Clients)
        .AddResourceOwnerValidator<HitelesitesPasswordValidator>()
        .AddProfileService<HitelesitesProfileService>()
        .AddDeveloperSigningCredential();


        var app = builder.Build();

            app.UseIdentityServer();
        app.Run();

        }
    }

