
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Core;
using Nard.Services.Core.Actions;
using Nard.Services.Core.Abstract;

namespace Nard.Services.Core;

public class PlacementService : Service<Placement>, IPlacementService
{
    public PlacementService() : base()
    {
    }

    public override async Task<DataResult<Placement>> SaveAttached(Placement placement, UserCredit userCredit)
    {
        return await placement.SaveAttached(userCredit);
    }

    public DataResult<List<Plan>> CollectionOfPlan(int placement_Id, Plan plan, UserCredit userCredit)
    {
        var procedureName = "[Core].[Placement.CollectionOfPlan]";

        return this.CollectionOf<Plan>(procedureName, 
                                                        new SqlParameter("@Id", placement_Id), 
                                                        new SqlParameter("@jsonValue", plan.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
