using AuraCommerce.Orders.Application.Interfaces;
using AuraCommerce.Orders.Domain.Exceptions;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace AuraCommerce.Orders.Infrastructure.Client
{
    public class CatalogHttpClient : ICatalogServiceClient
    {
        private readonly HttpClient _httpClient;

        public CatalogHttpClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<ProductInfo?> GetProductAsync(string productSku)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/products/by-sku/{Uri.EscapeDataString(productSku)}");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<ProductInfo>();
            }
            catch (Exception ex) when (ex is HttpRequestException
                              or TimeoutRejectedException
                              or BrokenCircuitException)
            {
                throw new CatalogUnavailableException("Catalog service is unavailable.", ex);
            }

        }
    }
}
