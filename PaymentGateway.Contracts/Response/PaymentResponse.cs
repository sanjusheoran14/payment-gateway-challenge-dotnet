using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PaymentGateway.Domain.Entities;

namespace PaymentGateway.Contracts.Response
{
    public class PaymentResponse
    {
        public Guid Id { get; set; }
        public string Status { get; set; }
        public string LastFour { get; set; }
        public int ExpiryMonth { get; set; }
        public int ExpiryYear { get; set; }
        public string Currency { get; set; }
        public int Amount { get; set; }
    }
}
