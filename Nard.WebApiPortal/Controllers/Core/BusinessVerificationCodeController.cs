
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
public class BusinessVerificationCodeController : BaseController
{
    public BusinessVerificationCodeController(IBusinessVerificationCodeService businessVerificationCodeService)
    {
        this.businessVerificationCodeService = businessVerificationCodeService;
    }

    private IBusinessVerificationCodeService businessVerificationCodeService { get; set; }

    [HttpGet]
    [Route("BusinessVerificationCode/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessVerificationCodeService.RetrieveById(id, BusinessVerificationCode.Informer, this.UserCredit);

        return result.ToActionResult<BusinessVerificationCode>();
    }

    [HttpGet]
    [Route("BusinessVerificationCode/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessVerificationCodeService.RetrieveAll(BusinessVerificationCode.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessVerificationCode>();
    }
            

    
    [HttpPost]
    [Route("BusinessVerificationCode/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessVerificationCode businessVerificationCode)
    {
        var result = await this.businessVerificationCodeService.Save(businessVerificationCode, this.UserCredit);

        return result.ToActionResult<BusinessVerificationCode>();
    }

    
    [HttpPost]
    [Route("BusinessVerificationCode/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessVerificationCode businessVerificationCode)
    {
        var result = await this.businessVerificationCodeService.SaveAttached(businessVerificationCode, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessVerificationCode/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessVerificationCode> businessVerificationCodeList)
    {
        var result = await this.businessVerificationCodeService.SaveBulk(businessVerificationCodeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessVerificationCode/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessVerificationCode businessVerificationCode, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessVerificationCodeService.Seek(businessVerificationCode, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessVerificationCode>();
    }

    [HttpGet]
    [Route("BusinessVerificationCode/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessVerificationCodeService.SeekByValue(seekValue, BusinessVerificationCode.Informer);

        return result.ToActionResult<BusinessVerificationCode>();
    }

    [HttpDelete]
    [Route("BusinessVerificationCode/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessVerificationCode businessVerificationCode)
    {
        var result = await this.businessVerificationCodeService.Delete(businessVerificationCode, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
