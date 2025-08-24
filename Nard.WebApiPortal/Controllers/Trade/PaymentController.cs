
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.Trade.Abstract;
using Nard.Entities.Trade;

namespace Nard.ApiServices.Controllers.Trade;

[Route("api/Trade")]
public class PaymentController : BaseController
{
    public PaymentController(IPaymentService paymentService)
    {
        this.paymentService = paymentService;
    }

    private IPaymentService paymentService { get; set; }

    [HttpGet]
    [Route("Payment/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.paymentService.RetrieveById(id, Payment.Informer, this.UserCredit);

        return result.ToActionResult<Payment>();
    }

    [HttpGet]
    [Route("Payment/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.paymentService.RetrieveAll(Payment.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Payment>();
    }
            

    
    [HttpPost]
    [Route("Payment/Save")]
    public async Task<IActionResult> Save([FromBody] Payment payment)
    {
        var result = await this.paymentService.Save(payment, this.UserCredit);

        return result.ToActionResult<Payment>();
    }

    
    [HttpPost]
    [Route("Payment/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Payment payment)
    {
        var result = await this.paymentService.SaveAttached(payment, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Payment/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Payment> paymentList)
    {
        var result = await this.paymentService.SaveBulk(paymentList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Payment/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Payment payment, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.paymentService.Seek(payment, this.UserCredit, pageNumber);

        return result.ToActionResult<Payment>();
    }

    [HttpGet]
    [Route("Payment/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.paymentService.SeekByValue(seekValue, Payment.Informer);

        return result.ToActionResult<Payment>();
    }

    [HttpDelete]
    [Route("Payment/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Payment payment)
    {
        var result = await this.paymentService.Delete(payment, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Payment.CollectionOfRefund
    [HttpPost]
    [Route("Payment/{payment_id:int}/Refund")]
    public IActionResult CollectionOfRefund([FromRoute(Name = "payment_id")] int id, [FromBody] Refund refund)
    {
        return this.paymentService.CollectionOfRefund(id, refund, this.UserCredit).ToActionResult();
    }
}
