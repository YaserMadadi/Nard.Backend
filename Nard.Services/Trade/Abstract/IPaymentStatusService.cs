
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Trade;

namespace Nard.Services.Trade.Abstract;

public interface IPaymentStatusService : IService<PaymentStatus>
{
    DataResult<List<Payment>> CollectionOfPayment(int payment_Id, Payment payment, UserCredit userCredit);

		DataResult<List<Refund>> CollectionOfRefund(int refund_Id, Refund refund, UserCredit userCredit);
}
