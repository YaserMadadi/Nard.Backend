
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
public class DurationController : BaseController
{
    public DurationController(IDurationService durationService)
    {
        this.durationService = durationService;
    }

    private IDurationService durationService { get; set; }

    [HttpGet]
    [Route("Duration/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.durationService.RetrieveById(id, Duration.Informer, this.UserCredit);

        return result.ToActionResult<Duration>();
    }

    [HttpGet]
    [Route("Duration/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.durationService.RetrieveAll(Duration.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Duration>();
    }
            

    
    [HttpPost]
    [Route("Duration/Save")]
    public async Task<IActionResult> Save([FromBody] Duration duration)
    {
        var result = await this.durationService.Save(duration, this.UserCredit);

        return result.ToActionResult<Duration>();
    }

    
    [HttpPost]
    [Route("Duration/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Duration duration)
    {
        var result = await this.durationService.SaveAttached(duration, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Duration/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Duration> durationList)
    {
        var result = await this.durationService.SaveBulk(durationList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Duration/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Duration duration, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.durationService.Seek(duration, this.UserCredit, pageNumber);

        return result.ToActionResult<Duration>();
    }

    [HttpGet]
    [Route("Duration/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.durationService.SeekByValue(seekValue, Duration.Informer);

        return result.ToActionResult<Duration>();
    }

    [HttpDelete]
    [Route("Duration/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Duration duration)
    {
        var result = await this.durationService.Delete(duration, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Duration.CollectionOfPlan
    [HttpPost]
    [Route("Duration/{duration_id:int}/Plan")]
    public IActionResult CollectionOfPlan([FromRoute(Name = "duration_id")] int id, [FromBody] Plan plan)
    {
        return this.durationService.CollectionOfPlan(id, plan, this.UserCredit).ToActionResult();
    }
}
