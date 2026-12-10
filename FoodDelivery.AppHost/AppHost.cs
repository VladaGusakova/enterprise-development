var builder = DistributedApplication.CreateBuilder(args);

var mysql = builder.AddMySql("fooddelivery-mysql")
    .WithDataVolume("fooddelivery-mysql-data");

var foodDeliveryDb = mysql.AddDatabase("fooddeliverydb");

var generator = builder.AddProject<Projects.FoodDelivery_Generator>("fooddelivery-generator")
    .AsHttp2Service()
    .WithEnvironment("Generator:BatchSize", "5")
    .WithEnvironment("Generator:PayloadLimit", "20")
    .WithEnvironment("Generator:WaitTime", "1");

builder.AddProject<Projects.FoodDelivery_Api>("fooddelivery-api")
    .WithReference(foodDeliveryDb)
    .WaitFor(foodDeliveryDb)
    .WithReference(generator)
    .WaitFor(generator);

builder.Build().Run();
