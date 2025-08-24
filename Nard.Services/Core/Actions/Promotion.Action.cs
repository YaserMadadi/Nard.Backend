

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

public static class Promotion_Action
{
	
    public static async Task<DataResult<Promotion>> SaveAttached(this Promotion promotion, UserCredit userCredit)
    {
        var permissionType = promotion.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(promotion.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Promotion>(-1, "You don't have Save Permission for ''Promotion''", promotion);

        return await promotion.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Promotion>> SaveAttached(this Promotion promotion, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IPromotionService promotionService = new PromotionService();

        var result = await promotionService.Save(promotion, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Promotion>(promotion);

        transaction.Commit();

        result = await promotionService.RetrieveById(result.Id, Promotion.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Promotion>> SaveCollection(this List<Promotion> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Promotion> result = new SuccessfulDataResult<Promotion>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
