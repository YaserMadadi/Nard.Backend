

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

public static class Status_Action
{
	
    public static async Task<DataResult<Status>> SaveAttached(this Status status, UserCredit userCredit)
    {
        var permissionType = status.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(status.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Status>(-1, "You don't have Save Permission for ''Status''", status);

        return await status.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Status>> SaveAttached(this Status status, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IStatusService statusService = new StatusService();

        var result = await statusService.Save(status, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Status>(status);

        transaction.Commit();

        result = await statusService.RetrieveById(result.Id, Status.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Status>> SaveCollection(this List<Status> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Status> result = new SuccessfulDataResult<Status>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
