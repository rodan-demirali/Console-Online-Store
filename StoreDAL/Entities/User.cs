namespace StoreDAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

/// <summary>
/// Represents a user entity mapped to the users table.
/// </summary>
[Table("users")]
public class User : BaseEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="User"/> class (EF Core parameterless constructor).
    /// </summary>
    public User()
        : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="User"/> class with specified values.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <param name="name">The first name of the user.</param>
    /// <param name="lastName">The last name of the user.</param>
    /// <param name="login">The login username of the user.</param>
    /// <param name="password">The hashed password of the user.</param>
    /// <param name="roleId">The role ID assigned to the user.</param>
    public User(int id, string name, string lastName, string login, string password, int roleId)
        : base(id)
    {
        this.Name = name;
        this.LastName = lastName;
        this.Login = login;
        this.Password = password;
        this.RoleId = roleId;
    }

    /// <summary>
    /// Gets or sets the first name of the user.
    /// </summary>
    [Column("first_name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the last name of the user.
    /// </summary>
    [Column("last_name")]
    public string LastName { get; set; }

    /// <summary>
    /// Gets or sets the login username.
    /// </summary>
    [Column("login")]
    public string Login { get; set; }

    /// <summary>
    /// Gets or sets the hashed password. Column name matches DB schema exactly (PascalCase preserved).
    /// </summary>
    [Column("Password")]
    public string Password { get; set; }

    /// <summary>
    /// Gets or sets the foreign key reference to the user's role.
    /// </summary>
    [Column("user_role_id")]
    public int RoleId { get; set; }

    /// <summary>
    /// Gets or sets the navigation property to the user's role.
    /// </summary>
    public UserRole Role { get; set; }

    /// <summary>
    /// Gets or sets the collection of orders placed by this user.
    /// </summary>
    public virtual IList<CustomerOrder> Order { get; set; }
}