using Microsoft.EntityFrameworkCore;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Interfaces;

namespace StoreDAL.Repository
{
    public class UserRepository : AbstractRepository, IUserRepository
    {
        private readonly DbSet<User> dbSet;

        public UserRepository(StoreDbContext context)
            : base(context)
        {
            ArgumentNullException.ThrowIfNull(context);
            this.dbSet = context.Set<User>();
        }

        public void Add(User entity)
        {
            this.dbSet.Add(entity);
            this.context.SaveChanges();
        }

        public void Delete(User entity)
        {
            this.dbSet.Remove(entity);
            this.context.SaveChanges();
        }

        public void DeleteById(int id)
        {
            var entity = this.dbSet.Find(id);
            if (entity != null)
            {
                this.dbSet.Remove(entity);
                this.context.SaveChanges();
            }
        }

        public IEnumerable<User> GetAll()
        {
            return this.dbSet.Include(u => u.Role).ToList();
        }

        public IEnumerable<User> GetAll(int pageNumber, int rowCount)
        {
            return this.dbSet.Include(u => u.Role)
                             .Skip((pageNumber - 1) * rowCount)
                             .Take(rowCount)
                             .ToList();
        }

        public User GetById(int id)
        {
            return this.dbSet.Include(u => u.Role).FirstOrDefault(u => u.Id == id);
        }

        public void Update(User entity)
        {
            this.dbSet.Update(entity);
            this.context.SaveChanges();
        }
    }
}
