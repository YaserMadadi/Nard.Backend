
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

public class PaymentTypeService : Service<PaymentType>, IPaymentTypeService
{
    public PaymentTypeService() : base()
    {
    }

    public override async Task<DataResult<PaymentType>> SaveAttached(PaymentType paymentType, UserCredit userCredit)
    {
        return await paymentType.SaveAttached(userCredit);
    }

    public DataResult<List<Payment>> CollectionOfPayment(int paymentType_Id, Payment payment, UserCredit userCredit)
    {
        var procedureName = "[Trade].[PaymentType.CollectionOfPayment]";

        return this.CollectionOf<Payment>(procedureName, 
                                                        new SqlParameter("@Id", paymentType_Id), 
                                                        new SqlParameter("@jsonValue", payment.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
