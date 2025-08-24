
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.App.Abstract;
using Nard.Entities.App;
using Nard.Entities.Core;

namespace Nard.ApiServices.Controllers.App;

[Route("api/App")]
public class UserCredentialController : BaseController
{
    public UserCredentialController(IUserCredentialService userCredentialService)
    {
        this.userCredentialService = userCredentialService;
    }

    private IUserCredentialService userCredentialService { get; set; }

    [HttpGet]
    [Route("UserCredential/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.userCredentialService.RetrieveById(id, UserCredential.Informer, this.UserCredit);

        return result.ToActionResult<UserCredential>();
    }

    [HttpGet]
    [Route("UserCredential/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.userCredentialService.RetrieveAll(UserCredential.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<UserCredential>();
    }
            

    
    [HttpPost]
    [Route("UserCredential/Save")]
    public async Task<IActionResult> Save([FromBody] UserCredential userCredential)
    {
        var result = await this.userCredentialService.Save(userCredential, this.UserCredit);

        return result.ToActionResult<UserCredential>();
    }

    
    [HttpPost]
    [Route("UserCredential/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] UserCredential userCredential)
    {
        var result = await this.userCredentialService.SaveAttached(userCredential, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("UserCredential/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<UserCredential> userCredentialList)
    {
        var result = await this.userCredentialService.SaveBulk(userCredentialList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("UserCredential/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] UserCredential userCredential, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.userCredentialService.Seek(userCredential, this.UserCredit, pageNumber);

        return result.ToActionResult<UserCredential>();
    }

    [HttpGet]
    [Route("UserCredential/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.userCredentialService.SeekByValue(seekValue, UserCredential.Informer);

        return result.ToActionResult<UserCredential>();
    }

    [HttpDelete]
    [Route("UserCredential/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] UserCredential userCredential)
    {
        var result = await this.userCredentialService.Delete(userCredential, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// UserCredential.CollectionOfBusinessOwnerProfile
    [HttpPost]
    [Route("UserCredential/{userCredential_id:int}/BusinessOwnerProfile")]
    public IActionResult CollectionOfBusinessOwnerProfile([FromRoute(Name = "userCredential_id")] int id, [FromBody] BusinessOwnerProfile businessOwnerProfile)
    {
        return this.userCredentialService.CollectionOfBusinessOwnerProfile(id, businessOwnerProfile, this.UserCredit).ToActionResult();
    }

		//// UserCredential.CollectionOfCredentialConfirmation
    [HttpPost]
    [Route("UserCredential/{userCredential_id:int}/CredentialConfirmation")]
    public IActionResult CollectionOfCredentialConfirmation([FromRoute(Name = "userCredential_id")] int id, [FromBody] CredentialConfirmation credentialConfirmation)
    {
        return this.userCredentialService.CollectionOfCredentialConfirmation(id, credentialConfirmation, this.UserCredit).ToActionResult();
    }

		//// UserCredential.CollectionOfStaff
    [HttpPost]
    [Route("UserCredential/{userCredential_id:int}/Staff")]
    public IActionResult CollectionOfStaff([FromRoute(Name = "userCredential_id")] int id, [FromBody] Staff staff)
    {
        return this.userCredentialService.CollectionOfStaff(id, staff, this.UserCredit).ToActionResult();
    }
}
