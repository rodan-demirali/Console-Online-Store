namespace StoreDAL.Entities;
using StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Represents a product category entity mapped to the categories table.
/// </summary>
[Table("categories")]
public class Category : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Category"/> class (EF Core parameterless constructor).
    /// </summary>
    public Category()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Category"/> class with specified values.
    /// </summary>
    /// <param name="id">The unique identifier of the category.</param>
    /// <param name="name">The name of the category.</param>
    public Category(int id, string name)
        : base(id)
    {
        this.Name = name;
    }

    /// <summary>
    /// Gets or sets the category name.
    /// </summary>
    [Column("category_name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the collection of product titles that belong to this category.
    /// </summary>
    public virtual IList<ProductTitle> Titles { get; set; }
}