using NUnit.Framework;
using Microsoft.EntityFrameworkCore;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreDAL.Data;
using StoreDAL.Data.InitDataFactory;
using StoreDAL.Entities;
using System.Linq;

namespace StoreTests
{
    [TestFixture]
    public class CustomerOrderServiceTests
    {
        // Helper to generate a unique DB name for each test
        private DbContextOptions<StoreDbContext> GetOptions()
        {
            return new DbContextOptionsBuilder<StoreDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
        }

        [Test]
        public void AddOrder_ShouldAlwaysForceStateToNewOrder()
        {
            var options = GetOptions();

            // Arrange & Act
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                context.Database.EnsureCreated();
                var service = new CustomerOrderService(context);
                var newOrder = new CustomerOrderModel(1, "2026-05-01", 1, 5);
                service.Add(newOrder);
            }

            // Assert
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                var savedOrder = context.CustomerOrders.FirstOrDefault();
                Assert.That(savedOrder, Is.Not.Null, "The order was not saved to the database.");
                Assert.That(savedOrder.OrderStateId, Is.EqualTo(1), "The service must force all new orders to State 1.");
            }
        }

        [Test]
        public void UpdateOrder_ValidTransition_ShouldChangeState()
        {
            var options = GetOptions();

            // Arrange - Seed the database
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                context.Database.EnsureCreated();
                context.CustomerOrders.Add(new CustomerOrder(1, "2026-05-01", 1, 1));
                context.SaveChanges();
            }

            // Act - Process the update in a completely fresh context
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                var service = new CustomerOrderService(context);
                var modelToUpdate = new CustomerOrderModel(1, "2026-05-01", 1, 4);
                service.Update(modelToUpdate);
            }

            // Assert - Read the results in a final, fresh context
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                var updatedOrder = context.CustomerOrders.FirstOrDefault(o => o.Id == 1);
                Assert.That(updatedOrder, Is.Not.Null);
                Assert.That(updatedOrder.OrderStateId, Is.EqualTo(4), "Valid transition from 1 to 4 should be saved successfully.");
            }
        }

        [Test]
        public void UpdateOrder_InvalidTransition_ShouldKeepPreviousState()
        {
            var options = GetOptions();

            // Arrange
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                context.Database.EnsureCreated();
                context.CustomerOrders.Add(new CustomerOrder(1, "2026-05-01", 1, 4));
                context.SaveChanges();
            }

            // Act
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                var service = new CustomerOrderService(context);
                var orderToFail = new CustomerOrderModel(1, "2026-05-01", 1, 2);
                service.Update(orderToFail);
            }

            // Assert
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                var finalOrder = context.CustomerOrders.FirstOrDefault(o => o.Id == 1);
                Assert.That(finalOrder, Is.Not.Null);
                Assert.That(finalOrder.OrderStateId, Is.EqualTo(4), "Invalid transition from 4 to 2 should be blocked.");
            }
        }
    }
}