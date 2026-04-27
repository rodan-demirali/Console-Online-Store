namespace StoreDAL.Repository;

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Interfaces;

public class CustomerOrderRepository : AbstractRepository, ICustomerOrderRepository
{
    private readonly DbSet<CustomerOrder> dbSet;

    public CustomerOrderRepository(StoreDbContext context)
        : base(context)
    {
        ArgumentNullException.ThrowIfNull(context);
        this.dbSet = context.Set<CustomerOrder>();
    }

    public void Add(CustomerOrder entity)
    {
        this.dbSet.Add(entity);
        this.context.SaveChanges();
    }

    public void Delete(CustomerOrder entity)
    {
        this.dbSet.Remove(entity);
        this.context.SaveChanges();
    }

    public void DeleteById(int id)
    {
        var entity = this.dbSet.Find(id);
        if (entity != null)
        {
            this.dbSet.Remove(entity);
            this.context.SaveChanges();
        }
    }

    public IEnumerable<CustomerOrder> GetAll()
    {
        return this.dbSet
            .Include(o => o.State)
            .Include(o => o.User)
            .Include(o => o.Details)
            .ThenInclude(d => d.Product)
            .ToList();
    }

    public IEnumerable<CustomerOrder> GetAll(int pageNumber, int rowCount)
    {
        return this.dbSet
            .Include(o => o.State)
            .Include(o => o.User)
            .Include(o => o.Details)
            .ThenInclude(d => d.Product)
            .Skip((pageNumber - 1) * rowCount)
            .Take(rowCount)
            .ToList();
    }

    public CustomerOrder GetById(int id)
    {
        return this.dbSet
            .Include(o => o.State)
            .Include(o => o.User)
            .Include(o => o.Details)
            .ThenInclude(d => d.Product)
            .FirstOrDefault(o => o.Id == id);
    }

    public void Update(CustomerOrder entity)
    {
        this.context.Entry(entity).State = EntityState.Modified;
        this.context.SaveChanges();
    }
}