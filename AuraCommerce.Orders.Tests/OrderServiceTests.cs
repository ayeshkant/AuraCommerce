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
        Mock<IOrderRepository> mockOrderRepository;
        Mock<ICatalogServiceClient> mockCatalogServiceClient;
        OrderService mockOrderService;
        public OrderServiceTests()
        {
            mockOrderRepository = new Mock<IOrderRepository>();
            mockCatalogServiceClient = new Mock<ICatalogServiceClient>();
            mockOrderService = new OrderService(mockOrderRepository.Object, mockCatalogServiceClient.Object);
        }
        private CreateOrderRequest CreateOrderRequest()
        {
            string idempotencyKey = "check-4";
            string customerId = "cust-test-1";
            var dummyFirstCreateOrderItemRequest = new CreateOrderItemRequest("Lap101", 3);
            var dummySecondCreateOrderItemRequest = new CreateOrderItemRequest("Mouse102", 3);
            List<CreateOrderItemRequest> Items = new List<CreateOrderItemRequest>
            {
                dummyFirstCreateOrderItemRequest,dummySecondCreateOrderItemRequest
            };

            return new CreateOrderRequest(customerId, Items, idempotencyKey);
        }

        [Fact]
        public async Task GetOrder_OfAnotherCustomer_ReturnsNotFound()
        {
            string incorrectCustomerId = "cust-incorrect-1";
            var dummyOrder = OrderSetUp.CreateOrder();
            mockOrderRepository.Setup(o => o.GetByIdAsync(dummyOrder.Id))
                .ReturnsAsync(dummyOrder);
            var mockOrderResponse = await mockOrderService.GetOrderAsync(dummyOrder.Id, incorrectCustomerId);

            Assert.False(mockOrderResponse.IsSuccess);
            Assert.Equal(ErrorType.NotFound, mockOrderResponse.Type);
        }
        [Fact]
        public async Task Create_ExistingOrder_ReturnsExistingOrderId()
        {
            var dummyOrderRequest = CreateOrderRequest();
            var dummyOrder = OrderSetUp.CreateOrder(dummyOrderRequest.IdempotencyKey,dummyOrderRequest.CustomerId);
            mockOrderRepository.Setup(o => o.GetByIdempotencyKeyAsync(dummyOrderRequest.CustomerId, dummyOrderRequest.IdempotencyKey))
                .ReturnsAsync(dummyOrder);
            var mockOrderResult = await mockOrderService.CreateOrderAsync(dummyOrderRequest);

            Assert.Equal(dummyOrder.Id, mockOrderResult.Value);
            mockCatalogServiceClient.Verify(c => c.GetProductAsync(It.IsAny<string>()), Times.Never);
            mockOrderRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
        [Fact]
        public async Task Create_IncorrectOrder_ReturnsValidationError()
        {
            var dummyOrderRequest = CreateOrderRequest();
            foreach (var item in dummyOrderRequest.Items)
            {
                mockCatalogServiceClient.Setup(c => c.GetProductAsync(item.ProductSku)).ReturnsAsync((ProductInfo?)null);
            }
            var mockOrderResult = await mockOrderService.CreateOrderAsync(dummyOrderRequest);

            Assert.Equal(ErrorType.Validation, mockOrderResult.Type);
            mockOrderRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
        }
        [Fact]
        public async Task Create_NewOrder_ReturnsSuccess()
        {
            var dummyOrderRequest = CreateOrderRequest();
            foreach (var item in dummyOrderRequest.Items)
            {
                ProductInfo product = new ProductInfo(item.ProductSku, "Dummy Product", 20);
                mockCatalogServiceClient.Setup(c => c.GetProductAsync(item.ProductSku)).ReturnsAsync(product);
            }
            mockOrderRepository.Setup(r => r.GetByIdempotencyKeyAsync(dummyOrderRequest.CustomerId, dummyOrderRequest.IdempotencyKey))
                .ReturnsAsync((Order?)null);
            var mockOrderResult = await mockOrderService.CreateOrderAsync(dummyOrderRequest);

            Assert.True(mockOrderResult.IsSuccess);
            mockOrderRepository.Verify(r => r.AddAsync(It.Is<Order>(o => o.TotalAmount == 120m)), Times.Once);
            mockOrderRepository.Verify(r => r.SaveChangesAsync(), Times.Once);
        }
        [Fact]
        public async Task CancelOrder_OfAnotherCustomer_ReturnsNotFound()
        {
            string incorrectCustomerId = "cust-incorrect-1";
            var dummyOrder = OrderSetUp.CreateOrder();
            mockOrderRepository.Setup(o => o.GetByIdAsync(dummyOrder.Id))
                .ReturnsAsync(dummyOrder);
            var mockOrderResponse = await mockOrderService.CancelOrderAsync(dummyOrder.Id, incorrectCustomerId);

            Assert.Equal(OrderStatus.Created,dummyOrder.Status);
            Assert.Equal(ErrorType.NotFound, mockOrderResponse.Type);
            mockOrderRepository.Verify(r => r.SaveChangesAsync(), Times.Never);
            Assert.False(mockOrderResponse.IsSuccess);
        }
    }
}
