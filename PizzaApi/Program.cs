using Microsoft.EntityFrameworkCore;
using PizzaApi.Models;

var builder = WebApplication.CreateBuilder(args);

string conString = builder.Configuration.GetConnectionString("Pizzas") ?? "Data Source=Pizzas.db";

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSqlite<Pizzadb>(conString);
    

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment          .IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/pizzas", async (Pizzadb db) => await db.Pizzas.ToListAsync());

app.MapGet("/pizza/{id}", async (Pizzadb db, int id) => await db.Pizzas.FindAsync(id));

app.MapPost("/pizza", async (Pizzadb db, Pizza pizza) =>
{
    await db.Pizzas.AddAsync(pizza);
    await db.SaveChangesAsync();
    return Results.Created($"/pizza/{pizza.Id}", pizza);


});

app.MapPut("/pizza{id}", async (Pizzadb db, Pizza updatePizza, int id) =>
    {
        var pizza = await db.Pizzas.FindAsync(id);
        if (pizza is null) return Results.NotFound();
        pizza.Nome = updatePizza.Nome;
        pizza.Descricao = updatePizza.Descricao;
        await db.SaveChangesAsync();
        return Results.NoContent();
    });

app.MapDelete("/pizza{id}", async (Pizzadb db,  int id) =>
{
    var pizza = await db.Pizzas.FindAsync(id);
    if (pizza is null) return Results.NotFound();
    db.Pizzas.Remove(pizza);
    await db.SaveChangesAsync();
    return Results.Ok();
});


app.Run();