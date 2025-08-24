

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
using Nard.Services.Trade.Actions;
using Nard.Entities.Trade;


namespace Nard.Services.Core.Actions;

public static class BusinessOwnerProfile_Action
{
	
    public static async Task<DataResult<BusinessOwnerProfile>> SaveAttached(this BusinessOwnerProfile businessOwnerProfile, UserCredit userCredit)
    {
        var permissionType = businessOwnerProfile.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessOwnerProfile.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessOwnerProfile>(-1, "You don't have Save Permission for ''BusinessOwnerProfile''", businessOwnerProfile);

        return await businessOwnerProfile.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessOwnerProfile>> SaveAttached(this BusinessOwnerProfile businessOwnerProfile, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessOwnerProfileService businessOwnerProfileService = new BusinessOwnerProfileService();

        var result = await businessOwnerProfileService.Save(businessOwnerProfile, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<BusinessOwnerProfile>(businessOwnerProfile);

        transaction.Commit();

        result = await businessOwnerProfileService.RetrieveById(result.Id, BusinessOwnerProfile.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessOwnerProfile>> SaveCollection(this List<BusinessOwnerProfile> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessOwnerProfile> result = new SuccessfulDataResult<BusinessOwnerProfile>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
