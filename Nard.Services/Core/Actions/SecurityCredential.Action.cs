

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

public static class SecurityCredential_Action
{
	
    public static async Task<DataResult<SecurityCredential>> SaveAttached(this SecurityCredential securityCredential, UserCredit userCredit)
    {
        var permissionType = securityCredential.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(securityCredential.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<SecurityCredential>(-1, "You don't have Save Permission for ''SecurityCredential''", securityCredential);

        return await securityCredential.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<SecurityCredential>> SaveAttached(this SecurityCredential securityCredential, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        ISecurityCredentialService securityCredentialService = new SecurityCredentialService();

        var result = await securityCredentialService.Save(securityCredential, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<SecurityCredential>(securityCredential);

        transaction.Commit();

        result = await securityCredentialService.RetrieveById(result.Id, SecurityCredential.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<SecurityCredential>> SaveCollection(this List<SecurityCredential> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<SecurityCredential> result = new SuccessfulDataResult<SecurityCredential>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
