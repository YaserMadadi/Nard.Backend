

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

public static class Placement_Action
{
	
    public static async Task<DataResult<Placement>> SaveAttached(this Placement placement, UserCredit userCredit)
    {
        var permissionType = placement.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(placement.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Placement>(-1, "You don't have Save Permission for ''Placement''", placement);

        return await placement.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Placement>> SaveAttached(this Placement placement, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IPlacementService placementService = new PlacementService();

        var result = await placementService.Save(placement, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Placement>(placement);

        transaction.Commit();

        result = await placementService.RetrieveById(result.Id, Placement.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Placement>> SaveCollection(this List<Placement> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Placement> result = new SuccessfulDataResult<Placement>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
