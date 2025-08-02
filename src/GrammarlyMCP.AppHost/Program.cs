var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.GrammarlyMCP_ApiService>("apiservice");

builder.AddProject<Projects.GrammarlyMCP_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithReference(apiService);

builder.Build().Run();
