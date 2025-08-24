
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface ICityService : IService<City>
{
    DataResult<List<Business>> CollectionOfBusiness(int business_Id, Business business, UserCredit userCredit);

		DataResult<List<BusinessBranch>> CollectionOfBusinessBranch(int businessBranch_Id, BusinessBranch businessBranch, UserCredit userCredit);
}
