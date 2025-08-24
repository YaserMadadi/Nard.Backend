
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
public class UserTypeController : BaseController
{
    public UserTypeController(IUserTypeService userTypeService)
    {
        this.userTypeService = userTypeService;
    }

    private IUserTypeService userTypeService { get; set; }

    [HttpGet]
    [Route("UserType/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.userTypeService.RetrieveById(id, UserType.Informer, this.UserCredit);

        return result.ToActionResult<UserType>();
    }

    [HttpGet]
    [Route("UserType/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.userTypeService.RetrieveAll(UserType.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<UserType>();
    }
            

    
    [HttpPost]
    [Route("UserType/Save")]
    public async Task<IActionResult> Save([FromBody] UserType userType)
    {
        var result = await this.userTypeService.Save(userType, this.UserCredit);

        return result.ToActionResult<UserType>();
    }

    
    [HttpPost]
    [Route("UserType/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] UserType userType)
    {
        var result = await this.userTypeService.SaveAttached(userType, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("UserType/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<UserType> userTypeList)
    {
        var result = await this.userTypeService.SaveBulk(userTypeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("UserType/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] UserType userType, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.userTypeService.Seek(userType, this.UserCredit, pageNumber);

        return result.ToActionResult<UserType>();
    }

    [HttpGet]
    [Route("UserType/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.userTypeService.SeekByValue(seekValue, UserType.Informer);

        return result.ToActionResult<UserType>();
    }

    [HttpDelete]
    [Route("UserType/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] UserType userType)
    {
        var result = await this.userTypeService.Delete(userType, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// UserType.CollectionOfMenuSection
    [HttpPost]
    [Route("UserType/{userType_id:int}/MenuSection")]
    public IActionResult CollectionOfMenuSection([FromRoute(Name = "userType_id")] int id, [FromBody] MenuSection menuSection)
    {
        return this.userTypeService.CollectionOfMenuSection(id, menuSection, this.UserCredit).ToActionResult();
    }
}
