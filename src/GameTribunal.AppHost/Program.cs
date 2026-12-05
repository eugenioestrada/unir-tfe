var builder = DistributedApplication.CreateBuilder(args);

var web = builder.AddDotnetProject("web", "../GameTribunal.Web/GameTribunal.Web.csproj");

builder.AddDevTunnel("tunnel")
       .WithReference(web)
       .WithAnonymousAccess();

builder.Build().Run();