
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.App;
using Nard.Entities.Core;

namespace Nard.Services.App.Abstract;

public interface IMessageTypeService : IService<MessageType>
{
    DataResult<List<BusinessOwnerMessage>> CollectionOfBusinessOwnerMessage(int businessOwnerMessage_Id, BusinessOwnerMessage businessOwnerMessage, UserCredit userCredit);

		DataResult<List<UserMessage>> CollectionOfUserMessage(int userMessage_Id, UserMessage userMessage, UserCredit userCredit);
}
