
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
public class IndustryController : BaseController
{
    public IndustryController(IIndustryService industryService)
    {
        this.industryService = industryService;
    }

    private IIndustryService industryService { get; set; }

    [HttpGet]
    [Route("Industry/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.industryService.RetrieveById(id, Industry.Informer, this.UserCredit);

        return result.ToActionResult<Industry>();
    }

    [HttpGet]
    [Route("Industry/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.industryService.RetrieveAll(Industry.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Industry>();
    }
            

    
    [HttpPost]
    [Route("Industry/Save")]
    public async Task<IActionResult> Save([FromBody] Industry industry)
    {
        var result = await this.industryService.Save(industry, this.UserCredit);

        return result.ToActionResult<Industry>();
    }

    
    [HttpPost]
    [Route("Industry/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Industry industry)
    {
        var result = await this.industryService.SaveAttached(industry, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Industry/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Industry> industryList)
    {
        var result = await this.industryService.SaveBulk(industryList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Industry/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Industry industry, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.industryService.Seek(industry, this.UserCredit, pageNumber);

        return result.ToActionResult<Industry>();
    }

    [HttpGet]
    [Route("Industry/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.industryService.SeekByValue(seekValue, Industry.Informer);

        return result.ToActionResult<Industry>();
    }

    [HttpDelete]
    [Route("Industry/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Industry industry)
    {
        var result = await this.industryService.Delete(industry, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Industry.CollectionOfBusiness
    [HttpPost]
    [Route("Industry/{industry_id:int}/Business")]
    public IActionResult CollectionOfBusiness([FromRoute(Name = "industry_id")] int id, [FromBody] Business business)
    {
        return this.industryService.CollectionOfBusiness(id, business, this.UserCredit).ToActionResult();
    }

		//// Industry.CollectionOfTestimonial
    [HttpPost]
    [Route("Industry/{industry_id:int}/Testimonial")]
    public IActionResult CollectionOfTestimonial([FromRoute(Name = "industry_id")] int id, [FromBody] Testimonial testimonial)
    {
        return this.industryService.CollectionOfTestimonial(id, testimonial, this.UserCredit).ToActionResult();
    }
}
