var builder = DistributedApplication.CreateBuilder(args);

//
// Launch the backend API project
//
var api = builder
    .AddDotnetProject("api", "../../aspnet-backend/Apps.Api/Apps.Api.csproj");

//
// Launch the frontend React Vite project (the React code is
// visible the in repo but not shown in Visual Studio or Rider,
// which focus on C# projects).
//
var frontend = builder
    .AddViteApp("frontend", "../clientapp", runScriptName: "start")
    .WithReference(api);

//
// Use YARP (Yet Another Reverse Proxy) to expose the API and Frontend
// as a single endpoint so cookies can be easily shared between the two.
//
var yarp = builder
    .AddDotnetProject("yarp", "../../aspnet-backend/Apps.Yarp/Apps.Yarp.csproj")
    .WithReference(api)
    .WithReference(frontend)
    .WithExternalHttpEndpoints();

builder.Build().Run();
