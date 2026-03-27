using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Application.Interfaces;
using PaymentGateway.Contracts.Request;

namespace PaymentGateway.Api.Controllers;

[ApiController]
[Route("payments")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Process(PaymentRequest request)
    {
        var result = await _service.ProcessAsync(request);

        return result.Status == "Rejected" ? BadRequest(result) : Ok(result);
    }

    [HttpGet("{id}")]
    public IActionResult Get(Guid id)
    {
        var payment = _service.Get(id);
        return payment == null ? NotFound() : Ok(payment);
    }

}