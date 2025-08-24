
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
public class PaymentStatusController : BaseController
{
    public PaymentStatusController(IPaymentStatusService paymentStatusService)
    {
        this.paymentStatusService = paymentStatusService;
    }

    private IPaymentStatusService paymentStatusService { get; set; }

    [HttpGet]
    [Route("PaymentStatus/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.paymentStatusService.RetrieveById(id, PaymentStatus.Informer, this.UserCredit);

        return result.ToActionResult<PaymentStatus>();
    }

    [HttpGet]
    [Route("PaymentStatus/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.paymentStatusService.RetrieveAll(PaymentStatus.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<PaymentStatus>();
    }
            

    
    [HttpPost]
    [Route("PaymentStatus/Save")]
    public async Task<IActionResult> Save([FromBody] PaymentStatus paymentStatus)
    {
        var result = await this.paymentStatusService.Save(paymentStatus, this.UserCredit);

        return result.ToActionResult<PaymentStatus>();
    }

    
    [HttpPost]
    [Route("PaymentStatus/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] PaymentStatus paymentStatus)
    {
        var result = await this.paymentStatusService.SaveAttached(paymentStatus, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("PaymentStatus/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<PaymentStatus> paymentStatusList)
    {
        var result = await this.paymentStatusService.SaveBulk(paymentStatusList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("PaymentStatus/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] PaymentStatus paymentStatus, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.paymentStatusService.Seek(paymentStatus, this.UserCredit, pageNumber);

        return result.ToActionResult<PaymentStatus>();
    }

    [HttpGet]
    [Route("PaymentStatus/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.paymentStatusService.SeekByValue(seekValue, PaymentStatus.Informer);

        return result.ToActionResult<PaymentStatus>();
    }

    [HttpDelete]
    [Route("PaymentStatus/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] PaymentStatus paymentStatus)
    {
        var result = await this.paymentStatusService.Delete(paymentStatus, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// PaymentStatus.CollectionOfPayment
    [HttpPost]
    [Route("PaymentStatus/{paymentStatus_id:int}/Payment")]
    public IActionResult CollectionOfPayment([FromRoute(Name = "paymentStatus_id")] int id, [FromBody] Payment payment)
    {
        return this.paymentStatusService.CollectionOfPayment(id, payment, this.UserCredit).ToActionResult();
    }

		//// PaymentStatus.CollectionOfRefund
    [HttpPost]
    [Route("PaymentStatus/{paymentStatus_id:int}/Refund")]
    public IActionResult CollectionOfRefund([FromRoute(Name = "paymentStatus_id")] int id, [FromBody] Refund refund)
    {
        return this.paymentStatusService.CollectionOfRefund(id, refund, this.UserCredit).ToActionResult();
    }
}
