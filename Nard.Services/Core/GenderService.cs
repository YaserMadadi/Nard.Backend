
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Core;
using Nard.Services.Core.Actions;
using Nard.Services.Core.Abstract;

namespace Nard.Services.Core;

public class GenderService : Service<Gender>, IGenderService
{
    public GenderService() : base()
    {
    }

    public override async Task<DataResult<Gender>> SaveAttached(Gender gender, UserCredit userCredit)
    {
        return await gender.SaveAttached(userCredit);
    }

    public DataResult<List<BusinessOwnerProfile>> CollectionOfBusinessOwnerProfile(int gender_Id, BusinessOwnerProfile businessOwnerProfile, UserCredit userCredit)
    {
        var procedureName = "[Core].[Gender.CollectionOfBusinessOwnerProfile]";

        return this.CollectionOf<BusinessOwnerProfile>(procedureName, 
                                                        new SqlParameter("@Id", gender_Id), 
                                                        new SqlParameter("@jsonValue", businessOwnerProfile.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<Staff>> CollectionOfStaff(int gender_Id, Staff staff, UserCredit userCredit)
    {
        var procedureName = "[Core].[Gender.CollectionOfStaff]";

        return this.CollectionOf<Staff>(procedureName, 
                                                        new SqlParameter("@Id", gender_Id), 
                                                        new SqlParameter("@jsonValue", staff.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<UserProfile>> CollectionOfUserProfile(int gender_Id, UserProfile userProfile, UserCredit userCredit)
    {
        var procedureName = "[Core].[Gender.CollectionOfUserProfile]";

        return this.CollectionOf<UserProfile>(procedureName, 
                                                        new SqlParameter("@Id", gender_Id), 
                                                        new SqlParameter("@jsonValue", userProfile.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
