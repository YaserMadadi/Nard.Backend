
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

public class PlanService : Service<Plan>, IPlanService
{
    public PlanService() : base()
    {
    }

    public override async Task<DataResult<Plan>> SaveAttached(Plan plan, UserCredit userCredit)
    {
        return await plan.SaveAttached(userCredit);
    }

    public DataResult<List<AdvertisementPlan>> CollectionOfAdvertisementPlan(int plan_Id, AdvertisementPlan advertisementPlan, UserCredit userCredit)
    {
        var procedureName = "[Core].[Plan.CollectionOfAdvertisementPlan]";

        return this.CollectionOf<AdvertisementPlan>(procedureName, 
                                                        new SqlParameter("@Id", plan_Id), 
                                                        new SqlParameter("@jsonValue", advertisementPlan.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
