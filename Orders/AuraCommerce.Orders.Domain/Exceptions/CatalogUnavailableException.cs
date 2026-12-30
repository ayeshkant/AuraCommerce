using System;
using System.Collections.Generic;
using System.Text;

namespace AuraCommerce.Orders.Domain.Exceptions
{
    public class CatalogUnavailableException : Exception
    {
        public CatalogUnavailableException(string message, Exception? innerException = null)
            : base(message, innerException) { }
    }
}
