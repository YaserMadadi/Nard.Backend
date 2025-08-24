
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
public class PaymentTypeController : BaseController
{
    public PaymentTypeController(IPaymentTypeService paymentTypeService)
    {
        this.paymentTypeService = paymentTypeService;
    }

    private IPaymentTypeService paymentTypeService { get; set; }

    [HttpGet]
    [Route("PaymentType/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.paymentTypeService.RetrieveById(id, PaymentType.Informer, this.UserCredit);

        return result.ToActionResult<PaymentType>();
    }

    [HttpGet]
    [Route("PaymentType/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.paymentTypeService.RetrieveAll(PaymentType.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<PaymentType>();
    }
            

    
    [HttpPost]
    [Route("PaymentType/Save")]
    public async Task<IActionResult> Save([FromBody] PaymentType paymentType)
    {
        var result = await this.paymentTypeService.Save(paymentType, this.UserCredit);

        return result.ToActionResult<PaymentType>();
    }

    
    [HttpPost]
    [Route("PaymentType/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] PaymentType paymentType)
    {
        var result = await this.paymentTypeService.SaveAttached(paymentType, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("PaymentType/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<PaymentType> paymentTypeList)
    {
        var result = await this.paymentTypeService.SaveBulk(paymentTypeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("PaymentType/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] PaymentType paymentType, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.paymentTypeService.Seek(paymentType, this.UserCredit, pageNumber);

        return result.ToActionResult<PaymentType>();
    }

    [HttpGet]
    [Route("PaymentType/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.paymentTypeService.SeekByValue(seekValue, PaymentType.Informer);

        return result.ToActionResult<PaymentType>();
    }

    [HttpDelete]
    [Route("PaymentType/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] PaymentType paymentType)
    {
        var result = await this.paymentTypeService.Delete(paymentType, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// PaymentType.CollectionOfPayment
    [HttpPost]
    [Route("PaymentType/{paymentType_id:int}/Payment")]
    public IActionResult CollectionOfPayment([FromRoute(Name = "paymentType_id")] int id, [FromBody] Payment payment)
    {
        return this.paymentTypeService.CollectionOfPayment(id, payment, this.UserCredit).ToActionResult();
    }
}
