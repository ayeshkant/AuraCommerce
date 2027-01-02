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
            var dummyFirstOrderItem = OrderSetUp.CreateOrderItem();
            var dummySecondOrderItem = OrderSetUp.CreateOrderItem(productTwoSku, productTwoName, unitPriceTwo, quantityTwo);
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
            // Act: create the order
            var dummyOrder = OrderSetUp.CreateOrder();
            var dummyOrderResult=dummyOrder.Cancel();
            
            Assert.Equal(OrderStatus.Cancelled, dummyOrder.Status);
            Assert.True(dummyOrderResult.IsSuccess);
        }
        [Fact]
        public void Cancel_AlreadyCancelledOrder_ReturnsConflict()
        {
            // Act: create the order
            var dummyOrder = OrderSetUp.CreateOrder();
            var dummyOrderResult = dummyOrder.Cancel();
            dummyOrderResult = dummyOrder.Cancel();
            Assert.Equal(OrderStatus.Cancelled, dummyOrder.Status);
            Assert.False(dummyOrderResult.IsSuccess);
            Assert.Equal(ErrorType.Conflict, dummyOrderResult.Type);
        }
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Create_Order_WithInvalidQuantities(int quantity)
        {
            // one assert that uses quantity
            Assert.Throws<ArgumentException>(() => OrderSetUp.CreateOrderItem(quantityOne: quantity));
        }
    }
}
