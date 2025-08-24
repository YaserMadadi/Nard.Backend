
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
public class StaffRoleController : BaseController
{
    public StaffRoleController(IStaffRoleService staffRoleService)
    {
        this.staffRoleService = staffRoleService;
    }

    private IStaffRoleService staffRoleService { get; set; }

    [HttpGet]
    [Route("StaffRole/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.staffRoleService.RetrieveById(id, StaffRole.Informer, this.UserCredit);

        return result.ToActionResult<StaffRole>();
    }

    [HttpGet]
    [Route("StaffRole/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.staffRoleService.RetrieveAll(StaffRole.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<StaffRole>();
    }
            

    
    [HttpPost]
    [Route("StaffRole/Save")]
    public async Task<IActionResult> Save([FromBody] StaffRole staffRole)
    {
        var result = await this.staffRoleService.Save(staffRole, this.UserCredit);

        return result.ToActionResult<StaffRole>();
    }

    
    [HttpPost]
    [Route("StaffRole/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] StaffRole staffRole)
    {
        var result = await this.staffRoleService.SaveAttached(staffRole, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("StaffRole/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<StaffRole> staffRoleList)
    {
        var result = await this.staffRoleService.SaveBulk(staffRoleList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("StaffRole/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] StaffRole staffRole, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.staffRoleService.Seek(staffRole, this.UserCredit, pageNumber);

        return result.ToActionResult<StaffRole>();
    }

    [HttpGet]
    [Route("StaffRole/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.staffRoleService.SeekByValue(seekValue, StaffRole.Informer);

        return result.ToActionResult<StaffRole>();
    }

    [HttpDelete]
    [Route("StaffRole/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] StaffRole staffRole)
    {
        var result = await this.staffRoleService.Delete(staffRole, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// StaffRole.CollectionOfStaffRoleSuspension
    [HttpPost]
    [Route("StaffRole/{staffRole_id:int}/StaffRoleSuspension")]
    public IActionResult CollectionOfStaffRoleSuspension([FromRoute(Name = "staffRole_id")] int id, [FromBody] StaffRoleSuspension staffRoleSuspension)
    {
        return this.staffRoleService.CollectionOfStaffRoleSuspension(id, staffRoleSuspension, this.UserCredit).ToActionResult();
    }
}
