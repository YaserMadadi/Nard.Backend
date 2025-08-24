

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

public static class PaymentStatus_Action
{
	
    public static async Task<DataResult<PaymentStatus>> SaveAttached(this PaymentStatus paymentStatus, UserCredit userCredit)
    {
        var permissionType = paymentStatus.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(paymentStatus.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<PaymentStatus>(-1, "You don't have Save Permission for ''PaymentStatus''", paymentStatus);

        return await paymentStatus.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<PaymentStatus>> SaveAttached(this PaymentStatus paymentStatus, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IPaymentStatusService paymentStatusService = new PaymentStatusService();

        var result = await paymentStatusService.Save(paymentStatus, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<PaymentStatus>(paymentStatus);

        transaction.Commit();

        result = await paymentStatusService.RetrieveById(result.Id, PaymentStatus.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<PaymentStatus>> SaveCollection(this List<PaymentStatus> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<PaymentStatus> result = new SuccessfulDataResult<PaymentStatus>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
