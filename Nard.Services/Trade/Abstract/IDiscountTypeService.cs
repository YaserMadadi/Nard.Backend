
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Trade;

namespace Nard.Services.Trade.Abstract;

public interface IDiscountTypeService : IService<DiscountType>
{
    DataResult<List<Discount>> CollectionOfDiscount(int discount_Id, Discount discount, UserCredit userCredit);
}
