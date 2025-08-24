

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

public static class Invoice_Action
{
	
    public static async Task<DataResult<Invoice>> SaveAttached(this Invoice invoice, UserCredit userCredit)
    {
        var permissionType = invoice.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(invoice.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Invoice>(-1, "You don't have Save Permission for ''Invoice''", invoice);

        return await invoice.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Invoice>> SaveAttached(this Invoice invoice, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IInvoiceService invoiceService = new InvoiceService();

        var result = await invoiceService.Save(invoice, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Invoice>(invoice);

        transaction.Commit();

        result = await invoiceService.RetrieveById(result.Id, Invoice.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Invoice>> SaveCollection(this List<Invoice> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Invoice> result = new SuccessfulDataResult<Invoice>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
