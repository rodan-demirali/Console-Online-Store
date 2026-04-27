namespace StoreBLL.Models;

using System;
using StoreDAL.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Represents a product category in the business logic layer.
/// </summary>
public class CategoryModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryModel"/> class.
    /// </summary>
    /// <param name="id">The unique identifier for the category.</param>
    /// <param name="name">The name of the category.</param>
    public CategoryModel(int id, string name)
        : base(id)
    {
        this.Name = name; // Make sure this is here so the name actually saves!
    }

    /// <summary>
    /// Gets or sets the name of the category.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Returns a string that represents the current category.
    /// </summary>
    /// <returns>A formatted string containing the category ID and Name.</returns>
    public override string ToString()
    {
        return $"Category ID: {this.Id} | Name: {this.Name}";
    }
}