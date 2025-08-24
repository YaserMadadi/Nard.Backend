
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
public class BusinessActiveTimeController : BaseController
{
    public BusinessActiveTimeController(IBusinessActiveTimeService businessActiveTimeService)
    {
        this.businessActiveTimeService = businessActiveTimeService;
    }

    private IBusinessActiveTimeService businessActiveTimeService { get; set; }

    [HttpGet]
    [Route("BusinessActiveTime/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessActiveTimeService.RetrieveById(id, BusinessActiveTime.Informer, this.UserCredit);

        return result.ToActionResult<BusinessActiveTime>();
    }

    [HttpGet]
    [Route("BusinessActiveTime/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessActiveTimeService.RetrieveAll(BusinessActiveTime.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessActiveTime>();
    }
            

    
    [HttpPost]
    [Route("BusinessActiveTime/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessActiveTime businessActiveTime)
    {
        var result = await this.businessActiveTimeService.Save(businessActiveTime, this.UserCredit);

        return result.ToActionResult<BusinessActiveTime>();
    }

    
    [HttpPost]
    [Route("BusinessActiveTime/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessActiveTime businessActiveTime)
    {
        var result = await this.businessActiveTimeService.SaveAttached(businessActiveTime, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessActiveTime/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessActiveTime> businessActiveTimeList)
    {
        var result = await this.businessActiveTimeService.SaveBulk(businessActiveTimeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessActiveTime/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessActiveTime businessActiveTime, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessActiveTimeService.Seek(businessActiveTime, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessActiveTime>();
    }

    [HttpGet]
    [Route("BusinessActiveTime/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessActiveTimeService.SeekByValue(seekValue, BusinessActiveTime.Informer);

        return result.ToActionResult<BusinessActiveTime>();
    }

    [HttpDelete]
    [Route("BusinessActiveTime/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessActiveTime businessActiveTime)
    {
        var result = await this.businessActiveTimeService.Delete(businessActiveTime, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
