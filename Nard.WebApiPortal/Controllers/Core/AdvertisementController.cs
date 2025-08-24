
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
public class AdvertisementController : BaseController
{
    public AdvertisementController(IAdvertisementService advertisementService)
    {
        this.advertisementService = advertisementService;
    }

    private IAdvertisementService advertisementService { get; set; }

    [HttpGet]
    [Route("Advertisement/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.advertisementService.RetrieveById(id, Advertisement.Informer, this.UserCredit);

        return result.ToActionResult<Advertisement>();
    }

    [HttpGet]
    [Route("Advertisement/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.advertisementService.RetrieveAll(Advertisement.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Advertisement>();
    }
            

    
    [HttpPost]
    [Route("Advertisement/Save")]
    public async Task<IActionResult> Save([FromBody] Advertisement advertisement)
    {
        var result = await this.advertisementService.Save(advertisement, this.UserCredit);

        return result.ToActionResult<Advertisement>();
    }

    
    [HttpPost]
    [Route("Advertisement/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Advertisement advertisement)
    {
        var result = await this.advertisementService.SaveAttached(advertisement, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Advertisement/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Advertisement> advertisementList)
    {
        var result = await this.advertisementService.SaveBulk(advertisementList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Advertisement/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Advertisement advertisement, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.advertisementService.Seek(advertisement, this.UserCredit, pageNumber);

        return result.ToActionResult<Advertisement>();
    }

    [HttpGet]
    [Route("Advertisement/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.advertisementService.SeekByValue(seekValue, Advertisement.Informer);

        return result.ToActionResult<Advertisement>();
    }

    [HttpDelete]
    [Route("Advertisement/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Advertisement advertisement)
    {
        var result = await this.advertisementService.Delete(advertisement, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Advertisement.CollectionOfAdvertisementPlan
    [HttpPost]
    [Route("Advertisement/{advertisement_id:int}/AdvertisementPlan")]
    public IActionResult CollectionOfAdvertisementPlan([FromRoute(Name = "advertisement_id")] int id, [FromBody] AdvertisementPlan advertisementPlan)
    {
        return this.advertisementService.CollectionOfAdvertisementPlan(id, advertisementPlan, this.UserCredit).ToActionResult();
    }

		//// Advertisement.CollectionOfAdvertismentImage
    [HttpPost]
    [Route("Advertisement/{advertisement_id:int}/AdvertismentImage")]
    public IActionResult CollectionOfAdvertismentImage([FromRoute(Name = "advertisement_id")] int id, [FromBody] AdvertismentImage advertismentImage)
    {
        return this.advertisementService.CollectionOfAdvertismentImage(id, advertismentImage, this.UserCredit).ToActionResult();
    }
}
