
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IGenderService : IService<Gender>
{
    DataResult<List<BusinessOwnerProfile>> CollectionOfBusinessOwnerProfile(int businessOwnerProfile_Id, BusinessOwnerProfile businessOwnerProfile, UserCredit userCredit);

		DataResult<List<Staff>> CollectionOfStaff(int staff_Id, Staff staff, UserCredit userCredit);

		DataResult<List<UserProfile>> CollectionOfUserProfile(int userProfile_Id, UserProfile userProfile, UserCredit userCredit);
}
