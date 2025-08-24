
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
public class RefundController : BaseController
{
    public RefundController(IRefundService refundService)
    {
        this.refundService = refundService;
    }

    private IRefundService refundService { get; set; }

    [HttpGet]
    [Route("Refund/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.refundService.RetrieveById(id, Refund.Informer, this.UserCredit);

        return result.ToActionResult<Refund>();
    }

    [HttpGet]
    [Route("Refund/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.refundService.RetrieveAll(Refund.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Refund>();
    }
            

    
    [HttpPost]
    [Route("Refund/Save")]
    public async Task<IActionResult> Save([FromBody] Refund refund)
    {
        var result = await this.refundService.Save(refund, this.UserCredit);

        return result.ToActionResult<Refund>();
    }

    
    [HttpPost]
    [Route("Refund/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Refund refund)
    {
        var result = await this.refundService.SaveAttached(refund, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Refund/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Refund> refundList)
    {
        var result = await this.refundService.SaveBulk(refundList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Refund/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Refund refund, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.refundService.Seek(refund, this.UserCredit, pageNumber);

        return result.ToActionResult<Refund>();
    }

    [HttpGet]
    [Route("Refund/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.refundService.SeekByValue(seekValue, Refund.Informer);

        return result.ToActionResult<Refund>();
    }

    [HttpDelete]
    [Route("Refund/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Refund refund)
    {
        var result = await this.refundService.Delete(refund, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
