using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces;

public interface IOrderEmailSender
{
    Task SendOrderStatusUpdate(Order order);
}