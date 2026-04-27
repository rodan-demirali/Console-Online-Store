namespace StoreBLL.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using StoreBLL.Interfaces;
    using StoreBLL.Models;
    using StoreDAL.Data;
    using StoreDAL.Entities;
    using StoreDAL.Repository;

    /// <summary>
    /// Service class for managing order details.
    /// </summary>
    public class OrderDetailService : ICrud
    {
        private readonly OrderDetailRepository repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrderDetailService"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        public OrderDetailService(StoreDbContext context)
        {
            this.repository = new OrderDetailRepository(context);
        }

        /// <inheritdoc/>
        public void Add(AbstractModel model)
        {
            var detailModel = (OrderDetailModel)model;
            this.repository.Add(new OrderDetail(detailModel.Id, detailModel.OrderId, detailModel.ProductId, detailModel.Price, detailModel.ProductAmount));
        }

        /// <inheritdoc/>
        public void Delete(int modelId)
        {
            this.repository.DeleteById(modelId);
        }

        /// <inheritdoc/>
        public IEnumerable<AbstractModel> GetAll()
        {
            return this.repository.GetAll().Select(d => new OrderDetailModel(d.Id, d.OrderId, d.ProductId, d.Price, d.ProductAmount));
        }

        /// <inheritdoc/>
        public AbstractModel GetById(int id)
        {
            var d = this.repository.GetById(id);
            if (d == null)
            {
                throw new InvalidOperationException($"OrderDetail with ID {id} not found.");
            }

            return new OrderDetailModel(d.Id, d.OrderId, d.ProductId, d.Price, d.ProductAmount);
        }

        /// <inheritdoc/>
        public void Update(AbstractModel model)
        {
            var detailModel = (OrderDetailModel)model;
            var existingDetail = this.repository.GetById(detailModel.Id);

            if (existingDetail != null)
            {
                existingDetail.OrderId = detailModel.OrderId;
                existingDetail.ProductId = detailModel.ProductId;
                existingDetail.Price = detailModel.Price;
                existingDetail.ProductAmount = detailModel.ProductAmount;

                this.repository.Update(existingDetail);
            }
        }
    }
}