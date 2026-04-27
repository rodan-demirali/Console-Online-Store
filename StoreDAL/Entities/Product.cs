namespace StoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Represents a product entity mapped to the products table.
/// </summary>
[Table("products")]
public class Product : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Product"/> class (EF Core parameterless constructor).
    /// </summary>
    public Product()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Product"/> class with specified values.
    /// </summary>
    /// <param name="id">The unique identifier of the product.</param>
    /// <param name="titleId">The foreign key to the product title.</param>
    /// <param name="manufacturerId">The foreign key to the manufacturer.</param>
    /// <param name="description">A descriptive comment about the product.</param>
    /// <param name="price">The unit price of the product.</param>
    public Product(int id, int titleId, int manufacturerId, string description, decimal price)
        : base(id)
    {
        this.TitleId = titleId;
        this.ManufacturerId = manufacturerId;
        this.Description = description;
        this.UnitPrice = price;
    }

    /// <summary>
    /// Gets or sets the foreign key to the product title.
    /// </summary>
    [Column("product_title_id")]
    public int TitleId { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the manufacturer.
    /// </summary>
    [Column("manufacturer_id")]
    public int ManufacturerId { get; set; }

    /// <summary>
    /// Gets or sets the unit price of the product.
    /// </summary>
    [Column("unit_price")]
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the descriptive comment for the product. Maps to the 'comment' column in the DB.
    /// </summary>
    [Column("comment")]
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the product title.
    /// </summary>
    public ProductTitle Title { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the manufacturer.
    /// </summary>
    public Manufacturer Manufacturer { get; set; }

    /// <summary>
    /// Gets or sets the collection of order details referencing this product.
    /// </summary>
    public virtual IList<OrderDetail> OrderDetails { get; set; }
}