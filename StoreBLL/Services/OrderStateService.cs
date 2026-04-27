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
/// Provides services for managing order states.
/// </summary>
public class OrderStateService : ICrud
{
    private readonly OrderStateRepository repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="OrderStateService"/> class.
    /// </summary>
    /// <param name="context">The database context used for data access.</param>
    public OrderStateService(StoreDbContext context)
    {
        this.repository = new OrderStateRepository(context);
    }

    /// <inheritdoc/>
    public void Add(AbstractModel model)
    {
        var x = (OrderStateModel)model;
        this.repository.Add(new OrderState(x.Id, x.StateName));
    }

    /// <inheritdoc/>
    public void Delete(int modelId)
    {
        this.repository.DeleteById(modelId);
    }

    /// <inheritdoc/>
    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository.GetAll().Select(x => new OrderStateModel(x.Id, x.StateName));
    }

    /// <inheritdoc/>
    public AbstractModel GetById(int id)
    {
        var res = this.repository.GetById(id);
        if (res == null)
        {
            throw new InvalidOperationException($"Order state with ID {id} not found.");
        }

        return new OrderStateModel(res.Id, res.StateName);
    }

    /// <inheritdoc/>
    public void Update(AbstractModel model)
    {
        var x = (OrderStateModel)model;
        var existing = this.repository.GetById(x.Id);
        if (existing != null)
        {
            existing.StateName = x.StateName;
            this.repository.Update(existing);
        }
    }
}