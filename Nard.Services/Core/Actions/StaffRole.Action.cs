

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

public static class StaffRole_Action
{
	
    public static async Task<DataResult<StaffRole>> SaveAttached(this StaffRole staffRole, UserCredit userCredit)
    {
        var permissionType = staffRole.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(staffRole.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<StaffRole>(-1, "You don't have Save Permission for ''StaffRole''", staffRole);

        return await staffRole.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<StaffRole>> SaveAttached(this StaffRole staffRole, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IStaffRoleService staffRoleService = new StaffRoleService();

        var result = await staffRoleService.Save(staffRole, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<StaffRole>(staffRole);

        transaction.Commit();

        result = await staffRoleService.RetrieveById(result.Id, StaffRole.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<StaffRole>> SaveCollection(this List<StaffRole> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<StaffRole> result = new SuccessfulDataResult<StaffRole>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
