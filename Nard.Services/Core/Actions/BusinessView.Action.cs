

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

public static class BusinessView_Action
{
	
    public static async Task<DataResult<BusinessView>> SaveAttached(this BusinessView businessView, UserCredit userCredit)
    {
        var permissionType = businessView.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessView.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessView>(-1, "You don't have Save Permission for ''BusinessView''", businessView);

        return await businessView.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessView>> SaveAttached(this BusinessView businessView, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessViewService businessViewService = new BusinessViewService();

        var result = await businessViewService.Save(businessView, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessView>(businessView);

        transaction.Commit();

        result = await businessViewService.RetrieveById(result.Id, BusinessView.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessView>> SaveCollection(this List<BusinessView> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessView> result = new SuccessfulDataResult<BusinessView>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
