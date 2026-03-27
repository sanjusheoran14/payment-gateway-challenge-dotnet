using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PaymentGateway.Contracts.Request;

namespace PaymentGateway.Application.Interfaces
{
    public interface IBankClient
    {
        Task<bool?> ProcessPayment(PaymentRequest request);
    }
}
