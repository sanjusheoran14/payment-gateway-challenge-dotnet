using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentGateway.Contracts.Request
{
    public class BankRequest
    {
        public string card_number { get; set; }
        public string expiry_date { get; set; }
        public string currency { get; set; }
        public int amount { get; set; }
        public string cvv { get; set; }
    }
}
