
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
public class BusinessBranchController : BaseController
{
    public BusinessBranchController(IBusinessBranchService businessBranchService)
    {
        this.businessBranchService = businessBranchService;
    }

    private IBusinessBranchService businessBranchService { get; set; }

    [HttpGet]
    [Route("BusinessBranch/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessBranchService.RetrieveById(id, BusinessBranch.Informer, this.UserCredit);

        return result.ToActionResult<BusinessBranch>();
    }

    [HttpGet]
    [Route("BusinessBranch/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessBranchService.RetrieveAll(BusinessBranch.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessBranch>();
    }
            

    
    [HttpPost]
    [Route("BusinessBranch/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessBranch businessBranch)
    {
        var result = await this.businessBranchService.Save(businessBranch, this.UserCredit);

        return result.ToActionResult<BusinessBranch>();
    }

    
    [HttpPost]
    [Route("BusinessBranch/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessBranch businessBranch)
    {
        var result = await this.businessBranchService.SaveAttached(businessBranch, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessBranch/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessBranch> businessBranchList)
    {
        var result = await this.businessBranchService.SaveBulk(businessBranchList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessBranch/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessBranch businessBranch, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessBranchService.Seek(businessBranch, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessBranch>();
    }

    [HttpGet]
    [Route("BusinessBranch/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessBranchService.SeekByValue(seekValue, BusinessBranch.Informer);

        return result.ToActionResult<BusinessBranch>();
    }

    [HttpDelete]
    [Route("BusinessBranch/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessBranch businessBranch)
    {
        var result = await this.businessBranchService.Delete(businessBranch, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
