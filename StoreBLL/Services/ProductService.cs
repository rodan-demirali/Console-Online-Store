namespace StoreBLL.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using StoreBLL.Interfaces;
using StoreBLL.Models;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Interfaces;
using StoreDAL.Repository;

/// <summary>
/// Provides CRUD operations for products.
/// </summary>
public class ProductService : ICrud
{
    private readonly IProductRepository repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductService"/> class.
    /// </summary>
    /// <param name="context">The database context used to access product data.</param>
    public ProductService(StoreDbContext context)
    {
        this.repository = new ProductRepository(context);
    }

    /// <summary>
    /// Adds a new product.
    /// </summary>
    /// <param name="model">The model containing product data.</param>
    public void Add(AbstractModel model)
    {
        var p = (ProductModel)model;
        this.repository.Add(new Product(p.Id, p.TitleId, p.ManufacturerId, p.Description, p.UnitPrice));
    }

    /// <summary>
    /// Deletes a product by its identifier.
    /// </summary>
    /// <param name="modelId">The identifier of the product to delete.</param>
    public void Delete(int modelId)
    {
        this.repository.DeleteById(modelId);
    }

    /// <summary>
    /// Retrieves all products.
    /// </summary>
    /// <returns>A collection of product models.</returns>
    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository.GetAll()
            .Select(p => new ProductModel(p.Id, p.TitleId, p.ManufacturerId, p.Description, p.UnitPrice)
            {
                TitleName = p.Title?.Title ?? string.Empty,
                CategoryName = p.Title?.Category?.Name ?? string.Empty,
                ManufacturerName = p.Manufacturer?.Name ?? string.Empty,
            });
    }

    /// <summary>
    /// Retrieves a product by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the product.</param>
    /// <returns>The corresponding product model.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the product is not found.</exception>
    public AbstractModel GetById(int id)
    {
        var p = this.repository.GetById(id);
        if (p == null)
        {
            throw new InvalidOperationException($"Product with ID {id} not found.");
        }

        return new ProductModel(p.Id, p.TitleId, p.ManufacturerId, p.Description, p.UnitPrice)
        {
            TitleName = p.Title?.Title ?? string.Empty,
            CategoryName = p.Title?.Category?.Name ?? string.Empty,
            ManufacturerName = p.Manufacturer?.Name ?? string.Empty,
        };
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="model">The model containing updated product data.</param>
    public void Update(AbstractModel model)
    {
        var p = (ProductModel)model;
        var existing = this.repository.GetById(p.Id);

        if (existing != null)
        {
            existing.TitleId = p.TitleId;
            existing.ManufacturerId = p.ManufacturerId;
            existing.UnitPrice = p.UnitPrice;
            existing.Description = p.Description;

            this.repository.Update(existing);
        }
    }
}