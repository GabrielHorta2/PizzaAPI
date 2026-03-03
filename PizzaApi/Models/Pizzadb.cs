using Microsoft.EntityFrameworkCore;

namespace PizzaApi.Models
{
    public class Pizzadb : DbContext
    {
        public Pizzadb(DbContextOptions<Pizzadb> options) : base(options)
        {

        }
        public DbSet<Pizza> Pizzas { get; set; }
    }
}
