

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

public static class Payment_Action
{
	
    public static async Task<DataResult<Payment>> SaveAttached(this Payment payment, UserCredit userCredit)
    {
        var permissionType = payment.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(payment.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Payment>(-1, "You don't have Save Permission for ''Payment''", payment);

        return await payment.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Payment>> SaveAttached(this Payment payment, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IPaymentService paymentService = new PaymentService();

        var result = await paymentService.Save(payment, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Payment>(payment);

        transaction.Commit();

        result = await paymentService.RetrieveById(result.Id, Payment.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Payment>> SaveCollection(this List<Payment> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Payment> result = new SuccessfulDataResult<Payment>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
