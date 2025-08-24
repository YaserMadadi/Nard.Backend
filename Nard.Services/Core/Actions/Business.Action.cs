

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

public static class Business_Action
{
	
    public static async Task<DataResult<Business>> SaveAttached(this Business business, UserCredit userCredit)
    {
        var permissionType = business.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(business.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Business>(-1, "You don't have Save Permission for ''Business''", business);

        return await business.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Business>> SaveAttached(this Business business, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessService businessService = new BusinessService();

        var result = await businessService.Save(business, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Business>(business);

        transaction.Commit();

        result = await businessService.RetrieveById(result.Id, Business.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Business>> SaveCollection(this List<Business> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Business> result = new SuccessfulDataResult<Business>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
