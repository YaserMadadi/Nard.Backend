
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Trade;

namespace Nard.Services.Trade.Abstract;

public interface IDiscountService : IService<Discount>
{
    DataResult<List<DiscountCredit>> CollectionOfDiscountCredit(int discountCredit_Id, DiscountCredit discountCredit, UserCredit userCredit);
}
