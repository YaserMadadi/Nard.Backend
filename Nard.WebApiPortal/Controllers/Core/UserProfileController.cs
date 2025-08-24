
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
public class UserProfileController : BaseController
{
    public UserProfileController(IUserProfileService userProfileService)
    {
        this.userProfileService = userProfileService;
    }

    private IUserProfileService userProfileService { get; set; }

    [HttpGet]
    [Route("UserProfile/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.userProfileService.RetrieveById(id, UserProfile.Informer, this.UserCredit);

        return result.ToActionResult<UserProfile>();
    }

    [HttpGet]
    [Route("UserProfile/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.userProfileService.RetrieveAll(UserProfile.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<UserProfile>();
    }
            

    
    [HttpPost]
    [Route("UserProfile/Save")]
    public async Task<IActionResult> Save([FromBody] UserProfile userProfile)
    {
        var result = await this.userProfileService.Save(userProfile, this.UserCredit);

        return result.ToActionResult<UserProfile>();
    }

    
    [HttpPost]
    [Route("UserProfile/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] UserProfile userProfile)
    {
        var result = await this.userProfileService.SaveAttached(userProfile, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("UserProfile/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<UserProfile> userProfileList)
    {
        var result = await this.userProfileService.SaveBulk(userProfileList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("UserProfile/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] UserProfile userProfile, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.userProfileService.Seek(userProfile, this.UserCredit, pageNumber);

        return result.ToActionResult<UserProfile>();
    }

    [HttpGet]
    [Route("UserProfile/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.userProfileService.SeekByValue(seekValue, UserProfile.Informer);

        return result.ToActionResult<UserProfile>();
    }

    [HttpDelete]
    [Route("UserProfile/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] UserProfile userProfile)
    {
        var result = await this.userProfileService.Delete(userProfile, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// UserProfile.CollectionOfBusinessReview
    [HttpPost]
    [Route("UserProfile/{userProfile_id:int}/BusinessReview")]
    public IActionResult CollectionOfBusinessReview([FromRoute(Name = "userProfile_id")] int id, [FromBody] BusinessReview businessReview)
    {
        return this.userProfileService.CollectionOfBusinessReview(id, businessReview, this.UserCredit).ToActionResult();
    }

		//// UserProfile.CollectionOfUserMessage
    [HttpPost]
    [Route("UserProfile/{userProfile_id:int}/UserMessage")]
    public IActionResult CollectionOfUserMessage([FromRoute(Name = "userProfile_id")] int id, [FromBody] UserMessage userMessage)
    {
        return this.userProfileService.CollectionOfUserMessage(id, userMessage, this.UserCredit).ToActionResult();
    }
}
