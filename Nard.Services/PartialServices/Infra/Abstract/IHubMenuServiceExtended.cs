using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.App;
using Nard.Entities.Infra;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nard.Services.PartialServices.Infra.Abstract;
public interface IHubMenuServiceExtended
{
	public Task<DataResult<List<HubMenu>>> LoadAddMenu(string schema, string name);

}
