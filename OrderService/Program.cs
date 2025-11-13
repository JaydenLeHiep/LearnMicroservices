using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo { Title = "Microservice apps", Description = "Learn microservices", Version = "v1" });
    });
}

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Microservice app V1");
    });
}

app.MapPost("/orders", (Order order) =>
{
    return Results.Ok(new
    {
        message = "Order received",
        order
    });
});
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        message = "Hello",
    });
});

app.Run();

record Order(string Id, string ProductId, int Quantity);