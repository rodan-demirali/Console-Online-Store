using ConsoleApp.Controllers;
using ConsoleApp.Services;
using ConsoleApp1;
using StoreDAL.Data;

namespace ConsoleMenu.Builder;

public class UserMainMenu : AbstractMenuCreator
{
    public override (ConsoleKey id, string caption, Action action)[] GetMenuItems(StoreDbContext context)
    {
        return new[]
                {
            (ConsoleKey.F1, "Logout", UserMenuController.Logout),
            (ConsoleKey.F2, "Show product list", (Action)ProductController.ShowAllProducts),
            (ConsoleKey.F3, "Show order list", (Action)ShopController.ShowAllOrders),
            (ConsoleKey.F4, "Cancel order", () => { Console.WriteLine("Please go to 'Show order list' (F3), select your order, and change status to 'Canceled by user' (Id: 2)."); }),
            (ConsoleKey.F5, "Confirm order delivery", () => { Console.WriteLine("Please go to 'Show order list' (F3), select your order, and change status to 'Delivery confirmed by client' (Id: 8)."); }),
                };
    }
}