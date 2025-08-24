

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

public static class UserVerificationCode_Action
{
	
    public static async Task<DataResult<UserVerificationCode>> SaveAttached(this UserVerificationCode userVerificationCode, UserCredit userCredit)
    {
        var permissionType = userVerificationCode.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(userVerificationCode.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<UserVerificationCode>(-1, "You don't have Save Permission for ''UserVerificationCode''", userVerificationCode);

        return await userVerificationCode.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<UserVerificationCode>> SaveAttached(this UserVerificationCode userVerificationCode, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IUserVerificationCodeService userVerificationCodeService = new UserVerificationCodeService();

        var result = await userVerificationCodeService.Save(userVerificationCode, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<UserVerificationCode>(userVerificationCode);

        transaction.Commit();

        result = await userVerificationCodeService.RetrieveById(result.Id, UserVerificationCode.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<UserVerificationCode>> SaveCollection(this List<UserVerificationCode> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<UserVerificationCode> result = new SuccessfulDataResult<UserVerificationCode>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
