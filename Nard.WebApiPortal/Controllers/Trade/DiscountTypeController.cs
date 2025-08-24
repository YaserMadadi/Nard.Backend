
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
public class DiscountTypeController : BaseController
{
    public DiscountTypeController(IDiscountTypeService discountTypeService)
    {
        this.discountTypeService = discountTypeService;
    }

    private IDiscountTypeService discountTypeService { get; set; }

    [HttpGet]
    [Route("DiscountType/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.discountTypeService.RetrieveById(id, DiscountType.Informer, this.UserCredit);

        return result.ToActionResult<DiscountType>();
    }

    [HttpGet]
    [Route("DiscountType/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.discountTypeService.RetrieveAll(DiscountType.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<DiscountType>();
    }
            

    
    [HttpPost]
    [Route("DiscountType/Save")]
    public async Task<IActionResult> Save([FromBody] DiscountType discountType)
    {
        var result = await this.discountTypeService.Save(discountType, this.UserCredit);

        return result.ToActionResult<DiscountType>();
    }

    
    [HttpPost]
    [Route("DiscountType/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] DiscountType discountType)
    {
        var result = await this.discountTypeService.SaveAttached(discountType, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("DiscountType/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<DiscountType> discountTypeList)
    {
        var result = await this.discountTypeService.SaveBulk(discountTypeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("DiscountType/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] DiscountType discountType, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.discountTypeService.Seek(discountType, this.UserCredit, pageNumber);

        return result.ToActionResult<DiscountType>();
    }

    [HttpGet]
    [Route("DiscountType/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.discountTypeService.SeekByValue(seekValue, DiscountType.Informer);

        return result.ToActionResult<DiscountType>();
    }

    [HttpDelete]
    [Route("DiscountType/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] DiscountType discountType)
    {
        var result = await this.discountTypeService.Delete(discountType, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// DiscountType.CollectionOfDiscount
    [HttpPost]
    [Route("DiscountType/{discountType_id:int}/Discount")]
    public IActionResult CollectionOfDiscount([FromRoute(Name = "discountType_id")] int id, [FromBody] Discount discount)
    {
        return this.discountTypeService.CollectionOfDiscount(id, discount, this.UserCredit).ToActionResult();
    }
}
