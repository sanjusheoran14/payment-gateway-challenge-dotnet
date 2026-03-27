using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using PaymentGateway.Application.Interfaces;
using PaymentGateway.Contracts.Request;
using PaymentGateway.Contracts.Response;

namespace PaymentGateway.Infrastructure.Bank
{
    public class BankClient : IBankClient
    {
        private readonly HttpClient _httpClient;

        public BankClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("http://localhost:8080");
        }

        public async Task<bool?> ProcessPayment(PaymentRequest request)
        {
            var bankRequest = new BankRequest
            {
                card_number = request.CardNumber,
                expiry_date = $"{request.ExpiryMonth:D2}/{request.ExpiryYear}",
                currency = request.Currency,
                amount = request.Amount,
                cvv = request.CVV
            };

            var response = await _httpClient.PostAsJsonAsync("/payments", bankRequest);

            if (response.StatusCode == HttpStatusCode.ServiceUnavailable)
            {
                return null; 
            }

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                throw new Exception("Invalid request sent to bank");
            }

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<BankResponse>();

            return result.Authorized;
        }
    }
}
