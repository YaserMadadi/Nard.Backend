
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.Core.Abstract;
using Nard.Entities.Core;

namespace Nard.ApiServices.Controllers.Core;

[Route("api/Core")]
public class PromotionController : BaseController
{
    public PromotionController(IPromotionService promotionService)
    {
        this.promotionService = promotionService;
    }

    private IPromotionService promotionService { get; set; }

    [HttpGet]
    [Route("Promotion/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.promotionService.RetrieveById(id, Promotion.Informer, this.UserCredit);

        return result.ToActionResult<Promotion>();
    }

    [HttpGet]
    [Route("Promotion/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.promotionService.RetrieveAll(Promotion.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Promotion>();
    }
            

    
    [HttpPost]
    [Route("Promotion/Save")]
    public async Task<IActionResult> Save([FromBody] Promotion promotion)
    {
        var result = await this.promotionService.Save(promotion, this.UserCredit);

        return result.ToActionResult<Promotion>();
    }

    
    [HttpPost]
    [Route("Promotion/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Promotion promotion)
    {
        var result = await this.promotionService.SaveAttached(promotion, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Promotion/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Promotion> promotionList)
    {
        var result = await this.promotionService.SaveBulk(promotionList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Promotion/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Promotion promotion, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.promotionService.Seek(promotion, this.UserCredit, pageNumber);

        return result.ToActionResult<Promotion>();
    }

    [HttpGet]
    [Route("Promotion/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.promotionService.SeekByValue(seekValue, Promotion.Informer);

        return result.ToActionResult<Promotion>();
    }

    [HttpDelete]
    [Route("Promotion/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Promotion promotion)
    {
        var result = await this.promotionService.Delete(promotion, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Promotion.CollectionOfAdvertisementPlan
    [HttpPost]
    [Route("Promotion/{promotion_id:int}/AdvertisementPlan")]
    public IActionResult CollectionOfAdvertisementPlan([FromRoute(Name = "promotion_id")] int id, [FromBody] AdvertisementPlan advertisementPlan)
    {
        return this.promotionService.CollectionOfAdvertisementPlan(id, advertisementPlan, this.UserCredit).ToActionResult();
    }
}
