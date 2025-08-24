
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
public class VerificationTypeController : BaseController
{
    public VerificationTypeController(IVerificationTypeService verificationTypeService)
    {
        this.verificationTypeService = verificationTypeService;
    }

    private IVerificationTypeService verificationTypeService { get; set; }

    [HttpGet]
    [Route("VerificationType/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.verificationTypeService.RetrieveById(id, VerificationType.Informer, this.UserCredit);

        return result.ToActionResult<VerificationType>();
    }

    [HttpGet]
    [Route("VerificationType/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.verificationTypeService.RetrieveAll(VerificationType.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<VerificationType>();
    }
            

    
    [HttpPost]
    [Route("VerificationType/Save")]
    public async Task<IActionResult> Save([FromBody] VerificationType verificationType)
    {
        var result = await this.verificationTypeService.Save(verificationType, this.UserCredit);

        return result.ToActionResult<VerificationType>();
    }

    
    [HttpPost]
    [Route("VerificationType/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] VerificationType verificationType)
    {
        var result = await this.verificationTypeService.SaveAttached(verificationType, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("VerificationType/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<VerificationType> verificationTypeList)
    {
        var result = await this.verificationTypeService.SaveBulk(verificationTypeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("VerificationType/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] VerificationType verificationType, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.verificationTypeService.Seek(verificationType, this.UserCredit, pageNumber);

        return result.ToActionResult<VerificationType>();
    }

    [HttpGet]
    [Route("VerificationType/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.verificationTypeService.SeekByValue(seekValue, VerificationType.Informer);

        return result.ToActionResult<VerificationType>();
    }

    [HttpDelete]
    [Route("VerificationType/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] VerificationType verificationType)
    {
        var result = await this.verificationTypeService.Delete(verificationType, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// VerificationType.CollectionOfBusinessVerificationCode
    [HttpPost]
    [Route("VerificationType/{verificationType_id:int}/BusinessVerificationCode")]
    public IActionResult CollectionOfBusinessVerificationCode([FromRoute(Name = "verificationType_id")] int id, [FromBody] BusinessVerificationCode businessVerificationCode)
    {
        return this.verificationTypeService.CollectionOfBusinessVerificationCode(id, businessVerificationCode, this.UserCredit).ToActionResult();
    }
}
