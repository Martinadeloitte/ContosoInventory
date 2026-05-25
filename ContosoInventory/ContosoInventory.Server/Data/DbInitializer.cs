using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ContosoInventory.Server.Models;

namespace ContosoInventory.Server.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<InventoryContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var logger = serviceProvider.GetRequiredService<ILogger<InventoryContext>>();

        // Apply migrations
        await context.Database.MigrateAsync();
        logger.LogInformation("Database migrated successfully.");

        // Create roles
        string[] roles = { "Admin", "Viewer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
        logger.LogInformation("Roles created: {Roles}.", string.Join(", ", roles));

        // Seed users
        await SeedUserAsync(userManager, "mateo@contoso.com", "Mateo Gomez", "Password123!", "Admin", logger);
        await SeedUserAsync(userManager, "megan@contoso.com", "Megan Bowen", "Password123!", "Viewer", logger);

        // Seed categories
        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new Category
                {
                    Name = "Laptops & Desktops",
                    Description = "Portable and desktop computing devices for employee workstations",
                    DisplayOrder = 1,
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    Name = "Monitors & Displays",
                    Description = "Screens, monitors, and display equipment for workstations",
                    DisplayOrder = 2,
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    Name = "Networking Equipment",
                    Description = "Routers, switches, access points, and network cables",
                    DisplayOrder = 3,
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    Name = "Peripherals",
                    Description = "Keyboards, mice, webcams, headsets, and other accessories",
                    DisplayOrder = 4,
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    Name = "Software Licenses",
                    Description = "Operating system, productivity, and developer tool licenses",
                    DisplayOrder = 5,
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    Name = "Printers & Scanners",
                    Description = "Printing, scanning, and imaging devices",
                    DisplayOrder = 6,
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    Name = "Storage Devices",
                    Description = "External hard drives, USB drives, and NAS devices",
                    DisplayOrder = 7,
                    IsActive = true,
                    CreatedDate = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Category
                {
                    Name = "Decommissioned",
                    Description = "Retired equipment pending disposal or recycling",
                    DisplayOrder = 8,
                    IsActive = false,
                    CreatedDate = new DateTime(2024, 3, 20, 0, 0, 0, DateTimeKind.Utc),
                    LastModifiedDate = new DateTime(2025, 9, 15, 0, 0, 0, DateTimeKind.Utc)
                }
            };

            context.Categories.AddRange(categories);
            await context.SaveChangesAsync();
            logger.LogInformation("Categories seeded: {Count} categories.", categories.Count);
        }

        // Seed products
        if (!await context.Products.AnyAsync())
        {
            var products = new List<Product>
            {
                // Laptops & Desktops (CategoryId = 1)
                new Product
                {
                    Name = "Dell Latitude 5430 Laptop",
                    Sku = "LAP-DELL-5430",
                    Description = "14-inch business laptop with Intel i7, 16GB RAM, 512GB SSD",
                    Price = 1299.99m,
                    StockQuantity = 25,
                    CategoryId = 1,
                    CreatedDate = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Name = "HP EliteDesk 800 G9 Desktop",
                    Sku = "DES-HP-800G9",
                    Description = "Compact desktop tower with Intel i5, 16GB RAM, 256GB SSD",
                    Price = 899.99m,
                    StockQuantity = 15,
                    CategoryId = 1,
                    CreatedDate = new DateTime(2025, 2, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                // Monitors & Displays (CategoryId = 2)
                new Product
                {
                    Name = "Dell UltraSharp U2723DE 27-inch Monitor",
                    Sku = "MON-DELL-U2723",
                    Description = "27-inch QHD IPS monitor with USB-C hub, height-adjustable stand",
                    Price = 549.99m,
                    StockQuantity = 40,
                    CategoryId = 2,
                    CreatedDate = new DateTime(2025, 2, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Name = "LG 24MK430H 24-inch Monitor",
                    Sku = "MON-LG-24MK430",
                    Description = "24-inch Full HD IPS monitor with AMD FreeSync",
                    Price = 179.99m,
                    StockQuantity = 60,
                    CategoryId = 2,
                    CreatedDate = new DateTime(2025, 2, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                // Networking Equipment (CategoryId = 3)
                new Product
                {
                    Name = "Cisco Catalyst 1000 24-Port Switch",
                    Sku = "NET-CISCO-C1000-24",
                    Description = "24-port Gigabit Ethernet switch with PoE+",
                    Price = 749.99m,
                    StockQuantity = 8,
                    CategoryId = 3,
                    CreatedDate = new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Name = "Ubiquiti UniFi AP AC Pro",
                    Sku = "NET-UBNT-ACPRO",
                    Description = "Dual-band wireless access point with PoE support",
                    Price = 149.99m,
                    StockQuantity = 20,
                    CategoryId = 3,
                    CreatedDate = new DateTime(2025, 3, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                // Peripherals (CategoryId = 4)
                new Product
                {
                    Name = "Logitech MX Keys Keyboard",
                    Sku = "PER-LOG-MXKEYS",
                    Description = "Wireless illuminated keyboard with smart backlighting",
                    Price = 119.99m,
                    StockQuantity = 50,
                    CategoryId = 4,
                    CreatedDate = new DateTime(2025, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Name = "Logitech MX Master 3S Mouse",
                    Sku = "PER-LOG-MXM3S",
                    Description = "Wireless ergonomic mouse with customizable buttons",
                    Price = 99.99m,
                    StockQuantity = 45,
                    CategoryId = 4,
                    CreatedDate = new DateTime(2025, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                // Software Licenses (CategoryId = 5)
                new Product
                {
                    Name = "Microsoft 365 Business Standard License",
                    Sku = "LIC-MS-365-BUS",
                    Description = "Annual subscription per user for Office apps and cloud services",
                    Price = 150.00m,
                    StockQuantity = 100,
                    CategoryId = 5,
                    CreatedDate = new DateTime(2025, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Name = "Windows 11 Pro License",
                    Sku = "LIC-WIN-11PRO",
                    Description = "Windows 11 Professional operating system license",
                    Price = 199.99m,
                    StockQuantity = 75,
                    CategoryId = 5,
                    CreatedDate = new DateTime(2025, 4, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                // Printers & Scanners (CategoryId = 6)
                new Product
                {
                    Name = "HP LaserJet Pro M404dn Printer",
                    Sku = "PRT-HP-M404DN",
                    Description = "Monochrome laser printer with automatic duplex printing",
                    Price = 349.99m,
                    StockQuantity = 12,
                    CategoryId = 6,
                    CreatedDate = new DateTime(2025, 4, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Name = "Epson WorkForce ES-500W Scanner",
                    Sku = "SCN-EPS-ES500W",
                    Description = "Wireless document scanner with automatic document feeder",
                    Price = 449.99m,
                    StockQuantity = 8,
                    CategoryId = 6,
                    CreatedDate = new DateTime(2025, 4, 15, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                // Storage Devices (CategoryId = 7)
                new Product
                {
                    Name = "Samsung T7 Portable SSD 1TB",
                    Sku = "STO-SAM-T71TB",
                    Description = "Portable external SSD with USB 3.2 Gen 2 interface",
                    Price = 119.99m,
                    StockQuantity = 35,
                    CategoryId = 7,
                    CreatedDate = new DateTime(2025, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                },
                new Product
                {
                    Name = "Synology DS220+ NAS 2-Bay",
                    Sku = "STO-SYN-DS220P",
                    Description = "2-bay network-attached storage with Intel Celeron processor",
                    Price = 299.99m,
                    StockQuantity = 6,
                    CategoryId = 7,
                    CreatedDate = new DateTime(2025, 5, 1, 0, 0, 0, DateTimeKind.Utc),
                    LastUpdatedDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc)
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
            logger.LogInformation("Products seeded: {Count} products.", products.Count);
        }
    }

    private static async Task SeedUserAsync(
        UserManager<IdentityUser> userManager,
        string email,
        string displayName,
        string password,
        string role,
        ILogger logger)
    {
        if (await userManager.FindByEmailAsync(email) == null)
        {
            var user = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
                await userManager.AddClaimAsync(user, new Claim("DisplayName", displayName));
                logger.LogInformation("Users seeded: {Email} ({Role}).", email, role);
            }
            else
            {
                logger.LogError("Failed to create user {Email}: {Errors}",
                    email, string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
    }
}
