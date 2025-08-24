using EssentialCore.DataAccess;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Serializer;
using Microsoft.Data.SqlClient;
using Nard.Entities.App;
using Nard.Entities.Infra;
using Nard.Services.Infra;
using Nard.Services.PartialServices.Infra.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nard.Services.PartialServices.Infra;

public class HubMenuServiceExtended : HubMenuService, IHubMenuServiceExtended
{
	public async Task<DataResult<List<HubMenu>>> LoadAddMenu(string schema, string name)
	{
		var command = UserClass.CreateCommand($"[Kernel].[HubMenu.QuickAdd]",
													new SqlParameter("@Schema", schema),
													new SqlParameter("@Table", name));


		IDataResult<string> result = await command.ExecuteDataResult();

		var data = result.Data.Deserialize<List<HubMenu>>(JsonType.Collection);

		return data.ToListDataResult<HubMenu>();
	}
}
