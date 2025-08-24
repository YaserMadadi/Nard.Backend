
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
public class StatusController : BaseController
{
    public StatusController(IStatusService statusService)
    {
        this.statusService = statusService;
    }

    private IStatusService statusService { get; set; }

    [HttpGet]
    [Route("Status/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.statusService.RetrieveById(id, Status.Informer, this.UserCredit);

        return result.ToActionResult<Status>();
    }

    [HttpGet]
    [Route("Status/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.statusService.RetrieveAll(Status.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Status>();
    }
            

    
    [HttpPost]
    [Route("Status/Save")]
    public async Task<IActionResult> Save([FromBody] Status status)
    {
        var result = await this.statusService.Save(status, this.UserCredit);

        return result.ToActionResult<Status>();
    }

    
    [HttpPost]
    [Route("Status/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Status status)
    {
        var result = await this.statusService.SaveAttached(status, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Status/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Status> statusList)
    {
        var result = await this.statusService.SaveBulk(statusList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Status/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Status status, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.statusService.Seek(status, this.UserCredit, pageNumber);

        return result.ToActionResult<Status>();
    }

    [HttpGet]
    [Route("Status/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.statusService.SeekByValue(seekValue, Status.Informer);

        return result.ToActionResult<Status>();
    }

    [HttpDelete]
    [Route("Status/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Status status)
    {
        var result = await this.statusService.Delete(status, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Status.CollectionOfAdvertisementPlan
    [HttpPost]
    [Route("Status/{status_id:int}/AdvertisementPlan")]
    public IActionResult CollectionOfAdvertisementPlan([FromRoute(Name = "status_id")] int id, [FromBody] AdvertisementPlan advertisementPlan)
    {
        return this.statusService.CollectionOfAdvertisementPlan(id, advertisementPlan, this.UserCredit).ToActionResult();
    }
}
