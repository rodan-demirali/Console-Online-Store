namespace ConsoleApp.Handlers.ContextMenuHandlers;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Interfaces;
using StoreBLL.Models;

/// <summary>
/// Handles the context menu actions available for orders.
/// </summary>
public class OrderContextMenuHandler : ContextMenuHandler
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OrderContextMenuHandler"/> class.
    /// </summary>
    /// <param name="service">The CRUD service used for data access.</param>
    /// <param name="readModel">A delegate to read model data from user input.</param>
    public OrderContextMenuHandler(ICrud service, Func<AbstractModel> readModel)
        : base(service, readModel)
    {
    }

    /// <summary>
    /// Removes an order from the database.
    /// </summary>
    public void RemoveItem()
    {
        Console.WriteLine("Input record ID that will be removed");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        this.service.Delete(id);
    }

    /// <summary>
    /// Edits an existing order's status in the database.
    /// </summary>
    public void EditItem()
    {
        Console.WriteLine("Input record ID that will be edited");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        var record = this.readModel();

        record.Id = id;

        this.service.Update(record);
    }

    /// <summary>
    /// Generates the menu items available for order management.
    /// </summary>
    /// <returns>An array of menu items for the order context menu.</returns>
    public override (ConsoleKey id, string caption, Action action)[] GenerateMenuItems()
    {
        (ConsoleKey id, string caption, Action action)[] array =
            {
                 (ConsoleKey.V, "View Details", this.GetItemDetails),
                 (ConsoleKey.C, "Change order status", this.EditItem),
            };
        return array;
    }
}