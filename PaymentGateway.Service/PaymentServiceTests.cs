
using System.ComponentModel.DataAnnotations;

using Moq;

using PaymentGateway.Application.Interfaces;
using PaymentGateway.Application.Services;
using PaymentGateway.Application.Validator;
using PaymentGateway.Contracts.Request;
using PaymentGateway.Infrastructure.Persistence;

namespace PaymentGateway.Api.Tests.Services
{
    public class PaymentServiceTests
    {
        private readonly PaymentRequestValidator _validator;

        public PaymentServiceTests()
        {
            _validator = new PaymentRequestValidator();
        }
        [Fact]
        public async Task Should_Return_Authorized_When_Bank_Approves()
        {
            var bankMock = new Mock<IBankClient>();
            bankMock.Setup(x => x.ProcessPayment(It.IsAny<PaymentRequest>()))
                    .ReturnsAsync(true);

            var repo = new PaymentRepository();
            var service = new PaymentService(bankMock.Object, repo, _validator);

            var result = await service.ProcessAsync(new PaymentRequest
            {
                CardNumber = "1234567890123457",
                ExpiryMonth = 12,
                ExpiryYear = 2030,
                Currency = "USD",
                Amount = 100,
                CVV = "123"
            });

            Assert.Equal("Authorized", result.Status.ToString());
        }
       
    }
}
