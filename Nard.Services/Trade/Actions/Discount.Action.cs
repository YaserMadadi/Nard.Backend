

using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.DataAccess;
using EssentialCore.Tools.Permission;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using Nard.Entities.Trade;
using Nard.Services.Trade.Abstract;


namespace Nard.Services.Trade.Actions;

public static class Discount_Action
{
	
    public static async Task<DataResult<Discount>> SaveAttached(this Discount discount, UserCredit userCredit)
    {
        var permissionType = discount.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(discount.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Discount>(-1, "You don't have Save Permission for ''Discount''", discount);

        return await discount.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Discount>> SaveAttached(this Discount discount, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IDiscountService discountService = new DiscountService();

        var result = await discountService.Save(discount, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Discount>(discount);

        transaction.Commit();

        result = await discountService.RetrieveById(result.Id, Discount.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Discount>> SaveCollection(this List<Discount> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Discount> result = new SuccessfulDataResult<Discount>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
