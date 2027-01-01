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
            string productOneSku = "Lap101";
            string productOneName = "Laptop 101";
            decimal unitPriceOne = 25;
            decimal unitPriceTwo = 25;
            int quantityOne = 2;
            int quantityTwo = 3;
            string productTwoSku = "Mouse101";
            string productTwoName = "Mouse 101";
            string idempotencyKey = "check-4";
            string customerId = "cust-test-1";
            // Arrange: make a list of two OrderItem objects
            var dummyFirstOrderItem = new OrderItem(productOneSku, productOneName, unitPriceOne, quantityOne);
            var dummySecondOrderItem = new OrderItem(productTwoSku, productTwoName, unitPriceTwo, quantityTwo);
            List<OrderItem> items = new List<OrderItem> { dummyFirstOrderItem, dummySecondOrderItem };
            // Act: create the order
            var dummyOrder = Order.Create(customerId, items, idempotencyKey);
            // Assert: check the total
            var expectedAmount = 125;
            Assert.Equal(expectedAmount, dummyOrder.TotalAmount);
        }
        [Fact]
        public void Create_EmptyOrder()
        {
            string idempotencyKey = "check-test-2";
            string customerId = "cust-test-2";
            // Arrange: make a list of two OrderItem objects
            List<OrderItem> dummyOrderitem = new List<OrderItem> ();
            // Act: create the order
            Assert.Throws<ArgumentException>(() => Order.Create(customerId, dummyOrderitem, idempotencyKey));
        }
    }
}
