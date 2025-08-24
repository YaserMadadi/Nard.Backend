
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
public class DiscountController : BaseController
{
    public DiscountController(IDiscountService discountService)
    {
        this.discountService = discountService;
    }

    private IDiscountService discountService { get; set; }

    [HttpGet]
    [Route("Discount/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.discountService.RetrieveById(id, Discount.Informer, this.UserCredit);

        return result.ToActionResult<Discount>();
    }

    [HttpGet]
    [Route("Discount/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.discountService.RetrieveAll(Discount.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Discount>();
    }
            

    
    [HttpPost]
    [Route("Discount/Save")]
    public async Task<IActionResult> Save([FromBody] Discount discount)
    {
        var result = await this.discountService.Save(discount, this.UserCredit);

        return result.ToActionResult<Discount>();
    }

    
    [HttpPost]
    [Route("Discount/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Discount discount)
    {
        var result = await this.discountService.SaveAttached(discount, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Discount/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Discount> discountList)
    {
        var result = await this.discountService.SaveBulk(discountList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Discount/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Discount discount, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.discountService.Seek(discount, this.UserCredit, pageNumber);

        return result.ToActionResult<Discount>();
    }

    [HttpGet]
    [Route("Discount/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.discountService.SeekByValue(seekValue, Discount.Informer);

        return result.ToActionResult<Discount>();
    }

    [HttpDelete]
    [Route("Discount/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Discount discount)
    {
        var result = await this.discountService.Delete(discount, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Discount.CollectionOfDiscountCredit
    [HttpPost]
    [Route("Discount/{discount_id:int}/DiscountCredit")]
    public IActionResult CollectionOfDiscountCredit([FromRoute(Name = "discount_id")] int id, [FromBody] DiscountCredit discountCredit)
    {
        return this.discountService.CollectionOfDiscountCredit(id, discountCredit, this.UserCredit).ToActionResult();
    }
}
