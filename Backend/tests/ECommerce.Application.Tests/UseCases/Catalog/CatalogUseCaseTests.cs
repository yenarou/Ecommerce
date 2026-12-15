using ECommerce.Application.UseCases.Catalog;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using Moq;

namespace ECommerce.Application.Tests.UseCases.Catalog;

public class CatalogUseCaseTests
{
    [Fact]
    public async Task GetPublishedProducts_MapsPageAndAppliesCategoryFilter()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        var category = Category.Create("decor", "Decor");
        var product = CreateProduct(category);
        categoryRepository.Setup(repository => repository.GetBySlug(category.Slug)).ReturnsAsync(category);
        productRepository
            .Setup(repository => repository.FilterPublished(
                It.Is<CatalogFilter>(filter => filter.CategoryId == category.Id),
                2,
                2))
            .ReturnsAsync(new PaginatedResult<Product>([product], 5));
        var useCase = new GetPublishedProductsCase(productRepository.Object, categoryRepository.Object);

        var response = await useCase.Execute(2, 2, category.Slug);

        Assert.Equal(5, response.Total);
        Assert.Equal(2, response.Page);
        Assert.Equal(2, response.PageSize);
        Assert.Equal(3, response.TotalPages);
        Assert.Equal(product.Id, Assert.Single(response.Items).Id);
    }

    [Fact]
    public async Task GetPublishedProducts_WhenCategorySlugDoesNotExistUsesUnfilteredCatalog()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        categoryRepository.Setup(repository => repository.GetBySlug("missing")).ReturnsAsync((Category?)null);
        productRepository
            .Setup(repository => repository.FilterPublished(
                It.Is<CatalogFilter>(filter => filter.CategoryId == null),
                1,
                12))
            .ReturnsAsync(new PaginatedResult<Product>([], 0));
        var useCase = new GetPublishedProductsCase(productRepository.Object, categoryRepository.Object);

        var response = await useCase.Execute(1, 12, "missing");

        Assert.Empty(response.Items);
        Assert.Equal(0, response.TotalPages);
    }

    [Fact]
    public async Task GetPublishedProducts_RejectsInvalidPageOrSizeBeforeCallingRepositories()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        var useCase = new GetPublishedProductsCase(productRepository.Object, categoryRepository.Object);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => useCase.Execute(0, 10));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => useCase.Execute(1, 0));

        productRepository.Verify(
            repository => repository.FilterPublished(
                It.IsAny<CatalogFilter>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
        categoryRepository.Verify(repository => repository.GetBySlug(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task GetPublishedProducts_PassesSearchAndPriceRangeToRepository()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        var product = CreateProduct(Category.Create("decor", "Decor"));
        productRepository
            .Setup(repository => repository.FilterPublished(
                It.Is<CatalogFilter>(filter =>
                    filter.Search == "amigurumi"
                    && filter.MinPrice == 100m
                    && filter.MaxPrice == 500m
                    && filter.CategoryId == null),
                1,
                12))
            .ReturnsAsync(new PaginatedResult<Product>([product], 1));
        var useCase = new GetPublishedProductsCase(productRepository.Object, categoryRepository.Object);

        var response = await useCase.Execute(
            1,
            12,
            search: "  amigurumi  ",
            minPrice: 100m,
            maxPrice: 500m);

        Assert.Single(response.Items);
        categoryRepository.Verify(
            repository => repository.GetBySlug(It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task GetPublishedProducts_RejectsInvalidPriceRanges()
    {
        var productRepository = new Mock<IProductRepository>();
        var categoryRepository = new Mock<ICategoryRepository>();
        var useCase = new GetPublishedProductsCase(productRepository.Object, categoryRepository.Object);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            useCase.Execute(1, 12, minPrice: -1m));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            useCase.Execute(1, 12, maxPrice: -1m));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            useCase.Execute(1, 12, minPrice: 500m, maxPrice: 100m));

        productRepository.Verify(
            repository => repository.FilterPublished(
                It.IsAny<CatalogFilter>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetCategory_MapsFoundCategoryByIdAndSlug()
    {
        var repository = new Mock<ICategoryRepository>();
        var category = Category.Create("decor", "Decor", "Home decor");
        repository.Setup(repo => repo.GetById(category.Id)).ReturnsAsync(category);
        repository.Setup(repo => repo.GetBySlug(category.Slug)).ReturnsAsync(category);
        var useCase = new GetCategoryUseCase(repository.Object);

        var byId = await useCase.Execute(category.Id);
        var bySlug = await useCase.Execute(category.Slug);

        Assert.NotNull(byId);
        Assert.Equal(category.Id, byId.Id);
        Assert.Equal(category.Slug, bySlug!.Slug);
    }

    [Fact]
    public async Task GetCategory_WhenCategoryIsMissingThrowsNotFound()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(repo => repo.GetBySlug("missing")).ReturnsAsync((Category?)null);
        var useCase = new GetCategoryUseCase(repository.Object);

        await Assert.ThrowsAsync<ProductNotFoundException>(() => useCase.Execute("missing"));
    }

    [Fact]
    public async Task GetCategories_MapsRepositoryResults()
    {
        var repository = new Mock<ICategoryRepository>();
        var categories = new List<Category>
        {
            Category.Create("decor", "Decor"),
            Category.Create("art", "Art")
        };
        repository.Setup(repo => repo.GetAll()).ReturnsAsync(categories);
        var useCase = new GetCategoriesUseCase(repository.Object);

        var response = await useCase.Execute();

        Assert.Equal(2, response.Count);
        Assert.Contains(response, item => item.Slug == "decor");
    }

    private static Product CreateProduct(Category category) =>
        Product.Create(
            "Product",
            "Description",
            Money.Create(10, "MXN"),
            Quantity.Create(5),
            category,
            []);
}
