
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
public class BusinessReviewController : BaseController
{
    public BusinessReviewController(IBusinessReviewService businessReviewService)
    {
        this.businessReviewService = businessReviewService;
    }

    private IBusinessReviewService businessReviewService { get; set; }

    [HttpGet]
    [Route("BusinessReview/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.businessReviewService.RetrieveById(id, BusinessReview.Informer, this.UserCredit);

        return result.ToActionResult<BusinessReview>();
    }

    [HttpGet]
    [Route("BusinessReview/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.businessReviewService.RetrieveAll(BusinessReview.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<BusinessReview>();
    }
            

    
    [HttpPost]
    [Route("BusinessReview/Save")]
    public async Task<IActionResult> Save([FromBody] BusinessReview businessReview)
    {
        var result = await this.businessReviewService.Save(businessReview, this.UserCredit);

        return result.ToActionResult<BusinessReview>();
    }

    
    [HttpPost]
    [Route("BusinessReview/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] BusinessReview businessReview)
    {
        var result = await this.businessReviewService.SaveAttached(businessReview, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("BusinessReview/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<BusinessReview> businessReviewList)
    {
        var result = await this.businessReviewService.SaveBulk(businessReviewList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("BusinessReview/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] BusinessReview businessReview, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.businessReviewService.Seek(businessReview, this.UserCredit, pageNumber);

        return result.ToActionResult<BusinessReview>();
    }

    [HttpGet]
    [Route("BusinessReview/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.businessReviewService.SeekByValue(seekValue, BusinessReview.Informer);

        return result.ToActionResult<BusinessReview>();
    }

    [HttpDelete]
    [Route("BusinessReview/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] BusinessReview businessReview)
    {
        var result = await this.businessReviewService.Delete(businessReview, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
