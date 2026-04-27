namespace StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Represents an order line-item entity mapped to the customer_order_details table.
/// </summary>
[Table("customer_order_details")]
public class OrderDetail : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OrderDetail"/> class (EF Core parameterless constructor).
    /// </summary>
    public OrderDetail()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="OrderDetail"/> class with specified values.
    /// </summary>
    /// <param name="id">The unique identifier of the order detail.</param>
    /// <param name="orderId">The foreign key to the parent customer order.</param>
    /// <param name="productId">The foreign key to the product.</param>
    /// <param name="price">The price of the product at time of order.</param>
    /// <param name="amount">The quantity ordered.</param>
    public OrderDetail(int id, int orderId, int productId, decimal price, int amount)
        : base(id)
    {
        this.OrderId = orderId;
        this.ProductId = productId;
        this.Price = price;
        this.ProductAmount = amount;
    }

    /// <summary>
    /// Gets or sets the foreign key to the parent order. Maps to the 'customer_order_id' column.
    /// </summary>
    [Column("customer_order_id")]
    public int OrderId { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the product.
    /// </summary>
    [Column("product_id")]
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the price of the product at time of order.
    /// </summary>
    [Column("price")]
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the quantity of the product ordered.
    /// </summary>
    [Column("product_amount")]
    public int ProductAmount { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the parent order.
    /// </summary>
    public CustomerOrder Order { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the product.
    /// </summary>
    public Product Product { get; set; }
}