
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Trade;

namespace Nard.Services.Trade.Abstract;

public interface IDiscountCreditService : IService<DiscountCredit>
{
    DataResult<List<ApplyDiscountCredit>> CollectionOfApplyDiscountCredit(int applyDiscountCredit_Id, ApplyDiscountCredit applyDiscountCredit, UserCredit userCredit);
}
