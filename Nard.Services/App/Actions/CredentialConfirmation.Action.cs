

using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.DataAccess;
using EssentialCore.Tools.Permission;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using Nard.Entities.App;
using Nard.Services.App.Abstract;


namespace Nard.Services.App.Actions;

public static class CredentialConfirmation_Action
{
	
    public static async Task<DataResult<CredentialConfirmation>> SaveAttached(this CredentialConfirmation credentialConfirmation, UserCredit userCredit)
    {
        var permissionType = credentialConfirmation.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(credentialConfirmation.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<CredentialConfirmation>(-1, "You don't have Save Permission for ''CredentialConfirmation''", credentialConfirmation);

        return await credentialConfirmation.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<CredentialConfirmation>> SaveAttached(this CredentialConfirmation credentialConfirmation, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        ICredentialConfirmationService credentialConfirmationService = new CredentialConfirmationService();

        var result = await credentialConfirmationService.Save(credentialConfirmation, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<CredentialConfirmation>(credentialConfirmation);

        transaction.Commit();

        result = await credentialConfirmationService.RetrieveById(result.Id, CredentialConfirmation.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<CredentialConfirmation>> SaveCollection(this List<CredentialConfirmation> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<CredentialConfirmation> result = new SuccessfulDataResult<CredentialConfirmation>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
