using Inventorture.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Inventorture.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<InventoryContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await db.Database.EnsureCreatedAsync();

        if (!await db.Users.AnyAsync())
        {
            var admin = new User { Username = "admin", Role = "Admin" };
            admin.PasswordHash = hasher.HashPassword(admin, "password");
            db.Users.Add(admin);
            
            var user = new User { Username = "user", Role = "User" };
            user.PasswordHash = hasher.HashPassword(user, "password");
            db.Users.Add(user);
            
            var max = new User { Username = "max" };
            max.PasswordHash = hasher.HashPassword(max, "password");
            db.Users.Add(max);
        }

        if (!await db.Items.AnyAsync())
        {
            db.Items.AddRange(
                new Item { Name = "Dell Latitude 5540 Business Notebook 15.6 Zoll FHD Intel Core i7 32GB RAM 1TB SSD Windows 11 Pro Dockingstation Netzteil Tasche Maus Garantie Dell Latitude 5540 Business Notebook 15.6 Zoll FHD Intel C", Position = "Lager A - Regal 1 - Fach 12 - Oberste Ablage hinten links neben dem Fenster im Erdgeschoss Gebaeude", Quantity = 1000000 },
                new Item { Name = "Lenovo ThinkPad T14", Position = "Lager A - Regal 2", Quantity = 3 },
                new Item { Name = "HP EliteBook 840", Position = "Lager B - Regal 1", Quantity = 8 },
                new Item { Name = "Logitech MX Master 3S", Position = "Lager C - Regal 1", Quantity = 12 },
                new Item { Name = "Samsung 990 PRO 1TB", Position = "Lager B - Regal 2", Quantity = 7 },
                new Item { Name = "Dell WD19S Dockingstation", Position = "Lager A - Regal 3", Quantity = 4 },
                new Item { Name = "Corsair Vengeance DDR5 32GB", Position = "Lager C - Regal 2", Quantity = 15 },
                new Item { Name = "CAT6 Ethernet Kabel 2m", Position = "Lager D - Regal 1", Quantity = 50 },
                new Item { Name = "Ubiquiti UniFi U6+", Position = "Lager B - Regal 3", Quantity = 6 },
                new Item { Name = "Kingston DataTraveler 64GB", Position = "Lager D - Regal 2", Quantity = 20 }
            );
        }

        await db.SaveChangesAsync();
    }
}