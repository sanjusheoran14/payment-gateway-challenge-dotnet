using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;

using PaymentGateway.Application.Interfaces;
using PaymentGateway.Application.Validator;
using PaymentGateway.Contracts.Request;
using PaymentGateway.Contracts.Response;
using PaymentGateway.Domain.Entities;

namespace PaymentGateway.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IBankClient _bankClient;
        private readonly IPaymentRepository _repository;
        private readonly IValidator<PaymentRequest> _validator;

        public PaymentService(IBankClient bankClient, IPaymentRepository repository, IValidator<PaymentRequest> validator)
        {
            _bankClient = bankClient;
            _repository = repository;
            _validator = validator;
        }

        public async Task<PaymentResponse> ProcessAsync(PaymentRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return new PaymentResponse
                {
                    Id = Guid.NewGuid(),
                    Status = PaymentStatus.Rejected.ToString(),
                    LastFour = request?.CardNumber?.Length >= 4
                        ? request.CardNumber[^4..]
                        : "0000",
                    ExpiryMonth = request?.ExpiryMonth ?? 0,
                    ExpiryYear = request?.ExpiryYear ?? 0,
                    Currency = request?.Currency,
                    Amount = request?.Amount ?? 0
                };
            }

            var bankResult = await _bankClient.ProcessPayment(request);
            var status = bankResult switch
            {
                true => PaymentStatus.Authorized,
                false => PaymentStatus.Declined,
                null => PaymentStatus.Declined
            };

            var payment = new Payment
            {
                Id = Guid.NewGuid(),
                Status = status,
                LastFour = request.CardNumber[^4..],
                ExpiryMonth = request.ExpiryMonth,
                ExpiryYear = request.ExpiryYear,
                Currency = request.Currency,
                Amount = request.Amount
            };

            _repository.Add(payment);

            return Map(payment);
        }

        public PaymentResponse Get(Guid id)
        {
            var payment = _repository.Get(id);
            return payment == null ? null : Map(payment);
        }

        private static PaymentResponse Map(Payment p) => new()
        {
            Id = p.Id,
            Status = p.Status.ToString(),
            LastFour = p.LastFour,
            Currency = p.Currency,
            Amount = p.Amount
        };
    }
}
