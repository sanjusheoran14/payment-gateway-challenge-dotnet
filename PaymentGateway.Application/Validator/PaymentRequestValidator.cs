using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using FluentValidation.AspNetCore;

using PaymentGateway.Contracts.Request;

namespace PaymentGateway.Application.Validator
{
    public class PaymentRequestValidator : AbstractValidator<PaymentRequest>
    {
        public PaymentRequestValidator()
        {
            RuleFor(x => x.CardNumber)
                .NotEmpty()
                .Length(14, 19)
                .Matches("^[0-9]*$");

            RuleFor(x => x.ExpiryMonth)
                .InclusiveBetween(1, 12);

            RuleFor(x => x)
                .Must(BeFutureDate)
                .WithMessage("Card expiry must be in the future");

            RuleFor(x => x.Currency)
                .Must(c => new[] { "USD", "EUR", "GBP" }.Contains(c))
                .WithMessage("Invalid currency");

            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.CVV)
                .NotEmpty()
                .Length(3, 4)
                .Matches("^[0-9]*$");
        }

        private bool BeFutureDate(PaymentRequest request)
        {
            var expiry = new DateTime(request.ExpiryYear, request.ExpiryMonth, 1);
            return expiry > DateTime.UtcNow;
        }
    }
}
