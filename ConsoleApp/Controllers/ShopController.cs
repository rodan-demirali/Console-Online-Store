namespace ConsoleApp.Services;

using System;
using System.Globalization;
using ConsoleApp.Handlers.ContextMenuHandlers;
using ConsoleApp.Helpers;
using ConsoleApp1;
using ConsoleMenu;
using StoreBLL.Services;
using StoreDAL.Data;

public static class ShopController
{
    private static StoreDbContext context = UserMenuController.Context;

    public static void AddOrder() => new CustomerOrderService(context).Add(InputHelper.ReadCustomerOrderModel());

    public static void UpdateOrder() => new CustomerOrderService(context).Update(InputHelper.ReadCustomerOrderModel());

    public static void DeleteOrder()
    {
        Console.WriteLine("Input Order ID to delete:");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        new CustomerOrderService(context).Delete(id);
    }

    public static void ShowOrder()
    {
        Console.WriteLine("Input Order ID to show:");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine(new CustomerOrderService(context).GetById(id));
    }

    public static void ShowAllOrders()
    {
        var service = new CustomerOrderService(context);

        // FIX: Use the fully qualified namespace path to explicitly tell the compiler which class to use
        var handler = new ConsoleApp.Handlers.ContextMenuHandlers.OrderContextMenuHandler(service, () => InputHelper.ReadCustomerOrderModel());
        var menu = new ContextMenu(handler.GenerateMenuItems, service.GetAll);

        menu.Run();
    }

    public static void AddOrderDetails() => new OrderDetailService(context).Add(InputHelper.ReadOrderDetailModel());

    public static void UpdateOrderDetails() => new OrderDetailService(context).Update(InputHelper.ReadOrderDetailModel());

    public static void DeleteOrderDetails()
    {
        Console.WriteLine("Input Order Detail ID to delete:");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        new OrderDetailService(context).Delete(id);
    }

    public static void ShowAllOrderDetails()
    {
        var service = new OrderDetailService(context);

        var handler = new AdminContextMenuHandler(service, () => InputHelper.ReadOrderDetailModel());
        var menu = new ContextMenu(handler, service.GetAll);

        menu.Run();
    }

    public static void ProcessOrder()
    {
        Console.WriteLine("Processing Order...");
        Console.WriteLine("Order has been placed into the queue for the delivery company.");
    }

    public static void ShowAllOrderStates()
    {
        var service = new OrderStateService(context);

        var handler = new AdminContextMenuHandler(service, () => InputHelper.ReadOrderStateModel());
        var menu = new ContextMenu(handler, service.GetAll);

        menu.Run();
    }
}