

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

public static class BusinessBranch_Action
{
	
    public static async Task<DataResult<BusinessBranch>> SaveAttached(this BusinessBranch businessBranch, UserCredit userCredit)
    {
        var permissionType = businessBranch.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessBranch.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessBranch>(-1, "You don't have Save Permission for ''BusinessBranch''", businessBranch);

        return await businessBranch.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessBranch>> SaveAttached(this BusinessBranch businessBranch, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessBranchService businessBranchService = new BusinessBranchService();

        var result = await businessBranchService.Save(businessBranch, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessBranch>(businessBranch);

        transaction.Commit();

        result = await businessBranchService.RetrieveById(result.Id, BusinessBranch.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessBranch>> SaveCollection(this List<BusinessBranch> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessBranch> result = new SuccessfulDataResult<BusinessBranch>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
