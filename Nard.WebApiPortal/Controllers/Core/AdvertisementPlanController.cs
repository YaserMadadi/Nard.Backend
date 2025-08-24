
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.Core.Abstract;
using Nard.Entities.Core;
using Nard.Entities.Trade;

namespace Nard.ApiServices.Controllers.Core;

[Route("api/Core")]
public class AdvertisementPlanController : BaseController
{
    public AdvertisementPlanController(IAdvertisementPlanService advertisementPlanService)
    {
        this.advertisementPlanService = advertisementPlanService;
    }

    private IAdvertisementPlanService advertisementPlanService { get; set; }

    [HttpGet]
    [Route("AdvertisementPlan/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.advertisementPlanService.RetrieveById(id, AdvertisementPlan.Informer, this.UserCredit);

        return result.ToActionResult<AdvertisementPlan>();
    }

    [HttpGet]
    [Route("AdvertisementPlan/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.advertisementPlanService.RetrieveAll(AdvertisementPlan.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<AdvertisementPlan>();
    }
            

    
    [HttpPost]
    [Route("AdvertisementPlan/Save")]
    public async Task<IActionResult> Save([FromBody] AdvertisementPlan advertisementPlan)
    {
        var result = await this.advertisementPlanService.Save(advertisementPlan, this.UserCredit);

        return result.ToActionResult<AdvertisementPlan>();
    }

    
    [HttpPost]
    [Route("AdvertisementPlan/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] AdvertisementPlan advertisementPlan)
    {
        var result = await this.advertisementPlanService.SaveAttached(advertisementPlan, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("AdvertisementPlan/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<AdvertisementPlan> advertisementPlanList)
    {
        var result = await this.advertisementPlanService.SaveBulk(advertisementPlanList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("AdvertisementPlan/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] AdvertisementPlan advertisementPlan, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.advertisementPlanService.Seek(advertisementPlan, this.UserCredit, pageNumber);

        return result.ToActionResult<AdvertisementPlan>();
    }

    [HttpGet]
    [Route("AdvertisementPlan/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.advertisementPlanService.SeekByValue(seekValue, AdvertisementPlan.Informer);

        return result.ToActionResult<AdvertisementPlan>();
    }

    [HttpDelete]
    [Route("AdvertisementPlan/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] AdvertisementPlan advertisementPlan)
    {
        var result = await this.advertisementPlanService.Delete(advertisementPlan, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// AdvertisementPlan.CollectionOfInvoice
    [HttpPost]
    [Route("AdvertisementPlan/{advertisementPlan_id:int}/Invoice")]
    public IActionResult CollectionOfInvoice([FromRoute(Name = "advertisementPlan_id")] int id, [FromBody] Invoice invoice)
    {
        return this.advertisementPlanService.CollectionOfInvoice(id, invoice, this.UserCredit).ToActionResult();
    }
}
