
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
public class DailyViewReportController : BaseController
{
    public DailyViewReportController(IDailyViewReportService dailyViewReportService)
    {
        this.dailyViewReportService = dailyViewReportService;
    }

    private IDailyViewReportService dailyViewReportService { get; set; }

    [HttpGet]
    [Route("DailyViewReport/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.dailyViewReportService.RetrieveById(id, DailyViewReport.Informer, this.UserCredit);

        return result.ToActionResult<DailyViewReport>();
    }

    [HttpGet]
    [Route("DailyViewReport/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.dailyViewReportService.RetrieveAll(DailyViewReport.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<DailyViewReport>();
    }
            

    
    [HttpPost]
    [Route("DailyViewReport/Save")]
    public async Task<IActionResult> Save([FromBody] DailyViewReport dailyViewReport)
    {
        var result = await this.dailyViewReportService.Save(dailyViewReport, this.UserCredit);

        return result.ToActionResult<DailyViewReport>();
    }

    
    [HttpPost]
    [Route("DailyViewReport/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] DailyViewReport dailyViewReport)
    {
        var result = await this.dailyViewReportService.SaveAttached(dailyViewReport, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("DailyViewReport/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<DailyViewReport> dailyViewReportList)
    {
        var result = await this.dailyViewReportService.SaveBulk(dailyViewReportList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("DailyViewReport/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] DailyViewReport dailyViewReport, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.dailyViewReportService.Seek(dailyViewReport, this.UserCredit, pageNumber);

        return result.ToActionResult<DailyViewReport>();
    }

    [HttpGet]
    [Route("DailyViewReport/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.dailyViewReportService.SeekByValue(seekValue, DailyViewReport.Informer);

        return result.ToActionResult<DailyViewReport>();
    }

    [HttpDelete]
    [Route("DailyViewReport/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] DailyViewReport dailyViewReport)
    {
        var result = await this.dailyViewReportService.Delete(dailyViewReport, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
