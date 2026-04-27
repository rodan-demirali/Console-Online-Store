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
    /// <summary>
    /// Contains tests for the CustomerOrderService.
    /// </summary>
    [TestFixture]
    public class CustomerOrderServiceTests
    {
        /// <summary>
        /// Helper to generate a unique DB name for each test.
        /// </summary>
        /// <returns>The configured database context options.</returns>
        private static DbContextOptions<StoreDbContext> GetOptions()
        {
            return new DbContextOptionsBuilder<StoreDbContext>()
                .UseInMemoryDatabase(databaseName: System.Guid.NewGuid().ToString())
                .Options;
        }

        /// <summary>
        /// Tests that adding an order forces the state to New Order.
        /// </summary>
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

        /// <summary>
        /// Tests that a valid transition successfully changes the state.
        /// </summary>
        [Test]
        public void UpdateOrder_ValidTransition_ShouldChangeState()
        {
            var options = GetOptions();

            // Arrange
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                context.Database.EnsureCreated();
                context.CustomerOrders.Add(new CustomerOrder(1, "2026-05-01", 1, 1));
                context.SaveChanges();
            }

            // Act
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                var service = new CustomerOrderService(context);
                var modelToUpdate = new CustomerOrderModel(1, "2026-05-01", 1, 4);
                service.Update(modelToUpdate);
            }

            // Assert
            using (var context = new StoreDbContext(options, new ReleaseDataFactory()))
            {
                var updatedOrder = context.CustomerOrders.FirstOrDefault(o => o.Id == 1);
                Assert.That(updatedOrder, Is.Not.Null);
                Assert.That(updatedOrder.OrderStateId, Is.EqualTo(4), "Valid transition from 1 to 4 should be saved successfully.");
            }
        }

        /// <summary>
        /// Tests that an invalid transition is blocked and keeps the previous state.
        /// </summary>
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