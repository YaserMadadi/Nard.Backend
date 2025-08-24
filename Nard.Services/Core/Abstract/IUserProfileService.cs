
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IUserProfileService : IService<UserProfile>
{
    DataResult<List<BusinessReview>> CollectionOfBusinessReview(int businessReview_Id, BusinessReview businessReview, UserCredit userCredit);

		DataResult<List<UserMessage>> CollectionOfUserMessage(int userMessage_Id, UserMessage userMessage, UserCredit userCredit);
}
