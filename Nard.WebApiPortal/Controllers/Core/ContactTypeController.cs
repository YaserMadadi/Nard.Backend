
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
public class ContactTypeController : BaseController
{
    public ContactTypeController(IContactTypeService contactTypeService)
    {
        this.contactTypeService = contactTypeService;
    }

    private IContactTypeService contactTypeService { get; set; }

    [HttpGet]
    [Route("ContactType/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.contactTypeService.RetrieveById(id, ContactType.Informer, this.UserCredit);

        return result.ToActionResult<ContactType>();
    }

    [HttpGet]
    [Route("ContactType/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.contactTypeService.RetrieveAll(ContactType.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<ContactType>();
    }
            

    
    [HttpPost]
    [Route("ContactType/Save")]
    public async Task<IActionResult> Save([FromBody] ContactType contactType)
    {
        var result = await this.contactTypeService.Save(contactType, this.UserCredit);

        return result.ToActionResult<ContactType>();
    }

    
    [HttpPost]
    [Route("ContactType/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] ContactType contactType)
    {
        var result = await this.contactTypeService.SaveAttached(contactType, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("ContactType/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<ContactType> contactTypeList)
    {
        var result = await this.contactTypeService.SaveBulk(contactTypeList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("ContactType/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] ContactType contactType, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.contactTypeService.Seek(contactType, this.UserCredit, pageNumber);

        return result.ToActionResult<ContactType>();
    }

    [HttpGet]
    [Route("ContactType/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.contactTypeService.SeekByValue(seekValue, ContactType.Informer);

        return result.ToActionResult<ContactType>();
    }

    [HttpDelete]
    [Route("ContactType/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] ContactType contactType)
    {
        var result = await this.contactTypeService.Delete(contactType, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// ContactType.CollectionOfBusinessContact
    [HttpPost]
    [Route("ContactType/{contactType_id:int}/BusinessContact")]
    public IActionResult CollectionOfBusinessContact([FromRoute(Name = "contactType_id")] int id, [FromBody] BusinessContact businessContact)
    {
        return this.contactTypeService.CollectionOfBusinessContact(id, businessContact, this.UserCredit).ToActionResult();
    }
}
