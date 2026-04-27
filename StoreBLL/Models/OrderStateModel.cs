namespace StoreBLL.Models;

using System;
using System.Collections.Generic;

/// <summary>
/// Represents the state of an order in the business logic layer.
/// </summary>
public class OrderStateModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OrderStateModel"/> class.
    /// </summary>
    /// <param name="id">The unique identifier for the order state.</param>
    /// <param name="stateName">The name of the order state.</param>
    public OrderStateModel(int id, string stateName)
        : base(id)
    {
        this.StateName = stateName;
    }

    /// <summary>
    /// Gets or sets the name of the order state.
    /// </summary>
    public string StateName { get; set; }

    /// <summary>
    /// Returns a string that represents the current order state.
    /// </summary>
    /// <returns>A formatted string containing the order state ID and name.</returns>
    public override string ToString()
    {
        return $"Id:{this.Id} {this.StateName}";
    }
}