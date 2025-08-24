using EssentialCore.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nard.Entities.App;
using Nard.Services.App.Abstract;
using Nard.Services.PartialServices.App.Abstract;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;


namespace Nard.WebApiPortal.PartialControllers.App;


[Route("api/App")]
public class MenuSectionControllerPartial : BaseController
{
    private IMenuSectionServicePartial menuSectionServicePartial;

    public MenuSectionControllerPartial(IMenuSectionServicePartial menuSectionServicePartial)
    {
        this.menuSectionServicePartial = menuSectionServicePartial;
    }

    [HttpGet]
    [Route("MenuSection/LoadByUserType/{userType_id:int}")]
    public async Task<IActionResult> LoadMenuSectionByUserType(int userType_id, UserCredit userCredit)
    {
        var result = await this.menuSectionServicePartial.LoadMenuSectionByUserType(userType_id, userCredit);

        return result.ToActionResult<MenuSection>();
    }
}
