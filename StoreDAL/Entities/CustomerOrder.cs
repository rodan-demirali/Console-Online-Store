namespace StoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Represents a customer order entity mapped to the customer_orders table.
/// </summary>
[Table("customer_orders")]
public class CustomerOrder : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CustomerOrder"/> class (EF Core parameterless constructor).
    /// </summary>
    public CustomerOrder()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomerOrder"/> class with specified values.
    /// </summary>
    /// <param name="id">The unique identifier of the order.</param>
    /// <param name="operationTime">The timestamp of the order operation.</param>
    /// <param name="userId">The ID of the user who placed the order.</param>
    /// <param name="orderStateId">The ID of the current order state.</param>
    public CustomerOrder(int id, string operationTime, int userId, int orderStateId)
        : base(id)
    {
        this.OperationTime = operationTime;
        this.UserId = userId;
        this.OrderStateId = orderStateId;
    }

    /// <summary>
    /// Gets or sets the foreign key to the user. Maps to the 'customer_id' column in the DB.
    /// </summary>
    [Column("customer_id")]
    public int UserId { get; set; }

    /// <summary>
    /// Gets or sets the timestamp of the order operation.
    /// </summary>
    [Column("operation_time")]
    public string OperationTime { get; set; }

    /// <summary>
    /// Gets or sets the foreign key to the order state.
    /// </summary>
    [Column("order_state_id")]
    public int OrderStateId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the user who placed the order.
    /// </summary>
    public User User { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the current order state.
    /// </summary>
    public OrderState State { get; set; }

    /// <summary>
    /// Gets or sets the collection of order line items.
    /// </summary>
    public virtual IList<OrderDetail> Details { get; set; }
}