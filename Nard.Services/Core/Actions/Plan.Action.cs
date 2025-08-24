

using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.DataAccess;
using EssentialCore.Tools.Permission;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using Nard.Entities.Core;
using Nard.Services.Core.Abstract;


namespace Nard.Services.Core.Actions;

public static class Plan_Action
{
	
    public static async Task<DataResult<Plan>> SaveAttached(this Plan plan, UserCredit userCredit)
    {
        var permissionType = plan.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(plan.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Plan>(-1, "You don't have Save Permission for ''Plan''", plan);

        return await plan.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Plan>> SaveAttached(this Plan plan, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IPlanService planService = new PlanService();

        var result = await planService.Save(plan, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Plan>(plan);

        transaction.Commit();

        result = await planService.RetrieveById(result.Id, Plan.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Plan>> SaveCollection(this List<Plan> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Plan> result = new SuccessfulDataResult<Plan>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
