var builder = DistributedApplication.CreateBuilder(args);

//var tenantCode = builder.Configuration["TenantSettings:TenantCode"];
var tenantCode = builder.Configuration["API_AUTH_CHECK_TENANT_CODE"];
var api = builder.AddProject<Projects.AuthCheck_Api>("authcheck-api");

var webfrontend = builder.AddViteApp("authcheck-web", "../AuthCheck.Web")
       .WithReference(api)
       .WithEnvironment("API_AUTH_CHECK_TENANT_CODE", tenantCode)
       .WithPnpm();

api.PublishWithContainerFiles(webfrontend, "wwwroot");

builder.Build().Run();
