var builder = DistributedApplication.CreateBuilder(args);

//var apiService = builder.AddProject<Projects.aspiremauitestfull_ApiService>("apiservice")
//    .WithHttpHealthCheck("/health");

//builder.AddProject<Projects.aspiremauitestfull_Web>("webfrontend")
//    .WithExternalHttpEndpoints()
//    .WithHttpHealthCheck("/health")
//    .WithReference(apiService)
//    .WaitFor(apiService);

var webapi = builder.AddProject("webapi", @"../aspiremauitestfull.ApiService/aspiremauitestfull.ApiService.csproj");

var webfrontend = builder.AddProject("webfrontend", 
    @"../aspiremauitestfull.Web/aspiremauitestfull.Web.csproj").WithReference(webapi);

var mauiapp = builder.AddMauiProject("mauiapp", @"../MauiApp/MauiApp.csproj");
mauiapp.AddWindowsDevice().WithReference(webapi);

builder.Build().Run();
