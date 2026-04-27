namespace ConsoleApp.Handlers.ContextMenuHandlers;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Interfaces;
using StoreBLL.Models;

/// <summary>
/// Handles the context menu actions available for shopping and product selection.
/// </summary>
public class ShoppingContextMenuHandler : ContextMenuHandler
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ShoppingContextMenuHandler"/> class.
    /// </summary>
    /// <param name="service">The CRUD service used for data access.</param>
    /// <param name="readModel">A delegate to read model data from user input.</param>
    public ShoppingContextMenuHandler(ICrud service, Func<AbstractModel> readModel)
        : base(service, readModel)
    {
    }

    /// <summary>
    /// Creates a new customer order for the currently logged-in user.
    /// </summary>
    public static void CreateOrder()
    {
        int loggedInUserId = ConsoleApp1.UserMenuController.UserId;

        var newOrder = new CustomerOrderModel(
            0,
            DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            loggedInUserId,
            1);

        var orderService = new StoreBLL.Services.CustomerOrderService(ConsoleApp1.UserMenuController.Context);
        orderService.Add(newOrder);

        Console.WriteLine("Order created successfully with status: New Order");
    }

    /// <summary>
    /// Generates the menu items available for the shopping context menu.
    /// </summary>
    /// <returns>An array of menu items for shopping.</returns>
    public override (ConsoleKey id, string caption, Action action)[] GenerateMenuItems()
    {
        (ConsoleKey id, string caption, Action action)[] array =
            {
                 (ConsoleKey.V, "View Details", this.GetItemDetails),
                 (ConsoleKey.A, "Add item to chart and create order", CreateOrder),
            };
        return array;
    }
}