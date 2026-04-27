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
/// Handles the context menu actions available to an Administrator.
/// </summary>
public class AdminContextMenuHandler : ContextMenuHandler
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdminContextMenuHandler"/> class.
    /// </summary>
    /// <param name="service">The CRUD service used for data access.</param>
    /// <param name="readModel">A delegate to read model data from user input.</param>
    public AdminContextMenuHandler(ICrud service, Func<AbstractModel> readModel)
        : base(service, readModel)
    {
    }

    /// <summary>
    /// Adds a new item to the database.
    /// </summary>
    public void AddItem()
    {
        this.service.Add(this.readModel());
    }

    /// <summary>
    /// Removes an item from the database.
    /// </summary>
    public void RemoveItem()
    {
        Console.WriteLine("Input record ID that will be removed");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        this.service.Delete(id);
    }

    /// <summary>
    /// Edits an existing item in the database.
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
    /// Generates the menu items available for administrators.
    /// </summary>
    /// <returns>An array of menu items for the admin context menu.</returns>
    public override (ConsoleKey id, string caption, Action action)[] GenerateMenuItems()
    {
        (ConsoleKey id, string caption, Action action)[] array =
            {
                (ConsoleKey.A, "Add Item", this.AddItem),
                (ConsoleKey.R, "Remove Item", this.RemoveItem),
                (ConsoleKey.E, "Edit Item", this.EditItem),
                (ConsoleKey.V, "View Details", this.GetItemDetails),
            };
        return array;
    }
}