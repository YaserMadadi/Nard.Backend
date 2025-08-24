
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
public class BusinessContactController : BaseController
{
    public BusinessContactController(IBusinessContactService businessContactService)
    {
        this.businessContactService = businessContactService;
    }

    private IBusinessContactService businessContactService { get; set; }

    [HttpGet]
    [Route("BusinessContact/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessContactService.RetrieveById(id, BusinessContact.Informer, this.UserCredit);

        return result.ToActionResult<BusinessContact>();
    }

    [HttpGet]
    [Route("BusinessContact/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessContactService.RetrieveAll(BusinessContact.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessContact>();
    }
            

    
    [HttpPost]
    [Route("BusinessContact/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessContact businessContact)
    {
        var result = await this.businessContactService.Save(businessContact, this.UserCredit);

        return result.ToActionResult<BusinessContact>();
    }

    
    [HttpPost]
    [Route("BusinessContact/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessContact businessContact)
    {
        var result = await this.businessContactService.SaveAttached(businessContact, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessContact/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessContact> businessContactList)
    {
        var result = await this.businessContactService.SaveBulk(businessContactList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessContact/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessContact businessContact, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessContactService.Seek(businessContact, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessContact>();
    }

    [HttpGet]
    [Route("BusinessContact/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessContactService.SeekByValue(seekValue, BusinessContact.Informer);

        return result.ToActionResult<BusinessContact>();
    }

    [HttpDelete]
    [Route("BusinessContact/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessContact businessContact)
    {
        var result = await this.businessContactService.Delete(businessContact, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
