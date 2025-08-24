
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
public class MessageTypeController : BaseController
{
    public MessageTypeController(IMessageTypeService messageTypeService)
    {
        this.messageTypeService = messageTypeService;
    }

    private IMessageTypeService messageTypeService { get; set; }

    [HttpGet]
    [Route("MessageType/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.messageTypeService.RetrieveById(id, MessageType.Informer, this.UserCredit);

        return result.ToActionResult<MessageType>();
    }

    [HttpGet]
    [Route("MessageType/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.messageTypeService.RetrieveAll(MessageType.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<MessageType>();
    }
            

    
    [HttpPost]
    [Route("MessageType/Save")]
    public async Task<IActionResult> Save([FromBody] MessageType messageType)
    {
        var result = await this.messageTypeService.Save(messageType, this.UserCredit);

        return result.ToActionResult<MessageType>();
    }

    
    [HttpPost]
    [Route("MessageType/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] MessageType messageType)
    {
        var result = await this.messageTypeService.SaveAttached(messageType, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("MessageType/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<MessageType> messageTypeList)
    {
        var result = await this.messageTypeService.SaveBulk(messageTypeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("MessageType/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] MessageType messageType, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.messageTypeService.Seek(messageType, this.UserCredit, pageNumber);

        return result.ToActionResult<MessageType>();
    }

    [HttpGet]
    [Route("MessageType/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.messageTypeService.SeekByValue(seekValue, MessageType.Informer);

        return result.ToActionResult<MessageType>();
    }

    [HttpDelete]
    [Route("MessageType/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] MessageType messageType)
    {
        var result = await this.messageTypeService.Delete(messageType, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// MessageType.CollectionOfBusinessOwnerMessage
    [HttpPost]
    [Route("MessageType/{messageType_id:int}/BusinessOwnerMessage")]
    public IActionResult CollectionOfBusinessOwnerMessage([FromRoute(Name = "messageType_id")] int id, [FromBody] BusinessOwnerMessage businessOwnerMessage)
    {
        return this.messageTypeService.CollectionOfBusinessOwnerMessage(id, businessOwnerMessage, this.UserCredit).ToActionResult();
    }

		//// MessageType.CollectionOfUserMessage
    [HttpPost]
    [Route("MessageType/{messageType_id:int}/UserMessage")]
    public IActionResult CollectionOfUserMessage([FromRoute(Name = "messageType_id")] int id, [FromBody] UserMessage userMessage)
    {
        return this.messageTypeService.CollectionOfUserMessage(id, userMessage, this.UserCredit).ToActionResult();
    }
}
