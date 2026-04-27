namespace ConsoleApp.Services;
using ConsoleApp.Controllers;
using ConsoleApp.Handlers.ContextMenuHandlers;
using ConsoleApp.Helpers;
using ConsoleApp1;
using ConsoleMenu;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreDAL.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public static class UserController
{
    private static StoreDbContext context = UserMenuController.Context;

    public static void AddUser() => new UserService(context).Add(InputHelper.ReadUserModel());

    public static void UpdateUser() => new UserService(context).Update(InputHelper.ReadUserModel());

    public static void DeleteUser()
    {
        Console.WriteLine("Input User ID to delete:");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        new UserService(context).Delete(id);
    }

    public static void ShowUser()
    {
        Console.WriteLine("Input User ID to show:");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        Console.WriteLine(new UserService(context).GetById(id));
    }

    public static void ShowAllUsers()
    {
        var service = new UserService(context);
        var menu = new ContextMenu(new AdminContextMenuHandler(service, () => InputHelper.ReadUserModel()), service.GetAll);
        menu.Run();
    }

    public static void AddUserRole() => new UserRoleService(context).Add(InputHelper.ReadUserRoleModel());

    public static void UpdateUserRole() => new UserRoleService(context).Update(InputHelper.ReadUserRoleModel());

    public static void DeleteUserRole()
    {
        Console.WriteLine("Input User Role ID to delete:");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        new UserRoleService(context).Delete(id);
    }

    public static void ShowAllUserRoles()
    {
        var service = new UserRoleService(context);
        var menu = new ContextMenu(new AdminContextMenuHandler(service, InputHelper.ReadUserRoleModel), service.GetAll);
        menu.Run();
    }

    public static void AddProductTitle() => new ProductTitleService(context).Add(InputHelper.ReadProductTitleModel());

    public static void UpdateProductTitle() => new ProductTitleService(context).Update(InputHelper.ReadProductTitleModel());

    public static void DeleteProductTitle()
    {
        Console.WriteLine("Input Product Title ID to delete:");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        new ProductTitleService(context).Delete(id);
    }

    public static void ShowAllProductTitles()
    {
        var service = new ProductTitleService(context);
        var menu = new ContextMenu(new AdminContextMenuHandler(service, () => InputHelper.ReadProductTitleModel()), service.GetAll);
        menu.Run();
    }

    public static void AddManufacturer() => new ManufacturerService(context).Add(InputHelper.ReadManufacturerModel());

    public static void UpdateManufacturer() => new ManufacturerService(context).Update(InputHelper.ReadManufacturerModel());

    public static void DeleteManufacturer()
    {
        Console.WriteLine("Input Manufacturer ID to delete:");
        int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        new ManufacturerService(context).Delete(id);
    }

    public static void ShowAllManufacturers()
    {
        var service = new ManufacturerService(context);
        var menu = new ContextMenu(new AdminContextMenuHandler(service, InputHelper.ReadManufacturerModel), service.GetAll);
        menu.Run();
    }

    public static void RegisterUser()
    {
        Console.WriteLine("--- Register New Account ---");
        var userModel = InputHelper.ReadUserModel();
        new UserService(context).Add(userModel);
        Console.WriteLine("Registration successful. Please login.");
    }
}
