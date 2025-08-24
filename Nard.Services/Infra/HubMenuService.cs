
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Infra;
using Nard.Services.Infra.Actions;
using Nard.Services.Infra.Abstract;

namespace Nard.Services.Infra;

public class HubMenuService : Service<HubMenu>, IHubMenuService
{
    public HubMenuService() : base()
    {
    }

    public override async Task<DataResult<HubMenu>> SaveAttached(HubMenu hubMenu, UserCredit userCredit)
    {
        return await hubMenu.SaveAttached(userCredit);
    }

    
}
