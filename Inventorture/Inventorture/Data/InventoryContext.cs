using Inventorture.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventorture.Data;

public class InventoryContext : DbContext
{
    public InventoryContext(DbContextOptions<InventoryContext> options)
        : base(options)
    {
    }

    public DbSet<Item> Items => Set<Item>();
    public DbSet<User> Users => Set<User>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Item>().HasData(
            new Item
            {
                Id = 1,
                Name = "Dell Latitude 5540",
                Position = "Lager A - Regal 1",
                Quantity = 5
            },
            new Item
            {
                Id = 2,
                Name = "Lenovo ThinkPad T14",
                Position = "Lager A - Regal 2",
                Quantity = 3
            },
            new Item
            {
                Id = 3,
                Name = "HP EliteBook 840",
                Position = "Lager B - Regal 1",
                Quantity = 8
            },
            new Item
            {
                Id = 4,
                Name = "Logitech MX Master 3S",
                Position = "Lager C - Regal 1",
                Quantity = 12
            },
            new Item
            {
                Id = 5,
                Name = "Samsung 990 PRO 1TB",
                Position = "Lager B - Regal 2",
                Quantity = 7
            },
            new Item
            {
                Id = 6,
                Name = "Dell WD19S Dockingstation",
                Position = "Lager A - Regal 3",
                Quantity = 4
            },
            new Item
            {
                Id = 7,
                Name = "Corsair Vengeance DDR5 32GB",
                Position = "Lager C - Regal 2",
                Quantity = 15
            },
            new Item
            {
                Id = 8,
                Name = "CAT6 Ethernet Kabel 2m",
                Position = "Lager D - Regal 1",
                Quantity = 50
            },
            new Item
            {
                Id = 9,
                Name = "Ubiquiti UniFi U6+",
                Position = "Lager B - Regal 3",
                Quantity = 6
            },
            new Item
            {
                Id = 10,
                Name = "Kingston DataTraveler 64GB",
                Position = "Lager D - Regal 2",
                Quantity = 20
            }
        );
    }
}