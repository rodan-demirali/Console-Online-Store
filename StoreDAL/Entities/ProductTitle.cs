namespace StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Represents a product title entity mapped to the product_titles table.
/// </summary>
[Table("product_titles")]
public class ProductTitle : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductTitle"/> class (EF Core parameterless constructor).
    /// </summary>
    public ProductTitle()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductTitle"/> class with specified values.
    /// </summary>
    /// <param name="id">The unique identifier of the product title.</param>
    /// <param name="title">The title/name of the product.</param>
    /// <param name="categoryId">The foreign key to the category.</param>
    public ProductTitle(int id, string title, int categoryId)
        : base(id)
    {
        this.Title = title;
        this.CategoryId = categoryId;
    }

    /// <summary>
    /// Gets or sets the product title. Maps to the 'product_title' column.
    /// </summary>
    [Column("product_title")]
    public string Title { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the category.
    /// </summary>
    [Column("category_id")]
    public int CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the category.
    /// </summary>
    public Category Category { get; set; }

    /// <summary>
    /// Gets or sets the collection of products belonging to this title.
    /// </summary>
    public virtual IList<Product> Products { get; set; }
}