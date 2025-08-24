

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

public static class ContactType_Action
{
	
    public static async Task<DataResult<ContactType>> SaveAttached(this ContactType contactType, UserCredit userCredit)
    {
        var permissionType = contactType.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(contactType.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<ContactType>(-1, "You don't have Save Permission for ''ContactType''", contactType);

        return await contactType.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<ContactType>> SaveAttached(this ContactType contactType, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IContactTypeService contactTypeService = new ContactTypeService();

        var result = await contactTypeService.Save(contactType, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<ContactType>(contactType);

        transaction.Commit();

        result = await contactTypeService.RetrieveById(result.Id, ContactType.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<ContactType>> SaveCollection(this List<ContactType> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<ContactType> result = new SuccessfulDataResult<ContactType>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
