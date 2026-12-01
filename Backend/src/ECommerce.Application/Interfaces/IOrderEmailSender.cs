using ECommerce.Domain.Entities;

namespace ECommerce.Application.Interfaces;

public interface IOrderEmailSender
{
    Task SendOrderConfirmation(Order order);
}