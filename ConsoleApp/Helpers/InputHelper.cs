namespace ConsoleApp.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Models;

internal static class InputHelper
{
    public static ProductTitleModel ReadProductTitleModel()
    {
        Console.WriteLine("Input Product Title Id:");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Title:");
        var title = Console.ReadLine();
        Console.WriteLine("Input Category Id:");
        var catId = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        return new ProductTitleModel(id, title!, catId);
    }

    public static CategoryModel ReadCategoryModel()
    {
        Console.WriteLine("Input Category Id:");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Category Name:");
        var name = Console.ReadLine();
        return new CategoryModel(id, name!);
    }

    public static ManufacturerModel ReadManufacturerModel()
    {
        Console.WriteLine("Input Manufacturer Id:");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Manufacturer Name:");
        var name = Console.ReadLine();
        return new ManufacturerModel(id, name!);
    }

    public static OrderStateModel ReadOrderStateModel()
    {
        Console.WriteLine("Input State Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input State Name");
        var name = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        return new OrderStateModel(id, name);
    }

    public static UserRoleModel ReadUserRoleModel()
    {
        Console.WriteLine("Input User Role Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input User Role Name");
        var name = Console.ReadLine();
        ArgumentNullException.ThrowIfNull(name);
        return new UserRoleModel(id, name);
    }

    public static UserModel ReadUserModel()
    {
        Console.WriteLine("Input User Id:");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input First Name:");
        var name = Console.ReadLine();
        Console.WriteLine("Input Last Name:");
        var lastName = Console.ReadLine();
        Console.WriteLine("Input Login:");
        var login = Console.ReadLine();
        Console.WriteLine("Input Password:");
        var password = Console.ReadLine();
        Console.WriteLine("Input Role Id:");
        var roleId = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        return new UserModel(id, name!, lastName!, login!, password!, roleId);
    }

    public static ProductModel ReadProductModel()
    {
        Console.WriteLine("Input Product Id:");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Title Id:");
        var titleId = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Manufacturer Id:");
        var manId = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Description:");
        var desc = Console.ReadLine();
        Console.WriteLine("Input Unit Price:");
        var price = decimal.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        return new ProductModel(id, titleId, manId, desc!, price);
    }

    public static AbstractModel ReadCustomerOrderModel()
    {
        Console.WriteLine("Input Order Id (Enter 0 for new):");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Operation Time (e.g., 2026-05-01):");
        var time = Console.ReadLine();
        Console.WriteLine("Input User Id:");
        var userId = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Order State Id (Enter 1 for new):");
        var stateId = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        return new CustomerOrderModel(id, time!, userId, stateId);
    }

    public static AbstractModel ReadOrderDetailModel()
    {
        Console.WriteLine("Input Order Detail Id (Enter 0 for new):");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Order Id:");
        var orderId = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Product Id:");
        var productId = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Price:");
        var price = decimal.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine("Input Amount:");
        var amount = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        return new OrderDetailModel(id, orderId, productId, price, amount);
    }
}