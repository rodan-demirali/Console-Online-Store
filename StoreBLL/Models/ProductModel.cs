namespace StoreBLL.Models;

/// <summary>
/// Represents a product model with details such as title, manufacturer, category, price, and description.
/// </summary>
public class ProductModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductModel"/> class.
    /// </summary>
    /// <param name="id">The unique identifier of the product.</param>
    /// <param name="titleId">The identifier of the product title.</param>
    /// <param name="manufacturerId">The identifier of the product manufacturer.</param>
    /// <param name="description">The description of the product.</param>
    /// <param name="price">The price of the product.</param>
    public ProductModel(int id, int titleId, int manufacturerId, string description, decimal price)
        : base(id)
    {
        this.TitleId = titleId;
        this.ManufacturerId = manufacturerId;
        this.Description = description;
        this.UnitPrice = price;
        this.TitleName = string.Empty; // Initialize to a default value
        this.ManufacturerName = string.Empty; // Initialize to a default value
        this.CategoryName = string.Empty; // Initialize to a default value
    }

    /// <summary>
    /// Gets or sets the identifier of the product title.
    /// </summary>
    public int TitleId { get; set; }

    /// <summary>
    /// Gets or sets the identifier of the product manufacturer.
    /// </summary>
    public int ManufacturerId { get; set; }

    /// <summary>
    /// Gets or sets the price of the product.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the description of the product.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the name of the product title.
    /// </summary>
    public string TitleName { get; set; }

    /// <summary>
    /// Gets or sets the name of the product manufacturer.
    /// </summary>
    public string ManufacturerName { get; set; }

    /// <summary>
    /// Gets or sets the name of the product category.
    /// </summary>
    public string CategoryName { get; set; }

    /// <summary>
    /// Returns a string representation of the product model.
    /// </summary>
    /// <returns>A string containing product details.</returns>
    public override string ToString()
    {
        return $"ID: {this.Id} | {this.TitleName} ({this.CategoryName}) | By: {this.ManufacturerName} | Price: ${this.UnitPrice} | Desc: {this.Description}";
    }
}