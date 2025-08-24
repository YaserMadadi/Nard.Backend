
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Trade;
using Nard.Services.Trade.Actions;
using Nard.Services.Trade.Abstract;

namespace Nard.Services.Trade;

public class InvoiceService : Service<Invoice>, IInvoiceService
{
    public InvoiceService() : base()
    {
    }

    public override async Task<DataResult<Invoice>> SaveAttached(Invoice invoice, UserCredit userCredit)
    {
        return await invoice.SaveAttached(userCredit);
    }

    public DataResult<List<ApplyDiscountCredit>> CollectionOfApplyDiscountCredit(int invoice_Id, ApplyDiscountCredit applyDiscountCredit, UserCredit userCredit)
    {
        var procedureName = "[Trade].[Invoice.CollectionOfApplyDiscountCredit]";

        return this.CollectionOf<ApplyDiscountCredit>(procedureName, 
                                                        new SqlParameter("@Id", invoice_Id), 
                                                        new SqlParameter("@jsonValue", applyDiscountCredit.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<Payment>> CollectionOfPayment(int invoice_Id, Payment payment, UserCredit userCredit)
    {
        var procedureName = "[Trade].[Invoice.CollectionOfPayment]";

        return this.CollectionOf<Payment>(procedureName, 
                                                        new SqlParameter("@Id", invoice_Id), 
                                                        new SqlParameter("@jsonValue", payment.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
