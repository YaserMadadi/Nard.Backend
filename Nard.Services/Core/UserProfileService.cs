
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

public class UserProfileService : Service<UserProfile>, IUserProfileService
{
    public UserProfileService() : base()
    {
    }

    public override async Task<DataResult<UserProfile>> SaveAttached(UserProfile userProfile, UserCredit userCredit)
    {
        return await userProfile.SaveAttached(userCredit);
    }

    public DataResult<List<BusinessReview>> CollectionOfBusinessReview(int userProfile_Id, BusinessReview businessReview, UserCredit userCredit)
    {
        var procedureName = "[Core].[UserProfile.CollectionOfBusinessReview]";

        return this.CollectionOf<BusinessReview>(procedureName, 
                                                        new SqlParameter("@Id", userProfile_Id), 
                                                        new SqlParameter("@jsonValue", businessReview.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<UserMessage>> CollectionOfUserMessage(int userProfile_Id, UserMessage userMessage, UserCredit userCredit)
    {
        var procedureName = "[Core].[UserProfile.CollectionOfUserMessage]";

        return this.CollectionOf<UserMessage>(procedureName, 
                                                        new SqlParameter("@Id", userProfile_Id), 
                                                        new SqlParameter("@jsonValue", userMessage.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
