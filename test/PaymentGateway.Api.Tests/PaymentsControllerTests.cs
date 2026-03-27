using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.VisualStudio.TestPlatform.TestHost;

using PaymentGateway.Api.Controllers;
using PaymentGateway.Application.Interfaces;
using PaymentGateway.Contracts.Response;
using PaymentGateway.Domain.Entities;
using PaymentGateway.Infrastructure.Persistence;

namespace PaymentGateway.Api.Tests;

public class PaymentsControllerTests
{
    private readonly Random _random = new();

    [Fact]
    public async Task RetrievesAPaymentSuccessfully()
    {
        // Arrange
        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            ExpiryYear = 2028,
            ExpiryMonth = 5,
            Amount = 500,
            LastFour = "1234",
            Currency = "GBP",
            Status = PaymentStatus.Authorized
        };

        var repository = new PaymentRepository();
        repository.Add(payment);

        var factory = new WebApplicationFactory<PaymentsController>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IPaymentRepository>();
                    services.AddSingleton<IPaymentRepository>(repository);
                });
            });

        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync($"/payments/{payment.Id}");
        var result = await response.Content.ReadFromJsonAsync<PaymentResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(payment.Id, result.Id);
        Assert.Equal("1234", result.LastFour);
        Assert.Equal("Authorized", result.Status.ToString());
    }

    [Fact]
    public async Task Returns404IfPaymentNotFound()
    {
        // Arrange
        var factory = new WebApplicationFactory<PaymentsController>();
        var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync($"/payments/{Guid.NewGuid()}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}