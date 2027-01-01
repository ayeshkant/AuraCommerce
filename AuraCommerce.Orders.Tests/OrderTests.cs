using AuraCommerce.Orders.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuraCommerce.Orders.Tests
{
    public class OrderTests
    {
        [Fact]
        public void Create_CalculatesTotal()
        {
            decimal unitPriceTwo = 20;
            int quantityTwo = 3;
            string productTwoSku = "Mouse101";
            string productTwoName = "Mouse 101";
            string idempotencyKey = "check-4";
            string customerId = "cust-test-1";
            // Arrange: make a list of two OrderItem objects
            var dummyFirstOrderItem = CreateValidOrderItem();
            var dummySecondOrderItem = CreateValidOrderItem(productTwoSku, productTwoName, unitPriceTwo, quantityTwo);
            List<OrderItem> items = new List<OrderItem> { dummyFirstOrderItem, dummySecondOrderItem };
            // Act: create the order
            var dummyOrder = Order.Create(customerId, items, idempotencyKey);
            // Assert: check the total
            var expectedAmount = 110m;
            Assert.Equal(expectedAmount, dummyOrder.TotalAmount);
        }
        [Fact]
        public void Create_Order_WithNoItems()
        {
            string idempotencyKey = "check-test-2";
            string customerId = "cust-test-2";
            // Arrange: make a list of empty OrderItem
            List<OrderItem> dummyOrderitem = new List<OrderItem> ();
            // Act: create the order
            Assert.Throws<ArgumentException>(() => Order.Create(customerId, dummyOrderitem, idempotencyKey));
        }
        [Fact]
        public void Create_CancelledOrder()
        {
            string idempotencyKey = "check-4";
            string customerId = "cust-test-1";
            var dummyFirstOrderItem = CreateValidOrderItem();
            List<OrderItem> items = new List<OrderItem> { dummyFirstOrderItem};
            // Act: create the order
            var dummyOrder = Order.Create(customerId, items, idempotencyKey);
            var dummyOrderResult=dummyOrder.Cancel();
            
            Assert.Equal(OrderStatus.Cancelled, dummyOrder.Status);
            Assert.True(dummyOrderResult.IsSuccess);
        }
        [Fact]
        public void Cancel_AlreadyCancelledOrder_ReturnsConflict()
        {
            string idempotencyKey = "check-4";
            string customerId = "cust-test-1";
            var dummyFirstOrderItem = CreateValidOrderItem();
            List<OrderItem> items = new List<OrderItem> { dummyFirstOrderItem };
            // Act: create the order
            var dummyOrder = Order.Create(customerId, items, idempotencyKey);
            var dummyOrderResult = dummyOrder.Cancel();
            dummyOrderResult = dummyOrder.Cancel();
            Assert.Equal(OrderStatus.Cancelled, dummyOrder.Status);
            Assert.False(dummyOrderResult.IsSuccess);
            Assert.Equal($"Cannot mark as cancelled from status {OrderStatus.Cancelled}.", dummyOrderResult.Error);
        }
        private OrderItem CreateValidOrderItem(string productOneSku = "Lap101", string productOneName = "Laptop 101", decimal unitPriceOne = 25,int quantityOne = 2)
        {
            return new OrderItem(productOneSku, productOneName, unitPriceOne, quantityOne);
        }
    }
}
