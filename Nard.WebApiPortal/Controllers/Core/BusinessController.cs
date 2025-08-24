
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
public class BusinessController : BaseController
{
    public BusinessController(IBusinessService businessService)
    {
        this.businessService = businessService;
    }

    private IBusinessService businessService { get; set; }

    [HttpGet]
    [Route("Business/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessService.RetrieveById(id, Business.Informer, this.UserCredit);

        return result.ToActionResult<Business>();
    }

    [HttpGet]
    [Route("Business/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessService.RetrieveAll(Business.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Business>();
    }
            

    
    [HttpPost]
    [Route("Business/Save")]
    public async Task<IActionResult> Save([FromBody] Business business)
    {
        var result = await this.businessService.Save(business, this.UserCredit);

        return result.ToActionResult<Business>();
    }

    
    [HttpPost]
    [Route("Business/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Business business)
    {
        var result = await this.businessService.SaveAttached(business, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Business/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Business> businessList)
    {
        var result = await this.businessService.SaveBulk(businessList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Business/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Business business, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessService.Seek(business, this.UserCredit, pageNumber);

        return result.ToActionResult<Business>();
    }

    [HttpGet]
    [Route("Business/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessService.SeekByValue(seekValue, Business.Informer);

        return result.ToActionResult<Business>();
    }

    [HttpDelete]
    [Route("Business/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Business business)
    {
        var result = await this.businessService.Delete(business, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Business.CollectionOfAdvertisement
    [HttpPost]
    [Route("Business/{business_id:int}/Advertisement")]
    public IActionResult CollectionOfAdvertisement([FromRoute(Name = "business_id")] int id, [FromBody] Advertisement advertisement)
    {
        return this.businessService.CollectionOfAdvertisement(id, advertisement, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfBusinessActiveTime
    [HttpPost]
    [Route("Business/{business_id:int}/BusinessActiveTime")]
    public IActionResult CollectionOfBusinessActiveTime([FromRoute(Name = "business_id")] int id, [FromBody] BusinessActiveTime businessActiveTime)
    {
        return this.businessService.CollectionOfBusinessActiveTime(id, businessActiveTime, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfBusinessBranch
    [HttpPost]
    [Route("Business/{business_id:int}/BusinessBranch")]
    public IActionResult CollectionOfBusinessBranch([FromRoute(Name = "business_id")] int id, [FromBody] BusinessBranch businessBranch)
    {
        return this.businessService.CollectionOfBusinessBranch(id, businessBranch, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfBusinessContact
    [HttpPost]
    [Route("Business/{business_id:int}/BusinessContact")]
    public IActionResult CollectionOfBusinessContact([FromRoute(Name = "business_id")] int id, [FromBody] BusinessContact businessContact)
    {
        return this.businessService.CollectionOfBusinessContact(id, businessContact, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfBusinessImage
    [HttpPost]
    [Route("Business/{business_id:int}/BusinessImage")]
    public IActionResult CollectionOfBusinessImage([FromRoute(Name = "business_id")] int id, [FromBody] BusinessImage businessImage)
    {
        return this.businessService.CollectionOfBusinessImage(id, businessImage, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfBusinessKeyword
    [HttpPost]
    [Route("Business/{business_id:int}/BusinessKeyword")]
    public IActionResult CollectionOfBusinessKeyword([FromRoute(Name = "business_id")] int id, [FromBody] BusinessKeyword businessKeyword)
    {
        return this.businessService.CollectionOfBusinessKeyword(id, businessKeyword, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfBusinessReview
    [HttpPost]
    [Route("Business/{business_id:int}/BusinessReview")]
    public IActionResult CollectionOfBusinessReview([FromRoute(Name = "business_id")] int id, [FromBody] BusinessReview businessReview)
    {
        return this.businessService.CollectionOfBusinessReview(id, businessReview, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfBusinessView
    [HttpPost]
    [Route("Business/{business_id:int}/BusinessView")]
    public IActionResult CollectionOfBusinessView([FromRoute(Name = "business_id")] int id, [FromBody] BusinessView businessView)
    {
        return this.businessService.CollectionOfBusinessView(id, businessView, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfDailyViewReport
    [HttpPost]
    [Route("Business/{business_id:int}/DailyViewReport")]
    public IActionResult CollectionOfDailyViewReport([FromRoute(Name = "business_id")] int id, [FromBody] DailyViewReport dailyViewReport)
    {
        return this.businessService.CollectionOfDailyViewReport(id, dailyViewReport, this.UserCredit).ToActionResult();
    }

		//// Business.CollectionOfTestimonial
    [HttpPost]
    [Route("Business/{business_id:int}/Testimonial")]
    public IActionResult CollectionOfTestimonial([FromRoute(Name = "business_id")] int id, [FromBody] Testimonial testimonial)
    {
        return this.businessService.CollectionOfTestimonial(id, testimonial, this.UserCredit).ToActionResult();
    }
}
