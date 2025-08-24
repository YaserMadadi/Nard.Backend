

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

public static class AdvertisementPlan_Action
{
	
    public static async Task<DataResult<AdvertisementPlan>> SaveAttached(this AdvertisementPlan advertisementPlan, UserCredit userCredit)
    {
        var permissionType = advertisementPlan.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(advertisementPlan.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<AdvertisementPlan>(-1, "You don't have Save Permission for ''AdvertisementPlan''", advertisementPlan);

        return await advertisementPlan.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<AdvertisementPlan>> SaveAttached(this AdvertisementPlan advertisementPlan, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IAdvertisementPlanService advertisementPlanService = new AdvertisementPlanService();

        var result = await advertisementPlanService.Save(advertisementPlan, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<AdvertisementPlan>(advertisementPlan);

        transaction.Commit();

        result = await advertisementPlanService.RetrieveById(result.Id, AdvertisementPlan.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<AdvertisementPlan>> SaveCollection(this List<AdvertisementPlan> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<AdvertisementPlan> result = new SuccessfulDataResult<AdvertisementPlan>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
