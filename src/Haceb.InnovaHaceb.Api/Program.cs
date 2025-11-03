using Azure.Identity;
using Haceb.InnovaHaceb.Api;
using Haceb.InnovaHaceb.Application;
using Haceb.InnovaHaceb.Common;
using Haceb.InnovaHaceb.External;
using Haceb.InnovaHaceb.Persistence;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});


builder.Services.AddControllers();

var keyVaultEndpoint = builder.Configuration["KeyVaultUrl"] ?? string.Empty;

if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "local")
{
    string tenantId = (Environment.GetEnvironmentVariable("TenantId") ?? "").ToString();
    string clientSecret = (Environment.GetEnvironmentVariable("clientSecret") ?? "").ToString();
    string clientIdclientId = (Environment.GetEnvironmentVariable("clientId") ?? "").ToString();
    var tokenCredentials = new ClientSecretCredential(tenantId, clientIdclientId, clientSecret);

    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultEndpoint), tokenCredentials);
}
else
{
    builder.Configuration.AddAzureKeyVault(new Uri(keyVaultEndpoint), new DefaultAzureCredential());
}

builder.Services
    .AddWebApi()
    .AddCommon()
    .AddApplication()
    .AddExternal(builder.Configuration)
    .AddPersistence(builder.Configuration);

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "InnovaHaceb API V1");
    options.RoutePrefix = string.Empty;
});

app.UseCors("AllowAngularApp");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


