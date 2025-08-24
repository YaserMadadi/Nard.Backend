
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

public class PaymentStatusService : Service<PaymentStatus>, IPaymentStatusService
{
    public PaymentStatusService() : base()
    {
    }

    public override async Task<DataResult<PaymentStatus>> SaveAttached(PaymentStatus paymentStatus, UserCredit userCredit)
    {
        return await paymentStatus.SaveAttached(userCredit);
    }

    public DataResult<List<Payment>> CollectionOfPayment(int paymentStatus_Id, Payment payment, UserCredit userCredit)
    {
        var procedureName = "[Trade].[PaymentStatus.CollectionOfPayment]";

        return this.CollectionOf<Payment>(procedureName, 
                                                        new SqlParameter("@Id", paymentStatus_Id), 
                                                        new SqlParameter("@jsonValue", payment.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<Refund>> CollectionOfRefund(int paymentStatus_Id, Refund refund, UserCredit userCredit)
    {
        var procedureName = "[Trade].[PaymentStatus.CollectionOfRefund]";

        return this.CollectionOf<Refund>(procedureName, 
                                                        new SqlParameter("@Id", paymentStatus_Id), 
                                                        new SqlParameter("@jsonValue", refund.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
