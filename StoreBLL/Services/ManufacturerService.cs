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
/// Provides services for managing product manufacturers.
/// </summary>
public class ManufacturerService : ICrud
{
    private readonly ManufacturerRepository repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="ManufacturerService"/> class.
    /// </summary>
    /// <param name="context">The database context used for data access.</param>
    public ManufacturerService(StoreDbContext context)
    {
        this.repository = new ManufacturerRepository(context);
    }

    /// <inheritdoc/>
    public void Add(AbstractModel model)
    {
        var m = (ManufacturerModel)model;
        this.repository.Add(new Manufacturer(m.Id, m.Name));
    }

    /// <inheritdoc/>
    public void Delete(int modelId)
    {
        this.repository.DeleteById(modelId);
    }

    /// <inheritdoc/>
    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository.GetAll().Select(m => new ManufacturerModel(m.Id, m.Name));
    }

    /// <inheritdoc/>
    public AbstractModel GetById(int id)
    {
        var m = this.repository.GetById(id);
        if (m == null)
        {
            throw new InvalidOperationException($"Manufacturer with ID {id} not found.");
        }

        return new ManufacturerModel(m.Id, m.Name);
    }

    /// <inheritdoc/>
    public void Update(AbstractModel model)
    {
        var m = (ManufacturerModel)model;
        var existing = this.repository.GetById(m.Id);
        if (existing != null)
        {
            existing.Name = m.Name;
            this.repository.Update(existing);
        }
    }
}