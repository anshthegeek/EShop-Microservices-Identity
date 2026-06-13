using Marten.Schema;

namespace CatalogApi.Data;
public class CatalogInitialData : IInitialData
{
    public async Task Populate(IDocumentStore store, CancellationToken cancellation)
    {
        using var session = store.LightweightSession();

        if (await session.Query<Product>().AnyAsync())
            return;

        // Marten UPSERT will carter for existing records
        session.Store<Product>(GetPreConfiguredProducts());
        await session.SaveChangesAsync();
    }

    private static IEnumerable<Product> GetPreConfiguredProducts() => new List<Product>()
    {
        new Product()
        {
            Id = new Guid("5334c996-8457-4cf0-815c-ed2b77c4ff61"),
            Name = "IPhone XI",
            Description = "This is my phone",
            ImageFile = "product-1.png",
            Price = 9503,
            Category = new List<string> { "Apple Phone" }
        },

        new Product()
        {
            Id = new Guid("6ec1297b-ec0a-4aa1-be25-6726e3b51a27"),
            Name = "Xiaomi Mi",
            Description = "This is my phone",
            ImageFile = "product-2.png",
            Price = 9503,
            Category = new List<string> { "Android Phone" }
        },


        new Product()
        {
            Id = new Guid("019c2e0b-408c-42ce-a8b8-48e88665a13c"),
            Name = "Samsung 10",
            Description = "This is my phone",
            ImageFile = "product-3.png",
            Price = 9503,
            Category = new List<string> { "Samsung Phone" }
        },


        new Product()
        {
            Id = new Guid("019e2aef-9134-4d4a-a9da-cc343253f1f9"),
            Name = "Redmi",
            Description = "This is my phone",
            ImageFile = "product-4.png",
            Price = 9503,
            Category = new List<string> { "Redmi Phone" }
        },

        new Product()
        {
            Id = new Guid("019e2632-71ed-469a-ab4c-ea2497e28923"),
            Name = "OnePlus",
            Description = "This is my phone",
            ImageFile = "product-5.png",
            Price = 9503,
            Category = new List<string> { "Smart Phone" }
        },

        new Product()
        {
            Id = new Guid("4f136e9f-ff8c-4c1f-9a33-d12f689bdab8"),
            Name = "Huawei Plus",
            Description = "This is my phone",
            ImageFile = "product-6.png",
            Price = 9503,
            Category = new List<string> { "Samrt Phone" }

        }
    };
    }
