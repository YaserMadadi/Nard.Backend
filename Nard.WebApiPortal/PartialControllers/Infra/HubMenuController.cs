using EssentialCore.Controllers;
using Microsoft.AspNetCore.Mvc;
using Nard.Entities.Infra;
using Nard.Services.PartialServices.Infra;
using Nard.Services.PartialServices.Infra.Abstract;
using EssentialCore.Tools.Result;

namespace Nard.WebApiPortal.PartialControllers.Infra;

[Route("api/Infra")]
public class HubMenuController : BaseController
{
	public HubMenuController(IHubMenuServiceExtended hubMenuService)
	{
		this.HubMenuService = hubMenuService;
	}

	private IHubMenuServiceExtended HubMenuService { get; set; }

	[HttpGet]
	[Route("HubMenu/LoadAddMenu")]
	public async Task<IActionResult> RetrieveById(string schema, string name)
	{
		var result = await this.HubMenuService.LoadAddMenu(schema,name);

		return result.ToActionResult<HubMenu>();
	}
}
