using ECommerce.Domain.Models;

namespace ECommerce.Domain.Tests;

public class InventoryModelTests
{
    [Fact]
    public void PurchaseOrder_AddItemsCalculatesTotalAndReceiveSetsTimestamp()
    {
        var purchaseOrder = PurchaseOrder.Create(Guid.NewGuid());
        purchaseOrder.AddItem(Guid.NewGuid(), "Product", 2, 12.50m);
        purchaseOrder.AddItem(Guid.NewGuid(), "Another product", 1, 5m);

        Assert.Equal(30m, purchaseOrder.Total);

        purchaseOrder.MarkAsReceived();

        Assert.Equal(PurchaseOrderStatus.Received, purchaseOrder.Status);
        Assert.NotNull(purchaseOrder.ReceivedAt);
    }

    [Fact]
    public void PurchaseOrder_CannotBeReceivedWithoutItemsOrChangedAfterCancellation()
    {
        var emptyOrder = PurchaseOrder.Create(Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(() => emptyOrder.MarkAsReceived());

        var cancelledOrder = PurchaseOrder.Create(Guid.NewGuid());
        cancelledOrder.Cancel();

        Assert.Throws<InvalidOperationException>(() =>
            cancelledOrder.AddItem(Guid.NewGuid(), "Product", 1, 1m));
        Assert.Throws<InvalidOperationException>(() => cancelledOrder.MarkAsReceived());
    }

    [Fact]
    public void PurchaseOrderAddItem_RejectsInvalidInputs()
    {
        var purchaseOrder = PurchaseOrder.Create(Guid.NewGuid());

        Assert.Throws<ArgumentException>(() =>
            purchaseOrder.AddItem(Guid.Empty, "Product", 1, 1m));
        Assert.Throws<ArgumentException>(() =>
            purchaseOrder.AddItem(Guid.NewGuid(), " ", 1, 1m));
        Assert.Throws<ArgumentException>(() =>
            purchaseOrder.AddItem(Guid.NewGuid(), "Product", 0, 1m));
        Assert.Throws<ArgumentException>(() =>
            purchaseOrder.AddItem(Guid.NewGuid(), "Product", 1, -1m));
    }

    [Fact]
    public void SupplierUpdateAndSetActive_ChangeStoredValues()
    {
        var supplier = Supplier.Create("Supplier");

        supplier.Update("Updated supplier", "Contact", "contact@example.com", "555");
        supplier.SetActive(false);

        Assert.Equal("Updated supplier", supplier.Name);
        Assert.Equal("Contact", supplier.ContactName);
        Assert.Equal("contact@example.com", supplier.Email);
        Assert.Equal("555", supplier.Phone);
        Assert.False(supplier.IsActive);
    }

    [Fact]
    public void StockMovementCreate_StoresAdjustmentDetailsAndRejectsZeroQuantity()
    {
        var productId = Guid.NewGuid();
        var referenceId = Guid.NewGuid();

        var movement = StockMovement.Create(
            productId,
            "Product",
            -2,
            StockMovementReason.Adjustment,
            referenceId,
            "admin@example.com");

        Assert.Equal(productId, movement.ProductId);
        Assert.Equal(-2, movement.Quantity);
        Assert.Equal(referenceId, movement.ReferenceId);
        Assert.Equal("admin@example.com", movement.CreatedBy);
        Assert.Throws<ArgumentException>(() =>
            StockMovement.Create(productId, "Product", 0, StockMovementReason.Adjustment));
    }
}
