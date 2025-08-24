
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
public class PlacementController : BaseController
{
    public PlacementController(IPlacementService placementService)
    {
        this.placementService = placementService;
    }

    private IPlacementService placementService { get; set; }

    [HttpGet]
    [Route("Placement/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.placementService.RetrieveById(id, Placement.Informer, this.UserCredit);

        return result.ToActionResult<Placement>();
    }

    [HttpGet]
    [Route("Placement/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.placementService.RetrieveAll(Placement.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Placement>();
    }
            

    
    [HttpPost]
    [Route("Placement/Save")]
    public async Task<IActionResult> Save([FromBody] Placement placement)
    {
        var result = await this.placementService.Save(placement, this.UserCredit);

        return result.ToActionResult<Placement>();
    }

    
    [HttpPost]
    [Route("Placement/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Placement placement)
    {
        var result = await this.placementService.SaveAttached(placement, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Placement/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Placement> placementList)
    {
        var result = await this.placementService.SaveBulk(placementList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Placement/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Placement placement, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.placementService.Seek(placement, this.UserCredit, pageNumber);

        return result.ToActionResult<Placement>();
    }

    [HttpGet]
    [Route("Placement/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.placementService.SeekByValue(seekValue, Placement.Informer);

        return result.ToActionResult<Placement>();
    }

    [HttpDelete]
    [Route("Placement/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Placement placement)
    {
        var result = await this.placementService.Delete(placement, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Placement.CollectionOfPlan
    [HttpPost]
    [Route("Placement/{placement_id:int}/Plan")]
    public IActionResult CollectionOfPlan([FromRoute(Name = "placement_id")] int id, [FromBody] Plan plan)
    {
        return this.placementService.CollectionOfPlan(id, plan, this.UserCredit).ToActionResult();
    }
}
