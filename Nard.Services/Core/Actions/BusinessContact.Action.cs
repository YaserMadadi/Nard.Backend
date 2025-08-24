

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

public static class BusinessContact_Action
{
	
    public static async Task<DataResult<BusinessContact>> SaveAttached(this BusinessContact businessContact, UserCredit userCredit)
    {
        var permissionType = businessContact.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessContact.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessContact>(-1, "You don't have Save Permission for ''BusinessContact''", businessContact);

        return await businessContact.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessContact>> SaveAttached(this BusinessContact businessContact, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessContactService businessContactService = new BusinessContactService();

        var result = await businessContactService.Save(businessContact, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessContact>(businessContact);

        transaction.Commit();

        result = await businessContactService.RetrieveById(result.Id, BusinessContact.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessContact>> SaveCollection(this List<BusinessContact> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessContact> result = new SuccessfulDataResult<BusinessContact>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
