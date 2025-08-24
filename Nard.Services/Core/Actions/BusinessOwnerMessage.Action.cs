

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

public static class BusinessOwnerMessage_Action
{
	
    public static async Task<DataResult<BusinessOwnerMessage>> SaveAttached(this BusinessOwnerMessage businessOwnerMessage, UserCredit userCredit)
    {
        var permissionType = businessOwnerMessage.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessOwnerMessage.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessOwnerMessage>(-1, "You don't have Save Permission for ''BusinessOwnerMessage''", businessOwnerMessage);

        return await businessOwnerMessage.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessOwnerMessage>> SaveAttached(this BusinessOwnerMessage businessOwnerMessage, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessOwnerMessageService businessOwnerMessageService = new BusinessOwnerMessageService();

        var result = await businessOwnerMessageService.Save(businessOwnerMessage, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessOwnerMessage>(businessOwnerMessage);

        transaction.Commit();

        result = await businessOwnerMessageService.RetrieveById(result.Id, BusinessOwnerMessage.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessOwnerMessage>> SaveCollection(this List<BusinessOwnerMessage> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessOwnerMessage> result = new SuccessfulDataResult<BusinessOwnerMessage>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
