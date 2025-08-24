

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

public static class PaymentType_Action
{
	
    public static async Task<DataResult<PaymentType>> SaveAttached(this PaymentType paymentType, UserCredit userCredit)
    {
        var permissionType = paymentType.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(paymentType.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<PaymentType>(-1, "You don't have Save Permission for ''PaymentType''", paymentType);

        return await paymentType.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<PaymentType>> SaveAttached(this PaymentType paymentType, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IPaymentTypeService paymentTypeService = new PaymentTypeService();

        var result = await paymentTypeService.Save(paymentType, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<PaymentType>(paymentType);

        transaction.Commit();

        result = await paymentTypeService.RetrieveById(result.Id, PaymentType.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<PaymentType>> SaveCollection(this List<PaymentType> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<PaymentType> result = new SuccessfulDataResult<PaymentType>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
