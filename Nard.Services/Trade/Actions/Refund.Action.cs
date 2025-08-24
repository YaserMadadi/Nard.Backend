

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

public static class Refund_Action
{
	
    public static async Task<DataResult<Refund>> SaveAttached(this Refund refund, UserCredit userCredit)
    {
        var permissionType = refund.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(refund.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Refund>(-1, "You don't have Save Permission for ''Refund''", refund);

        return await refund.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Refund>> SaveAttached(this Refund refund, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IRefundService refundService = new RefundService();

        var result = await refundService.Save(refund, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<Refund>(refund);

        transaction.Commit();

        result = await refundService.RetrieveById(result.Id, Refund.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Refund>> SaveCollection(this List<Refund> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Refund> result = new SuccessfulDataResult<Refund>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
