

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

public static class StaffRoleSuspensionResolve_Action
{
	
    public static async Task<DataResult<StaffRoleSuspensionResolve>> SaveAttached(this StaffRoleSuspensionResolve staffRoleSuspensionResolve, UserCredit userCredit)
    {
        var permissionType = staffRoleSuspensionResolve.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(staffRoleSuspensionResolve.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<StaffRoleSuspensionResolve>(-1, "You don't have Save Permission for ''StaffRoleSuspensionResolve''", staffRoleSuspensionResolve);

        return await staffRoleSuspensionResolve.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<StaffRoleSuspensionResolve>> SaveAttached(this StaffRoleSuspensionResolve staffRoleSuspensionResolve, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IStaffRoleSuspensionResolveService staffRoleSuspensionResolveService = new StaffRoleSuspensionResolveService();

        var result = await staffRoleSuspensionResolveService.Save(staffRoleSuspensionResolve, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<StaffRoleSuspensionResolve>(staffRoleSuspensionResolve);

        transaction.Commit();

        result = await staffRoleSuspensionResolveService.RetrieveById(result.Id, StaffRoleSuspensionResolve.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<StaffRoleSuspensionResolve>> SaveCollection(this List<StaffRoleSuspensionResolve> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<StaffRoleSuspensionResolve> result = new SuccessfulDataResult<StaffRoleSuspensionResolve>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
