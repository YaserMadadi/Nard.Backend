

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

public static class ApplyDiscountCredit_Action
{
	
    public static async Task<DataResult<ApplyDiscountCredit>> SaveAttached(this ApplyDiscountCredit applyDiscountCredit, UserCredit userCredit)
    {
        var permissionType = applyDiscountCredit.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(applyDiscountCredit.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<ApplyDiscountCredit>(-1, "You don't have Save Permission for ''ApplyDiscountCredit''", applyDiscountCredit);

        return await applyDiscountCredit.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<ApplyDiscountCredit>> SaveAttached(this ApplyDiscountCredit applyDiscountCredit, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IApplyDiscountCreditService applyDiscountCreditService = new ApplyDiscountCreditService();

        var result = await applyDiscountCreditService.Save(applyDiscountCredit, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<ApplyDiscountCredit>(applyDiscountCredit);

        transaction.Commit();

        result = await applyDiscountCreditService.RetrieveById(result.Id, ApplyDiscountCredit.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<ApplyDiscountCredit>> SaveCollection(this List<ApplyDiscountCredit> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<ApplyDiscountCredit> result = new SuccessfulDataResult<ApplyDiscountCredit>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
