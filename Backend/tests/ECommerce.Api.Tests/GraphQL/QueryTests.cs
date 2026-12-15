using ECommerce.Api.GraphQL;
using ECommerce.Application.Interfaces;
using ECommerce.Application.UseCases.Checkout;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.ValueObjects;
using HotChocolate.Execution;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace ECommerce.Api.Tests.GraphQL;

public class QueryTests
{
    private readonly Mock<ICurrentUser> _currentUserMock = new();
    private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
    private readonly Mock<IProductRepository> _productRepositoryMock = new();

    [Fact]
    public async Task GetOrders_WhenUserHasOrders_ShouldReturnOrders()
    {
        // Arrange
        var user = User.CreateLocalUser(
            "papoi",
            Email.Create("papoi@gmail.com"),
            "Password123!"
        );

        var orders = new List<Order>
        {
            Order.Create(user, CreateAddress()),
            Order.Create(user, CreateAddress())
        };

        var query = CreateQuery(user, orders);

        // Act
        var result = await query.GetOrders(CreateUseCase());

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);

        _orderRepositoryMock.Verify(
            x => x.GetByUserId(user.Id, 0, GetUserOrderHistoryUseCase.MaxPageSize),
            Times.Once
        );
    }

    [Fact]
    public async Task GetOrders_WhenUserHasNoOrders_ShouldReturnEmptyCollection()
    {
        // Arrange
        var user = User.CreateLocalUser(
            "papoi",
            Email.Create("papoi@gmail.com"),
            "Password123!"
        );

        var orders = new List<Order>();

        CreateQuery(user, orders);

        var useCase = CreateUseCase();
        var query = new Query();

        // Act
        var result = await query.GetOrders(useCase);

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);

        _orderRepositoryMock.Verify(
            x => x.GetByUserId(user.Id, 0, GetUserOrderHistoryUseCase.MaxPageSize),
            Times.Once
        );
    }

    [Fact]
    public async Task GetOrders_DefaultPage_ShouldStayWithinGraphQLFieldCostLimit()
    {
        var user = User.CreateLocalUser(
            "papoi",
            Email.Create("papoi@gmail.com"),
            "Password123!"
        );

        _currentUserMock
            .Setup(x => x.GetUserAsync())
            .ReturnsAsync(user);
        _orderRepositoryMock
            .Setup(x => x.GetByUserId(user.Id, 0, GetUserOrderHistoryUseCase.MaxPageSize))
            .ReturnsAsync([]);

        var services = new ServiceCollection();
        services.AddSingleton(CreateUseCase());
        services.AddTransient<GetActiveCartUseCase>();
        services.AddGraphQLServer().AddQueryType<Query>();

        await using var serviceProvider = services.BuildServiceProvider();
        var executor = await serviceProvider.GetRequestExecutorAsync();
        var request = OperationRequestBuilder.New()
            .SetDocument("""
                query Orders($skip: Int!, $take: Int!) {
                  orders(skip: $skip, take: $take) {
                    id
                    createdAt
                    updatedAt
                    address { street city state zipCode country }
                    status { value }
                    total
                    currency
                    items {
                      id
                      productId
                      quantity
                      customization { description isWrap additionalPrice }
                    }
                  }
                }
                """)
            .SetVariableValues(new Dictionary<string, object?>
            {
                ["skip"] = 0,
                ["take"] = GetUserOrderHistoryUseCase.MaxPageSize,
            })
            .Build();

        var result = Assert.IsType<OperationResult>(await executor.ExecuteAsync(request));

        Assert.Empty(result.Errors);
    }

    private Query CreateQuery(User user, ICollection<Order> orders)
    {
        _currentUserMock
            .Setup(x => x.GetUserAsync())
            .ReturnsAsync(user);

        _orderRepositoryMock
            .Setup(x => x.GetByUserId(user.Id, 0, GetUserOrderHistoryUseCase.MaxPageSize))
            .ReturnsAsync(orders);

        return new Query();
    }

    private GetUserOrderHistoryUseCase CreateUseCase()
    {
        return new GetUserOrderHistoryUseCase(
            _currentUserMock.Object,
            _orderRepositoryMock.Object,
            _productRepositoryMock.Object
        );
    }

    private static Address CreateAddress()
    {
        return Address.Create(
            "Test Street 123",
            "Guadalajara",
            "Jalisco",
            "44100",
            "Mexico"
        );
    }
}