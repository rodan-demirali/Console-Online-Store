using ConsoleApp.Controllers;
using ConsoleApp.Services;
using ConsoleApp1;
using StoreDAL.Data;

namespace ConsoleMenu.Builder;

public class AdminMainMenu : AbstractMenuCreator
{
    public override (ConsoleKey id, string caption, Action action)[] GetMenuItems(StoreDbContext context)
    {
        return new[]
                {
            (ConsoleKey.F1, "Logout", UserMenuController.Logout),
            (ConsoleKey.F2, "Show product list", (Action)ProductController.ShowAllProducts),
            (ConsoleKey.F3, "Show categories", (Action)ProductController.ShowAllCategories),
            (ConsoleKey.F4, "Show manufacturers", (Action)ProductController.ShowAllManufacturers),
            (ConsoleKey.F5, "Show order list", (Action)ShopController.ShowAllOrders),
            (ConsoleKey.F6, "Show all users", (Action)UserController.ShowAllUsers),
            (ConsoleKey.F7, "User roles", (Action)UserController.ShowAllUserRoles),
            (ConsoleKey.F8, "Order states", (Action)ShopController.ShowAllOrderStates),
                };
    }
}