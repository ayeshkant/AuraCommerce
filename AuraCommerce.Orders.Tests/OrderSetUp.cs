using AuraCommerce.Orders.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuraCommerce.Orders.Tests
{
    public static class OrderSetUp
    {
        public static Order CreateOrder(string idempotencyKey = "check-4", string customerId = "cust-test-1")
        {
            var dummyFirstOrderItem = CreateOrderItem();
            List<OrderItem> items = new List<OrderItem> { dummyFirstOrderItem };
            // Act: create the order
            var dummyOrder = Order.Create(customerId, items, idempotencyKey);
            return dummyOrder;
        }
        public static OrderItem CreateOrderItem(string productOneSku = "Lap101", string productOneName = "Laptop 101", decimal unitPriceOne = 25, int quantityOne = 2)
        {
            return new OrderItem(productOneSku, productOneName, unitPriceOne, quantityOne);
        }
    }
}
