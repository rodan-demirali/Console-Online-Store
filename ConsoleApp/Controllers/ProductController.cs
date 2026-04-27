using System.Globalization;
using ConsoleApp.Handlers.ContextMenuHandlers;
using ConsoleApp.Helpers;
using ConsoleApp1;
using ConsoleMenu;
using StoreBLL.Services;
using StoreDAL.Data;

namespace ConsoleApp.Controllers
{
    public static class ProductController
    {
        private static StoreDbContext context = UserMenuController.Context;

        public static void AddProduct() => new ProductService(context).Add(InputHelper.ReadProductModel());

        public static void UpdateProduct() => new ProductService(context).Update(InputHelper.ReadProductModel());

        public static void DeleteProduct()
        {
            Console.WriteLine("Input Product ID to delete:");
            int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
            new ProductService(context).Delete(id);
        }

        public static void ShowProduct()
        {
            Console.WriteLine("Input Product ID to show:");
            int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
            Console.WriteLine(new ProductService(context).GetById(id));
        }

        public static void ShowAllProducts()
        {
            var service = new ProductService(context);
            var menu = new ContextMenu(new AdminContextMenuHandler(service, () => InputHelper.ReadProductModel()), service.GetAll);
            menu.Run();
        }

        public static void AddCategory() => new CategoryService(context).Add(InputHelper.ReadCategoryModel());

        public static void UpdateCategory() => new CategoryService(context).Update(InputHelper.ReadCategoryModel());

        public static void DeleteCategory()
        {
            Console.WriteLine("Input Category ID to delete:");
            int id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
            new CategoryService(context).Delete(id);
        }

        public static void ShowAllCategories()
        {
            var service = new CategoryService(context);
            var menu = new ContextMenu(new AdminContextMenuHandler(service, () => InputHelper.ReadCategoryModel()), service.GetAll);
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
            var menu = new ContextMenu(new AdminContextMenuHandler(service, () => InputHelper.ReadManufacturerModel()), service.GetAll);
            menu.Run();
        }
    }
}