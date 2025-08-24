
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
public class AdvertisementTypeController : BaseController
{
    public AdvertisementTypeController(IAdvertisementTypeService advertisementTypeService)
    {
        this.advertisementTypeService = advertisementTypeService;
    }

    private IAdvertisementTypeService advertisementTypeService { get; set; }

    [HttpGet]
    [Route("AdvertisementType/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.advertisementTypeService.RetrieveById(id, AdvertisementType.Informer, this.UserCredit);

        return result.ToActionResult<AdvertisementType>();
    }

    [HttpGet]
    [Route("AdvertisementType/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.advertisementTypeService.RetrieveAll(AdvertisementType.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<AdvertisementType>();
    }
            

    
    [HttpPost]
    [Route("AdvertisementType/Save")]
    public async Task<IActionResult> Save([FromBody] AdvertisementType advertisementType)
    {
        var result = await this.advertisementTypeService.Save(advertisementType, this.UserCredit);

        return result.ToActionResult<AdvertisementType>();
    }

    
    [HttpPost]
    [Route("AdvertisementType/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] AdvertisementType advertisementType)
    {
        var result = await this.advertisementTypeService.SaveAttached(advertisementType, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("AdvertisementType/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<AdvertisementType> advertisementTypeList)
    {
        var result = await this.advertisementTypeService.SaveBulk(advertisementTypeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("AdvertisementType/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] AdvertisementType advertisementType, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.advertisementTypeService.Seek(advertisementType, this.UserCredit, pageNumber);

        return result.ToActionResult<AdvertisementType>();
    }

    [HttpGet]
    [Route("AdvertisementType/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.advertisementTypeService.SeekByValue(seekValue, AdvertisementType.Informer);

        return result.ToActionResult<AdvertisementType>();
    }

    [HttpDelete]
    [Route("AdvertisementType/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] AdvertisementType advertisementType)
    {
        var result = await this.advertisementTypeService.Delete(advertisementType, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// AdvertisementType.CollectionOfPlan
    [HttpPost]
    [Route("AdvertisementType/{advertisementType_id:int}/Plan")]
    public IActionResult CollectionOfPlan([FromRoute(Name = "advertisementType_id")] int id, [FromBody] Plan plan)
    {
        return this.advertisementTypeService.CollectionOfPlan(id, plan, this.UserCredit).ToActionResult();
    }

		//// AdvertisementType.CollectionOfPromotion
    [HttpPost]
    [Route("AdvertisementType/{advertisementType_id:int}/Promotion")]
    public IActionResult CollectionOfPromotion([FromRoute(Name = "advertisementType_id")] int id, [FromBody] Promotion promotion)
    {
        return this.advertisementTypeService.CollectionOfPromotion(id, promotion, this.UserCredit).ToActionResult();
    }
}
