
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Infra;

namespace Nard.Services.Infra.Abstract;

public interface IMessageTypeService : IService<MessageType>
{
    DataResult<List<ResultMessage>> CollectionOfResultMessage(int resultMessage_Id, ResultMessage resultMessage, UserCredit userCredit);
}
