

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

public static class BusinessActiveTime_Action
{
	
    public static async Task<DataResult<BusinessActiveTime>> SaveAttached(this BusinessActiveTime businessActiveTime, UserCredit userCredit)
    {
        var permissionType = businessActiveTime.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessActiveTime.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessActiveTime>(-1, "You don't have Save Permission for ''BusinessActiveTime''", businessActiveTime);

        return await businessActiveTime.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessActiveTime>> SaveAttached(this BusinessActiveTime businessActiveTime, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessActiveTimeService businessActiveTimeService = new BusinessActiveTimeService();

        var result = await businessActiveTimeService.Save(businessActiveTime, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessActiveTime>(businessActiveTime);

        transaction.Commit();

        result = await businessActiveTimeService.RetrieveById(result.Id, BusinessActiveTime.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessActiveTime>> SaveCollection(this List<BusinessActiveTime> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessActiveTime> result = new SuccessfulDataResult<BusinessActiveTime>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
