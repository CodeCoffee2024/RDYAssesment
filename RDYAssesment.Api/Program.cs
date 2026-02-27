using RDYAssesment.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
builder.Services.AddSingleton<ICoffeeService, CoffeeService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Configure the HTTP request pipeline.

app.MapGet("/brew-coffee", (ICoffeeService coffeeService) =>
{
    var result = coffeeService.BrewCoffee();

    if (result.StatusCode == 200)
        return Results.Ok(result.Response);

    if (result.StatusCode == 503)
        return Results.StatusCode(503);

    if (result.StatusCode == 418)
        return Results.StatusCode(418);

    return Results.StatusCode(500);
});

app.Run();

app.UseHttpsRedirection();

app.UseAuthorization();

app.Run();