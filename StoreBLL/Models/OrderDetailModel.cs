namespace StoreBLL.Models;
using System;

/// <summary>
/// Represents the details of an order, including product, price, and quantity.
/// </summary>
public class OrderDetailModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OrderDetailModel"/> class.
    /// </summary>
    /// <param name="id">The unique identifier of the order detail.</param>
    /// <param name="orderId">The identifier of the associated order.</param>
    /// <param name="productId">The identifier of the associated product.</param>
    /// <param name="price">The price of the product.</param>
    /// <param name="amount">The quantity of the product.</param>
    public OrderDetailModel(int id, int orderId, int productId, decimal price, int amount)
        : base(id)
    {
        this.OrderId = orderId;
        this.ProductId = productId;
        this.Price = price;
        this.ProductAmount = amount;
    }

    /// <summary>
    /// Gets or sets the identifier of the associated order.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the associated product.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the price of the product.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the quantity of the product.
    /// </summary>
    public int ProductAmount { get; set; }

    /// <summary>
    /// Returns a string representation of the order detail.
    /// </summary>
    /// <returns>A string that represents the order detail.</returns>
    public override string ToString()
    {
        return $"Detail ID: {this.Id} | Order ID: {this.OrderId} | Product ID: {this.ProductId} | Price: {this.Price} | Qty: {this.ProductAmount}";
    }
}