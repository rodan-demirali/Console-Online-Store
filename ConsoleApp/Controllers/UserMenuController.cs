using ConsoleMenu;
using ConsoleMenu.Builder;
using StoreDAL.Data;
using StoreDAL.Data.InitDataFactory;

namespace ConsoleApp1;

/// <summary>
/// Defines the roles available for users.
/// </summary>
public enum UserRoles
{
    Guest,
    Administrator,
    RegistredCustomer,
}

/// <summary>
/// Controls the user menu, login, and application state.
/// </summary>
public static class UserMenuController
{
    private static readonly Dictionary<UserRoles, Menu> RolesToMenu;
    private static UserRoles userRole;
    private static StoreDbContext context;

    static UserMenuController()
    {
        UserId = 0;
        userRole = UserRoles.Guest;
        RolesToMenu = new Dictionary<UserRoles, Menu>();
        var factory = new StoreDbFactory(new TestDataFactory());
        context = factory.CreateContext();
        RolesToMenu.Add(UserRoles.Guest, new GuestMainMenu().Create(context));
        RolesToMenu.Add(UserRoles.RegistredCustomer, new UserMainMenu().Create(context));
        RolesToMenu.Add(UserRoles.Administrator, new AdminMainMenu().Create(context));
    }

    /// <summary>
    /// Gets the ID of the currently logged-in user.
    /// </summary>
    public static int UserId { get; private set; }

    /// <summary>
    /// Gets the database context.
    /// </summary>
    public static StoreDbContext Context
    {
        get { return context; }
    }

    /// <summary>
    /// Handles user login.
    /// </summary>
    public static void Login()
    {
        Console.WriteLine("Login: ");
        var login = Console.ReadLine();
        Console.WriteLine("Password: ");
        var password = Console.ReadLine();
        byte[] bytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(password!));
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        foreach (byte b in bytes)
        {
            builder.Append(b.ToString("x2", System.Globalization.CultureInfo.InvariantCulture));
        }

        password = builder.ToString();

        var user = context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

        if (user != null)
        {
            UserId = user.Id;
            userRole = (UserRoles)user.RoleId;
            Console.WriteLine($"Welcome back, {user.Name}!");
        }
        else
        {
            Console.WriteLine("Invalid login or password.");
        }
    }

    /// <summary>
    /// Handles user logout.
    /// </summary>
    public static void Logout()
    {
        UserId = 0;
        userRole = UserRoles.Guest;
    }

    /// <summary>
    /// Starts the main menu loop.
    /// </summary>
    public static void Start()
    {
        ConsoleKey resKey;
        bool updateItems = true;
        do
        {
            resKey = RolesToMenu[userRole].RunOnce(ref updateItems);
        }
        while (resKey != ConsoleKey.Escape);
    }
}