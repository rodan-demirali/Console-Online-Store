using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Interfaces;
using StoreBLL.Models;

namespace ConsoleApp.Handlers.ContextMenuHandlers;

public class ShoppingContextMenuHandler : ContextMenuHandler
{
    public ShoppingContextMenuHandler(ICrud service, Func<AbstractModel> readModel)
        : base(service, readModel)
    {
    }

    public static void CreateOrder()
    {
        int productId = int.Parse(Console.ReadLine() !, System.Globalization.CultureInfo.InvariantCulture);

        var newOrder = new CustomerOrderModel(0, DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), 1, 1);

        var orderService = new StoreBLL.Services.CustomerOrderService(ConsoleApp1.UserMenuController.Context);
        orderService.Add(newOrder);

        Console.WriteLine("Order created successfully with status: New Order");
    }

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