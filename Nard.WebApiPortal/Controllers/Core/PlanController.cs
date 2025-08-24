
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
public class PlanController : BaseController
{
    public PlanController(IPlanService planService)
    {
        this.planService = planService;
    }

    private IPlanService planService { get; set; }

    [HttpGet]
    [Route("Plan/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.planService.RetrieveById(id, Plan.Informer, this.UserCredit);

        return result.ToActionResult<Plan>();
    }

    [HttpGet]
    [Route("Plan/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.planService.RetrieveAll(Plan.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Plan>();
    }
            

    
    [HttpPost]
    [Route("Plan/Save")]
    public async Task<IActionResult> Save([FromBody] Plan plan)
    {
        var result = await this.planService.Save(plan, this.UserCredit);

        return result.ToActionResult<Plan>();
    }

    
    [HttpPost]
    [Route("Plan/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Plan plan)
    {
        var result = await this.planService.SaveAttached(plan, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Plan/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Plan> planList)
    {
        var result = await this.planService.SaveBulk(planList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Plan/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Plan plan, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.planService.Seek(plan, this.UserCredit, pageNumber);

        return result.ToActionResult<Plan>();
    }

    [HttpGet]
    [Route("Plan/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.planService.SeekByValue(seekValue, Plan.Informer);

        return result.ToActionResult<Plan>();
    }

    [HttpDelete]
    [Route("Plan/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Plan plan)
    {
        var result = await this.planService.Delete(plan, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Plan.CollectionOfAdvertisementPlan
    [HttpPost]
    [Route("Plan/{plan_id:int}/AdvertisementPlan")]
    public IActionResult CollectionOfAdvertisementPlan([FromRoute(Name = "plan_id")] int id, [FromBody] AdvertisementPlan advertisementPlan)
    {
        return this.planService.CollectionOfAdvertisementPlan(id, advertisementPlan, this.UserCredit).ToActionResult();
    }
}
