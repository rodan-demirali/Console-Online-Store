namespace StoreBLL.Models;

using System;
using System.Collections.Generic;

/// <summary>
/// Represents a customer order in the business logic layer.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="CustomerOrderModel"/> class.
/// </remarks>
/// <param name="id">The unique identifier for the order.</param>
/// <param name="operationTime">The time the order was placed or last modified.</param>
/// <param name="userId">The unique identifier of the user who placed the order.</param>
/// <param name="orderStateId">The identifier representing the current state of the order.</param>
public class CustomerOrderModel(int id, string operationTime, int userId, int orderStateId)
    : AbstractModel(id)
{
    /// <summary>
    /// Gets or sets the operation time of the order.
    /// </summary>
    public string OperationTime { get; set; } = operationTime;

    /// <summary>
    /// Gets or sets the identifier of the user who placed the order.
    /// </summary>
    public int UserId { get; set; } = userId;

    /// <summary>
    /// Gets or sets the identifier representing the current state of the order.
    /// </summary>
    public int OrderStateId { get; set; } = orderStateId;

    /// <summary>
    /// Gets or sets the human-readable name of the order's state.
    /// </summary>
    public string? StateName { get; set; }

    /// <summary>
    /// Returns a string that represents the current order.
    /// </summary>
    /// <returns>A formatted string containing the order ID, User ID, Time, and Status.</returns>
    public override string ToString()
    {
        return $"Order ID: {this.Id} | User ID: {this.UserId} | Time: {this.OperationTime} | Status: {this.StateName ?? this.OrderStateId.ToString()}";
    }
}