using AuraCommerce.Orders.Application.DTOs;
using AuraCommerce.Orders.Application.Interfaces;
using AuraCommerce.Orders.Application.Services;
using AuraCommerce.Orders.Domain.Entities;
using AuraCommerce.Orders.Domain.Interfaces;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuraCommerce.Orders.Tests
{
    public class OrderServiceTests
    {
        [Fact]
        public async Task GetOrder()
        {
            string incorrectCustomerId = "cust-incorrect-1";
            var mockOrderRepository = new Mock<IOrderRepository>();
            var mockCatalogServiceClient = new Mock<ICatalogServiceClient>();
            var dummyOrder = OrderSetUp.CreateOrder();
            mockOrderRepository.Setup(o => o.GetByIdAsync(dummyOrder.Id))
                .ReturnsAsync(dummyOrder);
            var mockOrderService = new OrderService(mockOrderRepository.Object, mockCatalogServiceClient.Object);

            var mockOrderResponse = await mockOrderService.GetOrderAsync(dummyOrder.Id, incorrectCustomerId);

            Assert.False(mockOrderResponse.IsSuccess);
            Assert.Equal(ErrorType.NotFound, mockOrderResponse.Type);
        }
        [Fact]
        public async Task Create_ExistingOrder()
        {
            var mockOrderRepository = new Mock<IOrderRepository>();
            var mockCatalogServiceClient = new Mock<ICatalogServiceClient>();
            var dummyOrderRequest = CreateOrderRequest();
            var dummyOrder = OrderSetUp.CreateOrder(dummyOrderRequest.IdempotencyKey,dummyOrderRequest.CustomerId);
            var mockResponse = mockOrderRepository.Setup(o => o.GetByIdempotencyKeyAsync(dummyOrderRequest.CustomerId, dummyOrderRequest.IdempotencyKey))
                .ReturnsAsync(dummyOrder);
            var mockOrderService = new OrderService(mockOrderRepository.Object, mockCatalogServiceClient.Object);

            var mockOrderResult = await mockOrderService.CreateOrderAsync(dummyOrderRequest);

            Assert.Equal(dummyOrder.Id, mockOrderResult.Value);
            mockCatalogServiceClient.Verify(c => c.GetProductAsync(It.IsAny<string>()), Times.Never);
        }
        private CreateOrderRequest CreateOrderRequest()
        {
            string idempotencyKey = "check-4";
            string customerId = "cust-test-1";
            var dummyFirstCreateOrderItemRequest = new CreateOrderItemRequest("Lap101",3);
            var dummySecondCreateOrderItemRequest = new CreateOrderItemRequest("Mouse102", 3);
            List<CreateOrderItemRequest> Items = new List<CreateOrderItemRequest>
            {
                dummyFirstCreateOrderItemRequest,dummySecondCreateOrderItemRequest
            };

            return new CreateOrderRequest(customerId, Items, idempotencyKey);
        }
        
    }
}
