
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.Infra.Abstract;
using Nard.Entities.Infra;

namespace Nard.ApiServices.Controllers.Infra;

[Route("api/Infra")]
public class HubMenuController : BaseController
{
    public HubMenuController(IHubMenuService hubMenuService)
    {
        this.hubMenuService = hubMenuService;
    }

    private IHubMenuService hubMenuService { get; set; }

    [HttpGet]
    [Route("HubMenu/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.hubMenuService.RetrieveById(id, HubMenu.Informer, this.UserCredit);

        return result.ToActionResult<HubMenu>();
    }

    [HttpGet]
    [Route("HubMenu/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.hubMenuService.RetrieveAll(HubMenu.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<HubMenu>();
    }
            

    
    [HttpPost]
    [Route("HubMenu/Save")]
    public async Task<IActionResult> Save([FromBody] HubMenu hubMenu)
    {
        var result = await this.hubMenuService.Save(hubMenu, this.UserCredit);

        return result.ToActionResult<HubMenu>();
    }

    
    [HttpPost]
    [Route("HubMenu/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] HubMenu hubMenu)
    {
        var result = await this.hubMenuService.SaveAttached(hubMenu, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("HubMenu/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<HubMenu> hubMenuList)
    {
        var result = await this.hubMenuService.SaveBulk(hubMenuList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("HubMenu/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] HubMenu hubMenu, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.hubMenuService.Seek(hubMenu, this.UserCredit, pageNumber);

        return result.ToActionResult<HubMenu>();
    }

    [HttpGet]
    [Route("HubMenu/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.hubMenuService.SeekByValue(seekValue, HubMenu.Informer);

        return result.ToActionResult<HubMenu>();
    }

    [HttpDelete]
    [Route("HubMenu/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] HubMenu hubMenu)
    {
        var result = await this.hubMenuService.Delete(hubMenu, id, this.UserCredit);

        return result.ToActionResult();
    }

    
}
