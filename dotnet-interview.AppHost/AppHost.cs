var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.HerbiWorld>("herbiworld");

builder.Build().Run();
