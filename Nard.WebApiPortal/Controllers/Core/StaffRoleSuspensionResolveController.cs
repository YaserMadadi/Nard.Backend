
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
public class StaffRoleSuspensionResolveController : BaseController
{
    public StaffRoleSuspensionResolveController(IStaffRoleSuspensionResolveService staffRoleSuspensionResolveService)
    {
        this.staffRoleSuspensionResolveService = staffRoleSuspensionResolveService;
    }

    private IStaffRoleSuspensionResolveService staffRoleSuspensionResolveService { get; set; }

    [HttpGet]
    [Route("StaffRoleSuspensionResolve/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.staffRoleSuspensionResolveService.RetrieveById(id, StaffRoleSuspensionResolve.Informer, this.UserCredit);

        return result.ToActionResult<StaffRoleSuspensionResolve>();
    }

    [HttpGet]
    [Route("StaffRoleSuspensionResolve/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.staffRoleSuspensionResolveService.RetrieveAll(StaffRoleSuspensionResolve.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<StaffRoleSuspensionResolve>();
    }
            

    
    [HttpPost]
    [Route("StaffRoleSuspensionResolve/Save")]
    public async Task<IActionResult> Save([FromBody] StaffRoleSuspensionResolve staffRoleSuspensionResolve)
    {
        var result = await this.staffRoleSuspensionResolveService.Save(staffRoleSuspensionResolve, this.UserCredit);

        return result.ToActionResult<StaffRoleSuspensionResolve>();
    }

    
    [HttpPost]
    [Route("StaffRoleSuspensionResolve/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] StaffRoleSuspensionResolve staffRoleSuspensionResolve)
    {
        var result = await this.staffRoleSuspensionResolveService.SaveAttached(staffRoleSuspensionResolve, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("StaffRoleSuspensionResolve/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<StaffRoleSuspensionResolve> staffRoleSuspensionResolveList)
    {
        var result = await this.staffRoleSuspensionResolveService.SaveBulk(staffRoleSuspensionResolveList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("StaffRoleSuspensionResolve/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] StaffRoleSuspensionResolve staffRoleSuspensionResolve, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.staffRoleSuspensionResolveService.Seek(staffRoleSuspensionResolve, this.UserCredit, pageNumber);

        return result.ToActionResult<StaffRoleSuspensionResolve>();
    }

    [HttpGet]
    [Route("StaffRoleSuspensionResolve/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.staffRoleSuspensionResolveService.SeekByValue(seekValue, StaffRoleSuspensionResolve.Informer);

        return result.ToActionResult<StaffRoleSuspensionResolve>();
    }

    [HttpDelete]
    [Route("StaffRoleSuspensionResolve/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] StaffRoleSuspensionResolve staffRoleSuspensionResolve)
    {
        var result = await this.staffRoleSuspensionResolveService.Delete(staffRoleSuspensionResolve, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
