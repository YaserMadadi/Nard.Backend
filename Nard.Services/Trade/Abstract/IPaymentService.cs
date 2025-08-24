
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Trade;

namespace Nard.Services.Trade.Abstract;

public interface IPaymentService : IService<Payment>
{
    DataResult<List<Refund>> CollectionOfRefund(int refund_Id, Refund refund, UserCredit userCredit);
}
