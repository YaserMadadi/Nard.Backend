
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
public class UserMessageController : BaseController
{
    public UserMessageController(IUserMessageService userMessageService)
    {
        this.userMessageService = userMessageService;
    }

    private IUserMessageService userMessageService { get; set; }

    [HttpGet]
    [Route("UserMessage/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.userMessageService.RetrieveById(id, UserMessage.Informer, this.UserCredit);

        return result.ToActionResult<UserMessage>();
    }

    [HttpGet]
    [Route("UserMessage/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.userMessageService.RetrieveAll(UserMessage.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<UserMessage>();
    }
            

    
    [HttpPost]
    [Route("UserMessage/Save")]
    public async Task<IActionResult> Save([FromBody] UserMessage userMessage)
    {
        var result = await this.userMessageService.Save(userMessage, this.UserCredit);

        return result.ToActionResult<UserMessage>();
    }

    
    [HttpPost]
    [Route("UserMessage/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] UserMessage userMessage)
    {
        var result = await this.userMessageService.SaveAttached(userMessage, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("UserMessage/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<UserMessage> userMessageList)
    {
        var result = await this.userMessageService.SaveBulk(userMessageList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("UserMessage/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] UserMessage userMessage, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.userMessageService.Seek(userMessage, this.UserCredit, pageNumber);

        return result.ToActionResult<UserMessage>();
    }

    [HttpGet]
    [Route("UserMessage/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.userMessageService.SeekByValue(seekValue, UserMessage.Informer);

        return result.ToActionResult<UserMessage>();
    }

    [HttpDelete]
    [Route("UserMessage/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] UserMessage userMessage)
    {
        var result = await this.userMessageService.Delete(userMessage, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
