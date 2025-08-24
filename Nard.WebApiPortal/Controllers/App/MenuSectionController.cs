
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.App.Abstract;
using Nard.Entities.App;

namespace Nard.ApiServices.Controllers.App;

[Route("api/App")]
public class MenuSectionController : BaseController
{
    public MenuSectionController(IMenuSectionService menuSectionService)
    {
        this.menuSectionService = menuSectionService;
    }

    private IMenuSectionService menuSectionService { get; set; }

    [HttpGet]
    [Route("MenuSection/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.menuSectionService.RetrieveById(id, MenuSection.Informer, this.UserCredit);

        return result.ToActionResult<MenuSection>();
    }

    [HttpGet]
    [Route("MenuSection/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.menuSectionService.RetrieveAll(MenuSection.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<MenuSection>();
    }
            

    
    [HttpPost]
    [Route("MenuSection/Save")]
    public async Task<IActionResult> Save([FromBody] MenuSection menuSection)
    {
        var result = await this.menuSectionService.Save(menuSection, this.UserCredit);

        return result.ToActionResult<MenuSection>();
    }

    
    [HttpPost]
    [Route("MenuSection/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] MenuSection menuSection)
    {
        var result = await this.menuSectionService.SaveAttached(menuSection, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("MenuSection/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<MenuSection> menuSectionList)
    {
        var result = await this.menuSectionService.SaveBulk(menuSectionList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("MenuSection/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] MenuSection menuSection, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.menuSectionService.Seek(menuSection, this.UserCredit, pageNumber);

        return result.ToActionResult<MenuSection>();
    }

    [HttpGet]
    [Route("MenuSection/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.menuSectionService.SeekByValue(seekValue, MenuSection.Informer);

        return result.ToActionResult<MenuSection>();
    }

    [HttpDelete]
    [Route("MenuSection/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] MenuSection menuSection)
    {
        var result = await this.menuSectionService.Delete(menuSection, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// MenuSection.CollectionOfMenu
    [HttpPost]
    [Route("MenuSection/{menuSection_id:int}/Menu")]
    public IActionResult CollectionOfMenu([FromRoute(Name = "menuSection_id")] int id, [FromBody] Menu menu)
    {
        return this.menuSectionService.CollectionOfMenu(id, menu, this.UserCredit).ToActionResult();
    }
}
