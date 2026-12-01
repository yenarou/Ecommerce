using ECommerce.Domain.Entities;
using ECommerce.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using MongoDB.Bson;
using MongoDB.Driver;

namespace ECommerce.Infrastructure.Persistence.MongoDB.Seed;

public sealed class MongoDbSeeder(
    IMongoDatabase database,
    ILogger<MongoDbSeeder> logger,
    IConfiguration configuration)
{
    private static readonly string[] WebpImageNames =
    [
        "cojin",
        "flores",
        "mandalas",
        "mario",
        "marioycapi",
        "shyguy",
        "snoop",
        "snoopy",
        "sunflower"
    ];

    public async Task SeedAsync()
    {
        logger.LogInformation("Iniciando seeding de MongoDB...");

        var imageBaseUrl = configuration["ApiBaseUrl"]?.TrimEnd('/')
            ?? throw new InvalidOperationException("ApiBaseUrl is not configured.");
        var categories = database.GetCollection<Category>("categories");
        var products = database.GetCollection<Product>("products");

        await MigrateCategorySlugsAsync(database);
        await MigrateProductCategoryIdsAsync(database);
        await MigrateProductImageUrlsAsync(database, imageBaseUrl);
        await products.Indexes.CreateOneAsync(
            new CreateIndexModel<Product>(
                Builders<Product>.IndexKeys.Ascending(product => product.CategoryId)));

        var existingProducts = await products.CountDocumentsAsync(
            FilterDefinition<Product>.Empty);
        if (existingProducts > 0)
        {
            logger.LogInformation(
                "Se conservan los {Count} productos existentes; no se ejecuta el seeding.",
                existingProducts);
            return;
        }

        logger.LogInformation("Creando o reutilizando categorías...");

        var figuras = await GetOrCreateCategoryAsync(
            categories,
            "figuras",
            "Figuras",
            "Figuras de peluche tejidas, ideales para regalo o colección."
        );

        var llaveros = await GetOrCreateCategoryAsync(
            categories,
            "llaveros",
            "Llaveros",
            "Piezas pequeñas para mochila, bolsa o llaves."
        );

        var decoracion = await GetOrCreateCategoryAsync(
            categories,
            "decoracion",
            "Decoración",
            "Piezas para repisa, escritorio o pared."
        );

        logger.LogInformation("Creando productos...");

        var productsToInsert = new List<Product>
        {
            Product.Create(
                "Shy-Guy",
                "Es un personaje tejido a mano de 15cm de alto.",
                Money.Create(320m, "MXN"),
                Quantity.Create(5),
                figuras,
                [
                    Image.Create(
                        $"{imageBaseUrl}/images/products/shyguy.webp",
                        "Shy-Guy tejido a mano"
                    )
                ]
            ),

            Product.Create(
                "Mario",
                "Fontanero tejido a mano.",
                Money.Create(310m, "MXN"),
                Quantity.Create(3),
                figuras,
                [
                    Image.Create(
                        $"{imageBaseUrl}/images/products/marioycapi.webp",
                        "Mario tejido a mano"
                    ),
                    Image.Create(
                        $"{imageBaseUrl}/images/products/mario.webp",
                        "Mario tejido a mano"
                    )
                ]
            ),

            Product.Create(
                "Snoop Dogg",
                "Perro blanco y negro tejido.",
                Money.Create(95m, "MXN"),
                Quantity.Create(20),
                llaveros,
                [
                    Image.Create(
                        $"{imageBaseUrl}/images/products/snoopy.webp",
                        "Snoop Dogg tejido"
                    ),
                    Image.Create(
                        $"{imageBaseUrl}/images/products/snoop.webp",
                        "Snoop Dogg tejido"
                    )
                ]
            ),

            Product.Create(
                "Flor del sol",
                "Flor tejida.",
                Money.Create(110m, "MXN"),
                Quantity.Create(0),
                llaveros,
                [
                    Image.Create(
                        $"{imageBaseUrl}/images/products/sunflower.webp",
                        "Flor del sol tejida"
                    )
                ]
            ),

            Product.Create(
                "Ramo de flores",
                "Flores de crochet.",
                Money.Create(560m, "MXN"),
                Quantity.Create(2),
                decoracion,
                [
                    Image.Create(
                        $"{imageBaseUrl}/images/products/flores.webp",
                        "Ramo de flores de crochet"
                    )
                ]
            ),

            Product.Create(
                "Mandalas colgantes",
                "Decoración de mandalas.",
                Money.Create(310m, "MXN"),
                Quantity.Create(9),
                decoracion,
                [
                    Image.Create(
                        $"{imageBaseUrl}/images/products/mandalas.webp",
                        "Mandalas colgantes"
                    )
                ]
            )
        };

        await products.InsertManyAsync(productsToInsert);

        logger.LogInformation(
            "Se insertaron {Count} productos.",
            productsToInsert.Count);

        logger.LogInformation(
            "Seeding de MongoDB completado correctamente.");
    }

    private async Task MigrateProductImageUrlsAsync(
        IMongoDatabase database,
        string imageBaseUrl)
    {
        var imageNamesPattern = string.Join('|', WebpImageNames);
        var filter = Builders<BsonDocument>.Filter.Regex(
            "Images.Url",
            new BsonRegularExpression(
                $"/images/products/({imageNamesPattern})\\.png$",
                "i"));
        var products = database.GetCollection<BsonDocument>("products");
        var legacyProducts = await products.Find(filter).ToListAsync();

        foreach (var product in legacyProducts)
        {
            if (!product.TryGetValue("Images", out var imagesValue) ||
                !imagesValue.IsBsonArray)
            {
                throw new InvalidOperationException(
                    $"Product {product.GetValue("_id", BsonNull.Value)} has invalid images.");
            }

            var updates = new List<UpdateDefinition<BsonDocument>>();
            var images = imagesValue.AsBsonArray;
            for (var index = 0; index < images.Count; index++)
            {
                if (!images[index].IsBsonDocument)
                    continue;

                var image = images[index].AsBsonDocument;
                if (!image.TryGetValue("Url", out var urlValue) ||
                    !urlValue.IsString ||
                    !Uri.TryCreate(urlValue.AsString, UriKind.Absolute, out var uri))
                {
                    continue;
                }

                var imageName = Path.GetFileNameWithoutExtension(uri.AbsolutePath);
                if (!WebpImageNames.Contains(imageName, StringComparer.OrdinalIgnoreCase))
                    continue;

                updates.Add(Builders<BsonDocument>.Update.Set(
                    $"Images.{index}.Url",
                    $"{imageBaseUrl}/images/products/{imageName}.webp"));
            }

            if (updates.Count > 0)
            {
                await products.UpdateOneAsync(
                    new BsonDocument("_id", product["_id"]),
                    Builders<BsonDocument>.Update.Combine(updates));
            }
        }

        if (legacyProducts.Count > 0)
        {
            logger.LogInformation(
                "Se actualizaron las URLs WebP de imágenes en {Count} productos.",
                legacyProducts.Count);
        }
    }

    private static async Task MigrateProductCategoryIdsAsync(IMongoDatabase database)
    {
        var products = database.GetCollection<BsonDocument>("products");
        var missingCategoryId = new BsonDocument(
            "CategoryId",
            new BsonDocument("$exists", false));

        var legacyProducts = await products
            .Find(missingCategoryId)
            .ToListAsync();

        foreach (var product in legacyProducts)
        {
            if (!product.TryGetValue("Category", out var categoryValue) ||
                !categoryValue.IsBsonDocument)
            {
                throw new InvalidOperationException(
                    $"Product {product.GetValue("_id", BsonNull.Value)} has no embedded category to migrate.");
            }

            var embeddedCategory = categoryValue.AsBsonDocument;
            var categoryId = embeddedCategory.GetValue(
                "_id",
                embeddedCategory.GetValue("Id", BsonNull.Value));

            if (categoryId.IsBsonNull)
                throw new InvalidOperationException(
                    $"Product {product.GetValue("_id", BsonNull.Value)} has no embedded category ID to migrate.");

            var filter = new BsonDocument("_id", product["_id"]);
            var update = Builders<BsonDocument>.Update
                .Set("CategoryId", categoryId)
                .Unset("Category");
            await products.UpdateOneAsync(filter, update);
        }
    }

    private static async Task MigrateCategorySlugsAsync(IMongoDatabase database)
    {
        var categories = database.GetCollection<BsonDocument>("categories");
        var missingSlug = Builders<BsonDocument>.Filter.Or(
            Builders<BsonDocument>.Filter.Exists("Slug", false),
            Builders<BsonDocument>.Filter.Eq("Slug", ""));

        var legacyCategories = await categories.Find(missingSlug).ToListAsync();

        foreach (var category in legacyCategories)
        {
            if (!category.TryGetValue("Name", out var nameValue) ||
                !nameValue.IsString ||
                string.IsNullOrWhiteSpace(nameValue.AsString))
            {
                throw new InvalidOperationException(
                    $"Category {category.GetValue("_id", BsonNull.Value)} has no name to migrate its slug.");
            }

            var slug = nameValue.AsString
                .Trim()
                .ToLowerInvariant()
                .Normalize(System.Text.NormalizationForm.FormD);
            var slugChars = slug
                .Where(character => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(character) !=
                                    System.Globalization.UnicodeCategory.NonSpacingMark)
                .ToArray();
            slug = new string(slugChars)
                .Replace(' ', '-')
                .Replace("--", "-");

            var update = Builders<BsonDocument>.Update.Set("Slug", slug);
            await categories.UpdateOneAsync(
                new BsonDocument("_id", category["_id"]),
                update);
        }
    }

    private static async Task<Category> GetOrCreateCategoryAsync(
        IMongoCollection<Category> categories,
        string slug,
        string name,
        string description)
    {
        var existingCategory = await categories
            .Find(category => category.Slug == slug)
            .FirstOrDefaultAsync();

        if (existingCategory is not null)
            return existingCategory;

        var category = Category.Create(slug, name, description);
        await categories.InsertOneAsync(category);
        return category;
    }
}