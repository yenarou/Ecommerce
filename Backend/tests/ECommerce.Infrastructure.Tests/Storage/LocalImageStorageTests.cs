using ECommerce.Infrastructure.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Moq;

namespace ECommerce.Infrastructure.Tests.Storage;

public class LocalImageStorageTests
{
    [Fact]
    public async Task SaveAsync_WritesFileAndReturnsConfiguredUrl()
    {
        var webRoot = CreateTemporaryDirectory();
        try
        {
            var storage = CreateStorage(webRoot, "https://api.example/");
            await using var stream = new MemoryStream(new byte[] { 1, 2, 3, 4 });

            var url = await storage.SaveAsync(stream, "product.png", "image/png");

            Assert.StartsWith("https://api.example/images/products/", url);
            var fileName = Path.GetFileName(new Uri(url).AbsolutePath);
            var filePath = Path.Combine(webRoot, "images", "products", fileName);
            Assert.True(File.Exists(filePath));
            Assert.Equal(new byte[] { 1, 2, 3, 4 }, await File.ReadAllBytesAsync(filePath));
        }
        finally
        {
            Directory.Delete(webRoot, recursive: true);
        }
    }

    [Fact]
    public async Task DeleteAsync_RemovesFileAtUrlPath()
    {
        var webRoot = CreateTemporaryDirectory();
        try
        {
            var imageDirectory = Path.Combine(webRoot, "images", "products");
            Directory.CreateDirectory(imageDirectory);
            var filePath = Path.Combine(imageDirectory, "existing.png");
            await File.WriteAllTextAsync(filePath, "image");
            var storage = CreateStorage(webRoot, "https://api.example");

            await storage.DeleteAsync("https://api.example/images/products/existing.png");

            Assert.False(File.Exists(filePath));
        }
        finally
        {
            Directory.Delete(webRoot, recursive: true);
        }
    }

    private static LocalImageStorage CreateStorage(string webRoot, string baseUrl)
    {
        var environment = new Mock<IWebHostEnvironment>();
        environment.SetupGet(env => env.WebRootPath).Returns(webRoot);
        var configuration = new Mock<IConfiguration>();
        configuration.SetupGet(config => config["ApiBaseUrl"]).Returns(baseUrl);
        return new LocalImageStorage(environment.Object, configuration.Object);
    }

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), $"ecommerce-tests-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }
}
