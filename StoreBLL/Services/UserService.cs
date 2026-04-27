namespace StoreBLL.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using StoreBLL.Interfaces;
using StoreBLL.Models;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Repository;

/// <summary>
/// Provides services for managing users.
/// </summary>
public class UserService : ICrud
{
    private readonly UserRepository repository;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserService"/> class.
    /// </summary>
    /// <param name="context">Database context.</param>
    public UserService(StoreDbContext context)
    {
        this.repository = new UserRepository(context);
    }

    /// <inheritdoc/>
    public void Add(AbstractModel model)
    {
        var u = (UserModel)model;

        this.repository.Add(new User(
            u.Id,
            u.Name,
            u.LastName,
            u.Login,
            this.HashPassword(u.Password),
            u.RoleId));
    }

    /// <inheritdoc/>
    public void Delete(int modelId)
    {
        this.repository.DeleteById(modelId);
    }

    /// <inheritdoc/>
    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository.GetAll()
            .Select(u => new UserModel(
                u.Id,
                u.Name,
                u.LastName,
                u.Login,
                u.Password,
                u.RoleId)
            {
                RoleName = u.Role?.RoleName ?? string.Empty,
            });
    }

    /// <inheritdoc/>
    public AbstractModel GetById(int id)
    {
        var u = this.repository.GetById(id);

        if (u == null)
        {
            throw new InvalidOperationException($"User with ID {id} not found.");
        }

        return new UserModel(
            u.Id,
            u.Name,
            u.LastName,
            u.Login,
            u.Password,
            u.RoleId)
        {
            RoleName = u.Role?.RoleName ?? string.Empty,
        };
    }

    /// <inheritdoc/>
    public void Update(AbstractModel model)
    {
        var u = (UserModel)model;
        var existing = this.repository.GetById(u.Id);

        if (existing == null)
        {
            return;
        }

        existing.Name = u.Name;
        existing.LastName = u.LastName;
        existing.Login = u.Login;
        existing.RoleId = u.RoleId;

        if (!string.IsNullOrEmpty(u.Password) && u.Password != existing.Password)
        {
            existing.Password = this.HashPassword(u.Password);
        }

        this.repository.Update(existing);
    }

    /// <summary>
    /// Hashes a password using SHA256.
    /// </summary>
    /// <param name="password">The plain text password to hash.</param>
    /// <returns>The hashed password string.</returns>
    private string HashPassword(string password)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

            StringBuilder builder = new StringBuilder();

            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2", System.Globalization.CultureInfo.InvariantCulture));
            }

            return builder.ToString();
        }
    }
}