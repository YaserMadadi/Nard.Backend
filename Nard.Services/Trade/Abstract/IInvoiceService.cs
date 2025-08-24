
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Trade;

namespace Nard.Services.Trade.Abstract;

public interface IInvoiceService : IService<Invoice>
{
    DataResult<List<ApplyDiscountCredit>> CollectionOfApplyDiscountCredit(int applyDiscountCredit_Id, ApplyDiscountCredit applyDiscountCredit, UserCredit userCredit);

		DataResult<List<Payment>> CollectionOfPayment(int payment_Id, Payment payment, UserCredit userCredit);
}
