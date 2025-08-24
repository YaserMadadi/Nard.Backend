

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

public static class BusinessVerificationCode_Action
{
	
    public static async Task<DataResult<BusinessVerificationCode>> SaveAttached(this BusinessVerificationCode businessVerificationCode, UserCredit userCredit)
    {
        var permissionType = businessVerificationCode.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessVerificationCode.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessVerificationCode>(-1, "You don't have Save Permission for ''BusinessVerificationCode''", businessVerificationCode);

        return await businessVerificationCode.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessVerificationCode>> SaveAttached(this BusinessVerificationCode businessVerificationCode, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessVerificationCodeService businessVerificationCodeService = new BusinessVerificationCodeService();

        var result = await businessVerificationCodeService.Save(businessVerificationCode, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessVerificationCode>(businessVerificationCode);

        transaction.Commit();

        result = await businessVerificationCodeService.RetrieveById(result.Id, BusinessVerificationCode.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessVerificationCode>> SaveCollection(this List<BusinessVerificationCode> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessVerificationCode> result = new SuccessfulDataResult<BusinessVerificationCode>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
