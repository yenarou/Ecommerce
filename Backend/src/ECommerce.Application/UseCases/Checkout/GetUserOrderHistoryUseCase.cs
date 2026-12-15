using ECommerce.Application.DTOs.Responses;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Mappers;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Repositories;

namespace ECommerce.Application.UseCases.Checkout;

public class GetUserOrderHistoryUseCase(ICurrentUser currentUser, IOrderRepository orderRepository, IProductRepository productRepository)
{
    public const int MaxPageSize = 10;

    public async Task<ICollection<OrderResponse>> Execute(int skip = 0, int take = MaxPageSize)
    {
        if (skip < 0)
            throw new ArgumentOutOfRangeException(nameof(skip), "Skip cannot be negative.");

        if (take is < 1 or > MaxPageSize)
            throw new ArgumentOutOfRangeException(
                nameof(take),
                $"Take must be between 1 and {MaxPageSize}.");

        var user = await currentUser.GetUserAsync();

        var orders = await orderRepository.GetByUserId(user.Id, skip, take);

        foreach (var order in orders)
        {
            foreach (var item in order.Items)
            {
                if (!item.ProductId.HasValue)
                    throw new InvalidOperationException(
                        $"Order item {item.Id} has no stored product ID.");

                var product = await productRepository.GetById(item.ProductId.Value);
                if (product is null)
                    throw new ProductNotFoundException(item.ProductId.Value.ToString());

                item.RestoreProduct(product);
            }
        }

        var result = OrderMapper.ToResponse(orders);
        
        return result;
    }
}