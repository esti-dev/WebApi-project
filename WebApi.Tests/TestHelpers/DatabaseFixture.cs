using Entities;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace WebApi.Tests.TestHelpers
{
    // Creates a separate SQL Server test database once for all integration tests, seeds data that every test shares,
    // and deletes the database when the tests finish. The real storeDB is never touched.
    public class DatabaseFixture : IDisposable
    {
        public const string SeededEmail = "seeded@example.com";
        public const string SeededPassword = "Password123";
        public const string SeededFirstName = "Esti";
        public const string SeededLastName = "Cohen";

        private const string ConnectionStringVariable = "STORE_TEST_CONNECTION_STRING";
        private const string DefaultConnectionString =
            "Data Source=DESKTOP-4G5A9E;Initial Catalog=storeDB_Tests_WebApi_Tests;Integrated Security=True;Trust Server Certificate=True";

        public storeDBContext Context { get; private set; }

        public User SeededUser { get; }

        public Category FurnitureCategory { get; }
        public Category KitchenCategory { get; }
        public Category EmptyCategory { get; }

        // Chair: "Wooden chair", 100, Furniture | Table: "Wooden table", 300, Furniture
        // Cup:   "Glass cup",     20, Kitchen   | Plate: "Glass plate",   50, Kitchen
        public Product Chair { get; }
        public Product Table { get; }
        public Product Cup { get; }
        public Product Plate { get; }

        // The seeded user's order: 2 Chairs and 3 Cups
        public const int SeededChairQuantity = 2;
        public const int SeededCupQuantity = 3;
        public Order SeededOrder { get; }

        public DatabaseFixture()
        {
            string connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable) ?? DefaultConnectionString;
            var options = new DbContextOptionsBuilder<storeDBContext>()
                .UseSqlServer(connectionString)
                .Options;

            Context = new storeDBContext(options);
            Context.Database.EnsureDeleted();
            Context.Database.EnsureCreated();

            SeededUser = new User
            {
                Email = SeededEmail,
                Password = SeededPassword,
                FirstName = SeededFirstName,
                LastName = SeededLastName
            };

            FurnitureCategory = new Category { CategoryName = "Furniture" };
            KitchenCategory = new Category { CategoryName = "Kitchen" };
            EmptyCategory = new Category { CategoryName = "Garden" };

            Chair = new Product { ProductName = "Chair", Description = "Wooden chair", Price = 100, Category = FurnitureCategory };
            Table = new Product { ProductName = "Table", Description = "Wooden table", Price = 300, Category = FurnitureCategory };
            Cup = new Product { ProductName = "Cup", Description = "Glass cup", Price = 20, Category = KitchenCategory };
            Plate = new Product { ProductName = "Plate", Description = "Glass plate", Price = 50, Category = KitchenCategory };

            SeededOrder = new Order
            {
                Date = new DateOnly(2026, 1, 1),
                OrderSum = SeededChairQuantity * Chair.Price + SeededCupQuantity * Cup.Price,
                User = SeededUser,
                OrderItems =
                {
                    new OrderItem { Product = Chair, Quantity = SeededChairQuantity },
                    new OrderItem { Product = Cup, Quantity = SeededCupQuantity }
                }
            };

            Context.Users.Add(SeededUser);
            Context.Categories.AddRange(FurnitureCategory, KitchenCategory, EmptyCategory);
            Context.Products.AddRange(Chair, Table, Cup, Plate);
            Context.Orders.Add(SeededOrder);
            Context.SaveChanges();
        }

        public void Dispose()
        {
            Context.Database.EnsureDeleted();
            Context.Dispose();
        }
    }
}
