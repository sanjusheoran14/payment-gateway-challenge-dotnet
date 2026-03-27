using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using PaymentGateway.Application.Interfaces;
using PaymentGateway.Domain.Entities;

namespace PaymentGateway.Infrastructure.Persistence
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly Dictionary<Guid, Payment> _store = new();

        public void Add(Payment payment)
        {
            _store[payment.Id] = payment;
        }

        public Payment Get(Guid id)
        {
            return _store.TryGetValue(id, out var payment) ? payment : null;
        }
    }
}
