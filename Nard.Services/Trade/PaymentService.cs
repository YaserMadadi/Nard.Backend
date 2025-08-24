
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

public class PaymentService : Service<Payment>, IPaymentService
{
    public PaymentService() : base()
    {
    }

    public override async Task<DataResult<Payment>> SaveAttached(Payment payment, UserCredit userCredit)
    {
        return await payment.SaveAttached(userCredit);
    }

    public DataResult<List<Refund>> CollectionOfRefund(int payment_Id, Refund refund, UserCredit userCredit)
    {
        var procedureName = "[Trade].[Payment.CollectionOfRefund]";

        return this.CollectionOf<Refund>(procedureName, 
                                                        new SqlParameter("@Id", payment_Id), 
                                                        new SqlParameter("@jsonValue", refund.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
