
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.App.Abstract;
using Nard.Entities.App;

namespace Nard.ApiServices.Controllers.App;

[Route("api/App")]
public class CredentialConfirmationController : BaseController
{
    public CredentialConfirmationController(ICredentialConfirmationService credentialConfirmationService)
    {
        this.credentialConfirmationService = credentialConfirmationService;
    }

    private ICredentialConfirmationService credentialConfirmationService { get; set; }

    [HttpGet]
    [Route("CredentialConfirmation/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.credentialConfirmationService.RetrieveById(id, CredentialConfirmation.Informer, this.UserCredit);

        return result.ToActionResult<CredentialConfirmation>();
    }

    [HttpGet]
    [Route("CredentialConfirmation/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.credentialConfirmationService.RetrieveAll(CredentialConfirmation.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<CredentialConfirmation>();
    }
            

    
    [HttpPost]
    [Route("CredentialConfirmation/Save")]
    public async Task<IActionResult> Save([FromBody] CredentialConfirmation credentialConfirmation)
    {
        var result = await this.credentialConfirmationService.Save(credentialConfirmation, this.UserCredit);

        return result.ToActionResult<CredentialConfirmation>();
    }

    
    [HttpPost]
    [Route("CredentialConfirmation/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] CredentialConfirmation credentialConfirmation)
    {
        var result = await this.credentialConfirmationService.SaveAttached(credentialConfirmation, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("CredentialConfirmation/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<CredentialConfirmation> credentialConfirmationList)
    {
        var result = await this.credentialConfirmationService.SaveBulk(credentialConfirmationList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("CredentialConfirmation/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] CredentialConfirmation credentialConfirmation, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.credentialConfirmationService.Seek(credentialConfirmation, this.UserCredit, pageNumber);

        return result.ToActionResult<CredentialConfirmation>();
    }

    [HttpGet]
    [Route("CredentialConfirmation/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.credentialConfirmationService.SeekByValue(seekValue, CredentialConfirmation.Informer);

        return result.ToActionResult<CredentialConfirmation>();
    }

    [HttpDelete]
    [Route("CredentialConfirmation/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] CredentialConfirmation credentialConfirmation)
    {
        var result = await this.credentialConfirmationService.Delete(credentialConfirmation, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
