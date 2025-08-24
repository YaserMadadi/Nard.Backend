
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
public class BusinessViewController : BaseController
{
    public BusinessViewController(IBusinessViewService businessViewService)
    {
        this.businessViewService = businessViewService;
    }

    private IBusinessViewService businessViewService { get; set; }

    [HttpGet]
    [Route("BusinessView/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessViewService.RetrieveById(id, BusinessView.Informer, this.UserCredit);

        return result.ToActionResult<BusinessView>();
    }

    [HttpGet]
    [Route("BusinessView/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessViewService.RetrieveAll(BusinessView.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessView>();
    }
            

    
    [HttpPost]
    [Route("BusinessView/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessView businessView)
    {
        var result = await this.businessViewService.Save(businessView, this.UserCredit);

        return result.ToActionResult<BusinessView>();
    }

    
    [HttpPost]
    [Route("BusinessView/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessView businessView)
    {
        var result = await this.businessViewService.SaveAttached(businessView, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessView/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessView> businessViewList)
    {
        var result = await this.businessViewService.SaveBulk(businessViewList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessView/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessView businessView, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessViewService.Seek(businessView, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessView>();
    }

    [HttpGet]
    [Route("BusinessView/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessViewService.SeekByValue(seekValue, BusinessView.Informer);

        return result.ToActionResult<BusinessView>();
    }

    [HttpDelete]
    [Route("BusinessView/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessView businessView)
    {
        var result = await this.businessViewService.Delete(businessView, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
