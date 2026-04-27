namespace StoreBLL.Services
{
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
    /// Provides services for managing customer orders.
    /// </summary>
    public class CustomerOrderService : ICrud
    {
        private readonly ICustomerOrderRepository repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerOrderService"/> class.
        /// </summary>
        /// <param name="context">The database context used for data access.</param>
        public CustomerOrderService(StoreDbContext context)
        {
            this.repository = new CustomerOrderRepository(context);
        }

        /// <inheritdoc/>
        public void Add(AbstractModel model)
        {
            var orderModel = (CustomerOrderModel)model;
            var newOrder = new CustomerOrder(
                orderModel.Id,
                orderModel.OperationTime,
                orderModel.UserId,
                1);
            this.repository.Add(newOrder);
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
                .Select(o => new CustomerOrderModel(
                    o.Id,
                    o.OperationTime,
                    o.UserId,
                    o.OrderStateId)
                {
                    StateName = o.State?.StateName ?? string.Empty,
                });
        }

        /// <inheritdoc/>
        public AbstractModel GetById(int id)
        {
            var o = this.repository.GetById(id);
            if (o == null)
            {
                throw new InvalidOperationException($"CustomerOrder with ID {id} not found.");
            }

            return new CustomerOrderModel(
                o.Id,
                o.OperationTime,
                o.UserId,
                o.OrderStateId)
            {
                StateName = o.State?.StateName ?? string.Empty,
            };
        }

        /// <inheritdoc/>
        public void Update(AbstractModel model)
        {
            var orderModel = (CustomerOrderModel)model;
            var existingOrder = this.repository.GetById(orderModel.Id);
            if (existingOrder == null)
            {
                return;
            }

            int currentState = existingOrder.OrderStateId;
            int requestedState = orderModel.OrderStateId;

            bool isValidTransition =
                (currentState == 1 && (requestedState == 2 || requestedState == 3 || requestedState == 4))
                || (currentState == 4 && requestedState == 5)
                || (currentState == 5 && requestedState == 6)
                || (currentState == 6 && requestedState == 7)
                || (currentState == 7 && requestedState == 8);

            if (isValidTransition)
            {
                existingOrder.OrderStateId = requestedState;

                existingOrder.State = null;
            }

            existingOrder.OperationTime = orderModel.OperationTime;
            existingOrder.UserId = orderModel.UserId;

            this.repository.Update(existingOrder);
        }
    }
}