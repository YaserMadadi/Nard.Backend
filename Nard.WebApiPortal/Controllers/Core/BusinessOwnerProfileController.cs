
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.Core.Abstract;
using Nard.Entities.Core;
using Nard.Entities.Trade;

namespace Nard.ApiServices.Controllers.Core;

[Route("api/Core")]
public class BusinessOwnerProfileController : BaseController
{
    public BusinessOwnerProfileController(IBusinessOwnerProfileService businessOwnerProfileService)
    {
        this.businessOwnerProfileService = businessOwnerProfileService;
    }

    private IBusinessOwnerProfileService businessOwnerProfileService { get; set; }

    [HttpGet]
    [Route("BusinessOwnerProfile/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessOwnerProfileService.RetrieveById(id, BusinessOwnerProfile.Informer, this.UserCredit);

        return result.ToActionResult<BusinessOwnerProfile>();
    }

    [HttpGet]
    [Route("BusinessOwnerProfile/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessOwnerProfileService.RetrieveAll(BusinessOwnerProfile.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessOwnerProfile>();
    }
            

    
    [HttpPost]
    [Route("BusinessOwnerProfile/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessOwnerProfile businessOwnerProfile)
    {
        var result = await this.businessOwnerProfileService.Save(businessOwnerProfile, this.UserCredit);

        return result.ToActionResult<BusinessOwnerProfile>();
    }

    
    [HttpPost]
    [Route("BusinessOwnerProfile/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessOwnerProfile businessOwnerProfile)
    {
        var result = await this.businessOwnerProfileService.SaveAttached(businessOwnerProfile, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessOwnerProfile/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessOwnerProfile> businessOwnerProfileList)
    {
        var result = await this.businessOwnerProfileService.SaveBulk(businessOwnerProfileList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessOwnerProfile/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessOwnerProfile businessOwnerProfile, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessOwnerProfileService.Seek(businessOwnerProfile, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessOwnerProfile>();
    }

    [HttpGet]
    [Route("BusinessOwnerProfile/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessOwnerProfileService.SeekByValue(seekValue, BusinessOwnerProfile.Informer);

        return result.ToActionResult<BusinessOwnerProfile>();
    }

    [HttpDelete]
    [Route("BusinessOwnerProfile/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessOwnerProfile businessOwnerProfile)
    {
        var result = await this.businessOwnerProfileService.Delete(businessOwnerProfile, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// BusinessOwnerProfile.CollectionOfBusiness
    [HttpPost]
    [Route("BusinessOwnerProfile/{businessOwnerProfile_id:int}/Business")]
    public IActionResult CollectionOfBusiness([FromRoute(Name = "businessOwnerProfile_id")] int id, [FromBody] Business business)
    {
        return this.businessOwnerProfileService.CollectionOfBusiness(id, business, this.UserCredit).ToActionResult();
    }

		//// BusinessOwnerProfile.CollectionOfBusinessOwnerMessage
    [HttpPost]
    [Route("BusinessOwnerProfile/{businessOwnerProfile_id:int}/BusinessOwnerMessage")]
    public IActionResult CollectionOfBusinessOwnerMessage([FromRoute(Name = "businessOwnerProfile_id")] int id, [FromBody] BusinessOwnerMessage businessOwnerMessage)
    {
        return this.businessOwnerProfileService.CollectionOfBusinessOwnerMessage(id, businessOwnerMessage, this.UserCredit).ToActionResult();
    }

		//// BusinessOwnerProfile.CollectionOfBusinessVerificationCode
    [HttpPost]
    [Route("BusinessOwnerProfile/{businessOwnerProfile_id:int}/BusinessVerificationCode")]
    public IActionResult CollectionOfBusinessVerificationCode([FromRoute(Name = "businessOwnerProfile_id")] int id, [FromBody] BusinessVerificationCode businessVerificationCode)
    {
        return this.businessOwnerProfileService.CollectionOfBusinessVerificationCode(id, businessVerificationCode, this.UserCredit).ToActionResult();
    }

		//// BusinessOwnerProfile.CollectionOfDiscountCredit
    [HttpPost]
    [Route("BusinessOwnerProfile/{businessOwnerProfile_id:int}/DiscountCredit")]
    public IActionResult CollectionOfDiscountCredit([FromRoute(Name = "businessOwnerProfile_id")] int id, [FromBody] DiscountCredit discountCredit)
    {
        return this.businessOwnerProfileService.CollectionOfDiscountCredit(id, discountCredit, this.UserCredit).ToActionResult();
    }
}
