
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
public class BusinessKeywordController : BaseController
{
    public BusinessKeywordController(IBusinessKeywordService businessKeywordService)
    {
        this.businessKeywordService = businessKeywordService;
    }

    private IBusinessKeywordService businessKeywordService { get; set; }

    [HttpGet]
    [Route("BusinessKeyword/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessKeywordService.RetrieveById(id, BusinessKeyword.Informer, this.UserCredit);

        return result.ToActionResult<BusinessKeyword>();
    }

    [HttpGet]
    [Route("BusinessKeyword/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessKeywordService.RetrieveAll(BusinessKeyword.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessKeyword>();
    }
            

    
    [HttpPost]
    [Route("BusinessKeyword/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessKeyword businessKeyword)
    {
        var result = await this.businessKeywordService.Save(businessKeyword, this.UserCredit);

        return result.ToActionResult<BusinessKeyword>();
    }

    
    [HttpPost]
    [Route("BusinessKeyword/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessKeyword businessKeyword)
    {
        var result = await this.businessKeywordService.SaveAttached(businessKeyword, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessKeyword/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessKeyword> businessKeywordList)
    {
        var result = await this.businessKeywordService.SaveBulk(businessKeywordList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessKeyword/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessKeyword businessKeyword, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessKeywordService.Seek(businessKeyword, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessKeyword>();
    }

    [HttpGet]
    [Route("BusinessKeyword/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessKeywordService.SeekByValue(seekValue, BusinessKeyword.Informer);

        return result.ToActionResult<BusinessKeyword>();
    }

    [HttpDelete]
    [Route("BusinessKeyword/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessKeyword businessKeyword)
    {
        var result = await this.businessKeywordService.Delete(businessKeyword, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
