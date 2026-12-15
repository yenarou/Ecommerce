using ECommerce.Application.DTOs.Responses;
using ECommerce.Application.Mappers;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;

namespace ECommerce.Application.UseCases.Catalog;

public class GetPublishedProductsCase(
    IProductRepository productRepository,
    ICategoryRepository categoryRepository)
{
    public async Task<PaginatedCollectionResponse<ProductResponse>> Execute(
        int page,
        int size,
        string? categorySlug = null,
        string? search = null,
        decimal? minPrice = null,
        decimal? maxPrice = null)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(
                nameof(page),
                page,
                "Page must be greater than 0.");

        if (size < 1)
            throw new ArgumentOutOfRangeException(
                nameof(size),
                size,
                "Size must be greater than 0.");

        if (minPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(minPrice), "Minimum price cannot be negative.");

        if (maxPrice < 0)
            throw new ArgumentOutOfRangeException(nameof(maxPrice), "Maximum price cannot be negative.");

        if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            throw new ArgumentException("Minimum price cannot be greater than maximum price.");

        var category = categorySlug is null
            ? null
            : await categoryRepository.GetBySlug(categorySlug);

        var normalizedSearch = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var catalogFilter = new CatalogFilter(
            Search: normalizedSearch,
            CategoryId: category?.Id,
            MinPrice: minPrice,
            MaxPrice: maxPrice);

        var paginatedResult = await productRepository.FilterPublished(
            catalogFilter,
            page,
            size);

        var totalPages = (int)Math.Ceiling(
            (double)paginatedResult.Total / size);

        return new PaginatedCollectionResponse<ProductResponse>(
            ProductMapper.ToResponse(paginatedResult.Items),
            paginatedResult.Total,
            page,
            size,
            totalPages);
    }
}