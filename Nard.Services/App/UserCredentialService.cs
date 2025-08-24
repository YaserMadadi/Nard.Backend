
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.App;
using Nard.Services.App.Actions;
using Nard.Services.App.Abstract;
using Nard.Entities.Core;

namespace Nard.Services.App;

public class UserCredentialService : Service<UserCredential>, IUserCredentialService
{
    public UserCredentialService() : base()
    {
    }

    public override async Task<DataResult<UserCredential>> SaveAttached(UserCredential userCredential, UserCredit userCredit)
    {
        return await userCredential.SaveAttached(userCredit);
    }

    public DataResult<List<BusinessOwnerProfile>> CollectionOfBusinessOwnerProfile(int userCredential_Id, BusinessOwnerProfile businessOwnerProfile, UserCredit userCredit)
    {
        var procedureName = "[App].[UserCredential.CollectionOfBusinessOwnerProfile]";

        return this.CollectionOf<BusinessOwnerProfile>(procedureName, 
                                                        new SqlParameter("@Id", userCredential_Id), 
                                                        new SqlParameter("@jsonValue", businessOwnerProfile.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<CredentialConfirmation>> CollectionOfCredentialConfirmation(int userCredential_Id, CredentialConfirmation credentialConfirmation, UserCredit userCredit)
    {
        var procedureName = "[App].[UserCredential.CollectionOfCredentialConfirmation]";

        return this.CollectionOf<CredentialConfirmation>(procedureName, 
                                                        new SqlParameter("@Id", userCredential_Id), 
                                                        new SqlParameter("@jsonValue", credentialConfirmation.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<Staff>> CollectionOfStaff(int userCredential_Id, Staff staff, UserCredit userCredit)
    {
        var procedureName = "[App].[UserCredential.CollectionOfStaff]";

        return this.CollectionOf<Staff>(procedureName, 
                                                        new SqlParameter("@Id", userCredential_Id), 
                                                        new SqlParameter("@jsonValue", staff.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
