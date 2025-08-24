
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
public class TestimonialController : BaseController
{
    public TestimonialController(ITestimonialService testimonialService)
    {
        this.testimonialService = testimonialService;
    }

    private ITestimonialService testimonialService { get; set; }

    [HttpGet]
    [Route("Testimonial/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.testimonialService.RetrieveById(id, Testimonial.Informer, this.UserCredit);

        return result.ToActionResult<Testimonial>();
    }

    [HttpGet]
    [Route("Testimonial/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.testimonialService.RetrieveAll(Testimonial.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Testimonial>();
    }
            

    
    [HttpPost]
    [Route("Testimonial/Save")]
    public async Task<IActionResult> Save([FromBody] Testimonial testimonial)
    {
        var result = await this.testimonialService.Save(testimonial, this.UserCredit);

        return result.ToActionResult<Testimonial>();
    }

    
    [HttpPost]
    [Route("Testimonial/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Testimonial testimonial)
    {
        var result = await this.testimonialService.SaveAttached(testimonial, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Testimonial/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Testimonial> testimonialList)
    {
        var result = await this.testimonialService.SaveBulk(testimonialList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Testimonial/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Testimonial testimonial, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.testimonialService.Seek(testimonial, this.UserCredit, pageNumber);

        return result.ToActionResult<Testimonial>();
    }

    [HttpGet]
    [Route("Testimonial/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.testimonialService.SeekByValue(seekValue, Testimonial.Informer);

        return result.ToActionResult<Testimonial>();
    }

    [HttpDelete]
    [Route("Testimonial/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Testimonial testimonial)
    {
        var result = await this.testimonialService.Delete(testimonial, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
