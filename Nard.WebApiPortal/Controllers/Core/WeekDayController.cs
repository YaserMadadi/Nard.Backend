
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
public class WeekDayController : BaseController
{
    public WeekDayController(IWeekDayService weekDayService)
    {
        this.weekDayService = weekDayService;
    }

    private IWeekDayService weekDayService { get; set; }

    [HttpGet]
    [Route("WeekDay/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.weekDayService.RetrieveById(id, WeekDay.Informer, this.UserCredit);

        return result.ToActionResult<WeekDay>();
    }

    [HttpGet]
    [Route("WeekDay/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.weekDayService.RetrieveAll(WeekDay.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<WeekDay>();
    }
            

    
    [HttpPost]
    [Route("WeekDay/Save")]
    public async Task<IActionResult> Save([FromBody] WeekDay weekDay)
    {
        var result = await this.weekDayService.Save(weekDay, this.UserCredit);

        return result.ToActionResult<WeekDay>();
    }

    
    [HttpPost]
    [Route("WeekDay/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] WeekDay weekDay)
    {
        var result = await this.weekDayService.SaveAttached(weekDay, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("WeekDay/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<WeekDay> weekDayList)
    {
        var result = await this.weekDayService.SaveBulk(weekDayList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("WeekDay/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] WeekDay weekDay, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.weekDayService.Seek(weekDay, this.UserCredit, pageNumber);

        return result.ToActionResult<WeekDay>();
    }

    [HttpGet]
    [Route("WeekDay/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.weekDayService.SeekByValue(seekValue, WeekDay.Informer);

        return result.ToActionResult<WeekDay>();
    }

    [HttpDelete]
    [Route("WeekDay/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] WeekDay weekDay)
    {
        var result = await this.weekDayService.Delete(weekDay, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// WeekDay.CollectionOfBusinessActiveTime
    [HttpPost]
    [Route("WeekDay/{weekDay_id:int}/BusinessActiveTime")]
    public IActionResult CollectionOfBusinessActiveTime([FromRoute(Name = "weekDay_id")] int id, [FromBody] BusinessActiveTime businessActiveTime)
    {
        return this.weekDayService.CollectionOfBusinessActiveTime(id, businessActiveTime, this.UserCredit).ToActionResult();
    }
}
