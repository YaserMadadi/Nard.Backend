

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

public static class Duration_Action
{
	
    public static async Task<DataResult<Duration>> SaveAttached(this Duration duration, UserCredit userCredit)
    {
        var permissionType = duration.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(duration.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Duration>(-1, "You don't have Save Permission for ''Duration''", duration);

        return await duration.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Duration>> SaveAttached(this Duration duration, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IDurationService durationService = new DurationService();

        var result = await durationService.Save(duration, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Duration>(duration);

        transaction.Commit();

        result = await durationService.RetrieveById(result.Id, Duration.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Duration>> SaveCollection(this List<Duration> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Duration> result = new SuccessfulDataResult<Duration>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
