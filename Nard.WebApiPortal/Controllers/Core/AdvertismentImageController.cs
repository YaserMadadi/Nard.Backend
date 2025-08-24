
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
public class AdvertismentImageController : BaseController
{
    public AdvertismentImageController(IAdvertismentImageService advertismentImageService)
    {
        this.advertismentImageService = advertismentImageService;
    }

    private IAdvertismentImageService advertismentImageService { get; set; }

    [HttpGet]
    [Route("AdvertismentImage/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.advertismentImageService.RetrieveById(id, AdvertismentImage.Informer, this.UserCredit);

        return result.ToActionResult<AdvertismentImage>();
    }

    [HttpGet]
    [Route("AdvertismentImage/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.advertismentImageService.RetrieveAll(AdvertismentImage.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<AdvertismentImage>();
    }
            

    
    [HttpPost]
    [Route("AdvertismentImage/Save")]
    public async Task<IActionResult> Save([FromBody] AdvertismentImage advertismentImage)
    {
        var result = await this.advertismentImageService.Save(advertismentImage, this.UserCredit);

        return result.ToActionResult<AdvertismentImage>();
    }

    
    [HttpPost]
    [Route("AdvertismentImage/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] AdvertismentImage advertismentImage)
    {
        var result = await this.advertismentImageService.SaveAttached(advertismentImage, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("AdvertismentImage/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<AdvertismentImage> advertismentImageList)
    {
        var result = await this.advertismentImageService.SaveBulk(advertismentImageList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("AdvertismentImage/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] AdvertismentImage advertismentImage, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.advertismentImageService.Seek(advertismentImage, this.UserCredit, pageNumber);

        return result.ToActionResult<AdvertismentImage>();
    }

    [HttpGet]
    [Route("AdvertismentImage/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.advertismentImageService.SeekByValue(seekValue, AdvertismentImage.Informer);

        return result.ToActionResult<AdvertismentImage>();
    }

    [HttpDelete]
    [Route("AdvertismentImage/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] AdvertismentImage advertismentImage)
    {
        var result = await this.advertismentImageService.Delete(advertismentImage, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
