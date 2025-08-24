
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
public class DiscountCreditController : BaseController
{
    public DiscountCreditController(IDiscountCreditService discountCreditService)
    {
        this.discountCreditService = discountCreditService;
    }

    private IDiscountCreditService discountCreditService { get; set; }

    [HttpGet]
    [Route("DiscountCredit/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.discountCreditService.RetrieveById(id, DiscountCredit.Informer, this.UserCredit);

        return result.ToActionResult<DiscountCredit>();
    }

    [HttpGet]
    [Route("DiscountCredit/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.discountCreditService.RetrieveAll(DiscountCredit.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<DiscountCredit>();
    }
            

    
    [HttpPost]
    [Route("DiscountCredit/Save")]
    public async Task<IActionResult> Save([FromBody] DiscountCredit discountCredit)
    {
        var result = await this.discountCreditService.Save(discountCredit, this.UserCredit);

        return result.ToActionResult<DiscountCredit>();
    }

    
    [HttpPost]
    [Route("DiscountCredit/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] DiscountCredit discountCredit)
    {
        var result = await this.discountCreditService.SaveAttached(discountCredit, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("DiscountCredit/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<DiscountCredit> discountCreditList)
    {
        var result = await this.discountCreditService.SaveBulk(discountCreditList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("DiscountCredit/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] DiscountCredit discountCredit, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.discountCreditService.Seek(discountCredit, this.UserCredit, pageNumber);

        return result.ToActionResult<DiscountCredit>();
    }

    [HttpGet]
    [Route("DiscountCredit/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.discountCreditService.SeekByValue(seekValue, DiscountCredit.Informer);

        return result.ToActionResult<DiscountCredit>();
    }

    [HttpDelete]
    [Route("DiscountCredit/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] DiscountCredit discountCredit)
    {
        var result = await this.discountCreditService.Delete(discountCredit, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// DiscountCredit.CollectionOfApplyDiscountCredit
    [HttpPost]
    [Route("DiscountCredit/{discountCredit_id:int}/ApplyDiscountCredit")]
    public IActionResult CollectionOfApplyDiscountCredit([FromRoute(Name = "discountCredit_id")] int id, [FromBody] ApplyDiscountCredit applyDiscountCredit)
    {
        return this.discountCreditService.CollectionOfApplyDiscountCredit(id, applyDiscountCredit, this.UserCredit).ToActionResult();
    }
}
