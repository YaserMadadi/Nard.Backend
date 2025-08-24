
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

public class DurationService : Service<Duration>, IDurationService
{
    public DurationService() : base()
    {
    }

    public override async Task<DataResult<Duration>> SaveAttached(Duration duration, UserCredit userCredit)
    {
        return await duration.SaveAttached(userCredit);
    }

    public DataResult<List<Plan>> CollectionOfPlan(int duration_Id, Plan plan, UserCredit userCredit)
    {
        var procedureName = "[Core].[Duration.CollectionOfPlan]";

        return this.CollectionOf<Plan>(procedureName, 
                                                        new SqlParameter("@Id", duration_Id), 
                                                        new SqlParameter("@jsonValue", plan.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
