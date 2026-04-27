namespace StoreBLL.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using StoreBLL.Interfaces;
using StoreBLL.Models;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Repository;

/// <summary>
/// Provides services for managing product titles.
/// </summary>
public class ProductTitleService : ICrud
{
    private readonly ProductTitleRepository repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductTitleService"/> class.
    /// </summary>
    /// <param name="context">The database context used for data access.</param>
    public ProductTitleService(StoreDbContext context)
    {
        this.repository = new ProductTitleRepository(context);
    }

    /// <inheritdoc/>
    public void Add(AbstractModel model)
    {
        var p = (ProductTitleModel)model;
        this.repository.Add(new ProductTitle(p.Id, p.Title, p.CategoryId));
    }

    /// <inheritdoc/>
    public void Delete(int modelId)
    {
        this.repository.DeleteById(modelId);
    }

    /// <inheritdoc/>
    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository.GetAll()
            .Select(p => new ProductTitleModel(p.Id, p.Title, p.CategoryId)
            {
                CategoryName = p.Category?.Name ?? string.Empty,
            });
    }

    /// <inheritdoc/>
    public AbstractModel GetById(int id)
    {
        var p = this.repository.GetById(id);

        if (p == null)
        {
            throw new InvalidOperationException($"Product Title with ID {id} not found.");
        }

        return new ProductTitleModel(p.Id, p.Title, p.CategoryId)
        {
            CategoryName = p.Category?.Name ?? string.Empty,
        };
    }

    /// <inheritdoc/>
    public void Update(AbstractModel model)
    {
        var p = (ProductTitleModel)model;
        var existing = this.repository.GetById(p.Id);
        if (existing != null)
        {
            existing.Title = p.Title;
            existing.CategoryId = p.CategoryId;
            this.repository.Update(existing);
        }
    }
}