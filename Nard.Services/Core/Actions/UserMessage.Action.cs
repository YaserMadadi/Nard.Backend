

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

public static class UserMessage_Action
{
	
    public static async Task<DataResult<UserMessage>> SaveAttached(this UserMessage userMessage, UserCredit userCredit)
    {
        var permissionType = userMessage.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(userMessage.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<UserMessage>(-1, "You don't have Save Permission for ''UserMessage''", userMessage);

        return await userMessage.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<UserMessage>> SaveAttached(this UserMessage userMessage, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IUserMessageService userMessageService = new UserMessageService();

        var result = await userMessageService.Save(userMessage, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<UserMessage>(userMessage);

        transaction.Commit();

        result = await userMessageService.RetrieveById(result.Id, UserMessage.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<UserMessage>> SaveCollection(this List<UserMessage> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<UserMessage> result = new SuccessfulDataResult<UserMessage>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
