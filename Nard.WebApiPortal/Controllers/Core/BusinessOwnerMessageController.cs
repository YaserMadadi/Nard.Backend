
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
public class BusinessOwnerMessageController : BaseController
{
    public BusinessOwnerMessageController(IBusinessOwnerMessageService businessOwnerMessageService)
    {
        this.businessOwnerMessageService = businessOwnerMessageService;
    }

    private IBusinessOwnerMessageService businessOwnerMessageService { get; set; }

    [HttpGet]
    [Route("BusinessOwnerMessage/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessOwnerMessageService.RetrieveById(id, BusinessOwnerMessage.Informer, this.UserCredit);

        return result.ToActionResult<BusinessOwnerMessage>();
    }

    [HttpGet]
    [Route("BusinessOwnerMessage/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessOwnerMessageService.RetrieveAll(BusinessOwnerMessage.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessOwnerMessage>();
    }
            

    
    [HttpPost]
    [Route("BusinessOwnerMessage/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessOwnerMessage businessOwnerMessage)
    {
        var result = await this.businessOwnerMessageService.Save(businessOwnerMessage, this.UserCredit);

        return result.ToActionResult<BusinessOwnerMessage>();
    }

    
    [HttpPost]
    [Route("BusinessOwnerMessage/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessOwnerMessage businessOwnerMessage)
    {
        var result = await this.businessOwnerMessageService.SaveAttached(businessOwnerMessage, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessOwnerMessage/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessOwnerMessage> businessOwnerMessageList)
    {
        var result = await this.businessOwnerMessageService.SaveBulk(businessOwnerMessageList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessOwnerMessage/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessOwnerMessage businessOwnerMessage, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessOwnerMessageService.Seek(businessOwnerMessage, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessOwnerMessage>();
    }

    [HttpGet]
    [Route("BusinessOwnerMessage/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessOwnerMessageService.SeekByValue(seekValue, BusinessOwnerMessage.Informer);

        return result.ToActionResult<BusinessOwnerMessage>();
    }

    [HttpDelete]
    [Route("BusinessOwnerMessage/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessOwnerMessage businessOwnerMessage)
    {
        var result = await this.businessOwnerMessageService.Delete(businessOwnerMessage, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
