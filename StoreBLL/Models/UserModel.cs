namespace StoreBLL.Models;
using System;

/// <summary>
/// Represents a user model with properties for user details.
/// </summary>
public class UserModel : AbstractModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UserModel"/> class.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <param name="name">The first name of the user.</param>
    /// <param name="lastName">The last name of the user.</param>
    /// <param name="login">The login name of the user.</param>
    /// <param name="password">The password of the user.</param>
    /// <param name="roleId">The role ID of the user.</param>
    public UserModel(int id, string name, string lastName, string login, string password, int roleId)
        : base(id)
    {
        this.Name = name;
        this.LastName = lastName;
        this.Login = login;
        this.Password = password;
        this.RoleId = roleId;
        this.RoleName = string.Empty;
    }

    /// <summary>Gets or sets the first name of the user.</summary>
    public string Name { get; set; }

    /// <summary>Gets or sets the last name of the user.</summary>
    public string LastName { get; set; }

    /// <summary>Gets or sets the login name of the user.</summary>
    public string Login { get; set; }

    /// <summary>Gets or sets the password of the user.</summary>
    public string Password { get; set; }

    /// <summary>Gets or sets the role ID of the user.</summary>
    public int RoleId { get; set; }

    /// <summary>Gets or sets the role name of the user.</summary>
    public string RoleName { get; set; }

    /// <summary>
    /// Returns a string representation of the user model.
    /// </summary>
    /// <returns>A string containing user details.</returns>
    public override string ToString()
    {
        return $"User ID: {this.Id} | {this.Name} {this.LastName} | Login: {this.Login} | Role: {this.RoleName ?? this.RoleId.ToString()}";
    }
}