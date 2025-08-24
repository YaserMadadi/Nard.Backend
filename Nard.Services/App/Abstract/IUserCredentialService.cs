
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.App;
using Nard.Entities.Core;

namespace Nard.Services.App.Abstract;

public interface IUserCredentialService : IService<UserCredential>
{
    DataResult<List<BusinessOwnerProfile>> CollectionOfBusinessOwnerProfile(int businessOwnerProfile_Id, BusinessOwnerProfile businessOwnerProfile, UserCredit userCredit);

		DataResult<List<CredentialConfirmation>> CollectionOfCredentialConfirmation(int credentialConfirmation_Id, CredentialConfirmation credentialConfirmation, UserCredit userCredit);

		DataResult<List<Staff>> CollectionOfStaff(int staff_Id, Staff staff, UserCredit userCredit);
}
