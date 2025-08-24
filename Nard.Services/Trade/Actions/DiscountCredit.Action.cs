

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

public static class DiscountCredit_Action
{
	
    public static async Task<DataResult<DiscountCredit>> SaveAttached(this DiscountCredit discountCredit, UserCredit userCredit)
    {
        var permissionType = discountCredit.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(discountCredit.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<DiscountCredit>(-1, "You don't have Save Permission for ''DiscountCredit''", discountCredit);

        return await discountCredit.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<DiscountCredit>> SaveAttached(this DiscountCredit discountCredit, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IDiscountCreditService discountCreditService = new DiscountCreditService();

        var result = await discountCreditService.Save(discountCredit, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<DiscountCredit>(discountCredit);

        transaction.Commit();

        result = await discountCreditService.RetrieveById(result.Id, DiscountCredit.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<DiscountCredit>> SaveCollection(this List<DiscountCredit> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<DiscountCredit> result = new SuccessfulDataResult<DiscountCredit>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
