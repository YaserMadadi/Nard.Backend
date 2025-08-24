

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

public static class VerificationType_Action
{
	
    public static async Task<DataResult<VerificationType>> SaveAttached(this VerificationType verificationType, UserCredit userCredit)
    {
        var permissionType = verificationType.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(verificationType.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<VerificationType>(-1, "You don't have Save Permission for ''VerificationType''", verificationType);

        return await verificationType.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<VerificationType>> SaveAttached(this VerificationType verificationType, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IVerificationTypeService verificationTypeService = new VerificationTypeService();

        var result = await verificationTypeService.Save(verificationType, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<VerificationType>(verificationType);

        transaction.Commit();

        result = await verificationTypeService.RetrieveById(result.Id, VerificationType.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<VerificationType>> SaveCollection(this List<VerificationType> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<VerificationType> result = new SuccessfulDataResult<VerificationType>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
