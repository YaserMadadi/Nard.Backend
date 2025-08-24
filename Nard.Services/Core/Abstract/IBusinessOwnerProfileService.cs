
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;
using Nard.Entities.Trade;

namespace Nard.Services.Core.Abstract;

public interface IBusinessOwnerProfileService : IService<BusinessOwnerProfile>
{
    DataResult<List<Business>> CollectionOfBusiness(int business_Id, Business business, UserCredit userCredit);

		DataResult<List<BusinessOwnerMessage>> CollectionOfBusinessOwnerMessage(int businessOwnerMessage_Id, BusinessOwnerMessage businessOwnerMessage, UserCredit userCredit);

		DataResult<List<BusinessVerificationCode>> CollectionOfBusinessVerificationCode(int businessVerificationCode_Id, BusinessVerificationCode businessVerificationCode, UserCredit userCredit);

		DataResult<List<DiscountCredit>> CollectionOfDiscountCredit(int discountCredit_Id, DiscountCredit discountCredit, UserCredit userCredit);
}
