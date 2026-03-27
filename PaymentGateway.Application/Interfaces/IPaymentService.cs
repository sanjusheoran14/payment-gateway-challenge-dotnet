using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PaymentGateway.Contracts.Request;
using PaymentGateway.Contracts.Response;

namespace PaymentGateway.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponse> ProcessAsync(PaymentRequest request);
        PaymentResponse Get(Guid id);
    }
}
