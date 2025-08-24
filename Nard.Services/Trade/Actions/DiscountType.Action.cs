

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

public static class DiscountType_Action
{
	
    public static async Task<DataResult<DiscountType>> SaveAttached(this DiscountType discountType, UserCredit userCredit)
    {
        var permissionType = discountType.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(discountType.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<DiscountType>(-1, "You don't have Save Permission for ''DiscountType''", discountType);

        return await discountType.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<DiscountType>> SaveAttached(this DiscountType discountType, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IDiscountTypeService discountTypeService = new DiscountTypeService();

        var result = await discountTypeService.Save(discountType, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<DiscountType>(discountType);

        transaction.Commit();

        result = await discountTypeService.RetrieveById(result.Id, DiscountType.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<DiscountType>> SaveCollection(this List<DiscountType> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<DiscountType> result = new SuccessfulDataResult<DiscountType>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
