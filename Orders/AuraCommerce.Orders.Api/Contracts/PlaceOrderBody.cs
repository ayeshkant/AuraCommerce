using System.ComponentModel.DataAnnotations;

namespace AuraCommerce.Orders.Api.Contracts
{
    public class PlaceOrderBody
    {
        [Required]
        [Range(1,1000)]
        public int Quantity { get; set; }
        [Required]
        public string ProductSku { get; set; }
    }
}
