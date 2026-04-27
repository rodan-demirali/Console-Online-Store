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
/// Provides services for managing product categories.
/// </summary>
public class CategoryService : ICrud
{
    private readonly CategoryRepository repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="CategoryService"/> class.
    /// </summary>
    /// <param name="context">The database context used for data access.</param>
    public CategoryService(StoreDbContext context)
    {
        this.repository = new CategoryRepository(context);
    }

    /// <inheritdoc/>
    public void Add(AbstractModel model)
    {
        var c = (CategoryModel)model;
        this.repository.Add(new Category(c.Id, c.Name));
    }

    /// <inheritdoc/>
    public void Delete(int modelId)
    {
        this.repository.DeleteById(modelId);
    }

    /// <inheritdoc/>
    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository.GetAll().Select(c => new CategoryModel(c.Id, c.Name));
    }

    /// <inheritdoc/>
    public AbstractModel GetById(int id)
    {
        var c = this.repository.GetById(id);
        if (c == null)
        {
            throw new InvalidOperationException($"Category with ID {id} not found.");
        }

        return new CategoryModel(c.Id, c.Name);
    }

    /// <inheritdoc/>
    public void Update(AbstractModel model)
    {
        var c = (CategoryModel)model;
        var existing = this.repository.GetById(c.Id);
        if (existing != null)
        {
            existing.Name = c.Name;
            this.repository.Update(existing);
        }
    }
}