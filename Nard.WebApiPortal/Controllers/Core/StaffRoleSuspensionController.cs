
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
public class StaffRoleSuspensionController : BaseController
{
    public StaffRoleSuspensionController(IStaffRoleSuspensionService staffRoleSuspensionService)
    {
        this.staffRoleSuspensionService = staffRoleSuspensionService;
    }

    private IStaffRoleSuspensionService staffRoleSuspensionService { get; set; }

    [HttpGet]
    [Route("StaffRoleSuspension/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.staffRoleSuspensionService.RetrieveById(id, StaffRoleSuspension.Informer, this.UserCredit);

        return result.ToActionResult<StaffRoleSuspension>();
    }

    [HttpGet]
    [Route("StaffRoleSuspension/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.staffRoleSuspensionService.RetrieveAll(StaffRoleSuspension.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<StaffRoleSuspension>();
    }
            

    
    [HttpPost]
    [Route("StaffRoleSuspension/Save")]
    public async Task<IActionResult> Save([FromBody] StaffRoleSuspension staffRoleSuspension)
    {
        var result = await this.staffRoleSuspensionService.Save(staffRoleSuspension, this.UserCredit);

        return result.ToActionResult<StaffRoleSuspension>();
    }

    
    [HttpPost]
    [Route("StaffRoleSuspension/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] StaffRoleSuspension staffRoleSuspension)
    {
        var result = await this.staffRoleSuspensionService.SaveAttached(staffRoleSuspension, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("StaffRoleSuspension/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<StaffRoleSuspension> staffRoleSuspensionList)
    {
        var result = await this.staffRoleSuspensionService.SaveBulk(staffRoleSuspensionList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("StaffRoleSuspension/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] StaffRoleSuspension staffRoleSuspension, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.staffRoleSuspensionService.Seek(staffRoleSuspension, this.UserCredit, pageNumber);

        return result.ToActionResult<StaffRoleSuspension>();
    }

    [HttpGet]
    [Route("StaffRoleSuspension/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.staffRoleSuspensionService.SeekByValue(seekValue, StaffRoleSuspension.Informer);

        return result.ToActionResult<StaffRoleSuspension>();
    }

    [HttpDelete]
    [Route("StaffRoleSuspension/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] StaffRoleSuspension staffRoleSuspension)
    {
        var result = await this.staffRoleSuspensionService.Delete(staffRoleSuspension, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// StaffRoleSuspension.CollectionOfStaffRoleSuspensionResolve
    [HttpPost]
    [Route("StaffRoleSuspension/{staffRoleSuspension_id:int}/StaffRoleSuspensionResolve")]
    public IActionResult CollectionOfStaffRoleSuspensionResolve([FromRoute(Name = "staffRoleSuspension_id")] int id, [FromBody] StaffRoleSuspensionResolve staffRoleSuspensionResolve)
    {
        return this.staffRoleSuspensionService.CollectionOfStaffRoleSuspensionResolve(id, staffRoleSuspensionResolve, this.UserCredit).ToActionResult();
    }
}
