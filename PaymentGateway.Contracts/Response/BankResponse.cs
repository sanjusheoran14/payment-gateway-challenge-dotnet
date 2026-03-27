using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentGateway.Contracts.Response
{
    public class BankResponse
    {
        public bool Authorized { get; set; }
        public string Authorization_Code { get; set; }
    }
}
