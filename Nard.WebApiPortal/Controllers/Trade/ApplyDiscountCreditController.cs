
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
public class ApplyDiscountCreditController : BaseController
{
    public ApplyDiscountCreditController(IApplyDiscountCreditService applyDiscountCreditService)
    {
        this.applyDiscountCreditService = applyDiscountCreditService;
    }

    private IApplyDiscountCreditService applyDiscountCreditService { get; set; }

    [HttpGet]
    [Route("ApplyDiscountCredit/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.applyDiscountCreditService.RetrieveById(id, ApplyDiscountCredit.Informer, this.UserCredit);

        return result.ToActionResult<ApplyDiscountCredit>();
    }

    [HttpGet]
    [Route("ApplyDiscountCredit/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.applyDiscountCreditService.RetrieveAll(ApplyDiscountCredit.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<ApplyDiscountCredit>();
    }
            

    
    [HttpPost]
    [Route("ApplyDiscountCredit/Save")]
    public async Task<IActionResult> Save([FromBody] ApplyDiscountCredit applyDiscountCredit)
    {
        var result = await this.applyDiscountCreditService.Save(applyDiscountCredit, this.UserCredit);

        return result.ToActionResult<ApplyDiscountCredit>();
    }

    
    [HttpPost]
    [Route("ApplyDiscountCredit/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] ApplyDiscountCredit applyDiscountCredit)
    {
        var result = await this.applyDiscountCreditService.SaveAttached(applyDiscountCredit, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("ApplyDiscountCredit/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<ApplyDiscountCredit> applyDiscountCreditList)
    {
        var result = await this.applyDiscountCreditService.SaveBulk(applyDiscountCreditList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("ApplyDiscountCredit/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] ApplyDiscountCredit applyDiscountCredit, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.applyDiscountCreditService.Seek(applyDiscountCredit, this.UserCredit, pageNumber);

        return result.ToActionResult<ApplyDiscountCredit>();
    }

    [HttpGet]
    [Route("ApplyDiscountCredit/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.applyDiscountCreditService.SeekByValue(seekValue, ApplyDiscountCredit.Informer);

        return result.ToActionResult<ApplyDiscountCredit>();
    }

    [HttpDelete]
    [Route("ApplyDiscountCredit/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] ApplyDiscountCredit applyDiscountCredit)
    {
        var result = await this.applyDiscountCreditService.Delete(applyDiscountCredit, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
