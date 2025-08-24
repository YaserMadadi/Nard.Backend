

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

public static class UserProfile_Action
{
	
    public static async Task<DataResult<UserProfile>> SaveAttached(this UserProfile userProfile, UserCredit userCredit)
    {
        var permissionType = userProfile.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(userProfile.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<UserProfile>(-1, "You don't have Save Permission for ''UserProfile''", userProfile);

        return await userProfile.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<UserProfile>> SaveAttached(this UserProfile userProfile, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IUserProfileService userProfileService = new UserProfileService();

        var result = await userProfileService.Save(userProfile, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<UserProfile>(userProfile);

        transaction.Commit();

        result = await userProfileService.RetrieveById(result.Id, UserProfile.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<UserProfile>> SaveCollection(this List<UserProfile> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<UserProfile> result = new SuccessfulDataResult<UserProfile>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
