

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

public static class StaffRoleSuspension_Action
{
	
    public static async Task<DataResult<StaffRoleSuspension>> SaveAttached(this StaffRoleSuspension staffRoleSuspension, UserCredit userCredit)
    {
        var permissionType = staffRoleSuspension.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(staffRoleSuspension.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<StaffRoleSuspension>(-1, "You don't have Save Permission for ''StaffRoleSuspension''", staffRoleSuspension);

        return await staffRoleSuspension.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<StaffRoleSuspension>> SaveAttached(this StaffRoleSuspension staffRoleSuspension, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IStaffRoleSuspensionService staffRoleSuspensionService = new StaffRoleSuspensionService();

        var result = await staffRoleSuspensionService.Save(staffRoleSuspension, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<StaffRoleSuspension>(staffRoleSuspension);

        transaction.Commit();

        result = await staffRoleSuspensionService.RetrieveById(result.Id, StaffRoleSuspension.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<StaffRoleSuspension>> SaveCollection(this List<StaffRoleSuspension> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<StaffRoleSuspension> result = new SuccessfulDataResult<StaffRoleSuspension>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
