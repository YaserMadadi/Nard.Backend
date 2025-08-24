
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
public class BusinessImageController : BaseController
{
    public BusinessImageController(IBusinessImageService businessImageService)
    {
        this.businessImageService = businessImageService;
    }

    private IBusinessImageService businessImageService { get; set; }

    [HttpGet]
    [Route("BusinessImage/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessImageService.RetrieveById(id, BusinessImage.Informer, this.UserCredit);

        return result.ToActionResult<BusinessImage>();
    }

    [HttpGet]
    [Route("BusinessImage/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessImageService.RetrieveAll(BusinessImage.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessImage>();
    }
            

    
    [HttpPost]
    [Route("BusinessImage/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessImage businessImage)
    {
        var result = await this.businessImageService.Save(businessImage, this.UserCredit);

        return result.ToActionResult<BusinessImage>();
    }

    
    [HttpPost]
    [Route("BusinessImage/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessImage businessImage)
    {
        var result = await this.businessImageService.SaveAttached(businessImage, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessImage/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessImage> businessImageList)
    {
        var result = await this.businessImageService.SaveBulk(businessImageList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessImage/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessImage businessImage, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessImageService.Seek(businessImage, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessImage>();
    }

    [HttpGet]
    [Route("BusinessImage/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessImageService.SeekByValue(seekValue, BusinessImage.Informer);

        return result.ToActionResult<BusinessImage>();
    }

    [HttpDelete]
    [Route("BusinessImage/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessImage businessImage)
    {
        var result = await this.businessImageService.Delete(businessImage, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
