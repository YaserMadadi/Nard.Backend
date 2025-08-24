
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Infra;
using Nard.Services.Infra.Actions;
using Nard.Services.Infra.Abstract;

namespace Nard.Services.Infra;

public class MessageTypeService : Service<MessageType>, IMessageTypeService
{
    public MessageTypeService() : base()
    {
    }

    public override async Task<DataResult<MessageType>> SaveAttached(MessageType messageType, UserCredit userCredit)
    {
        return await messageType.SaveAttached(userCredit);
    }

    public DataResult<List<ResultMessage>> CollectionOfResultMessage(int messageType_Id, ResultMessage resultMessage, UserCredit userCredit)
    {
        var procedureName = "[Infra].[MessageType.CollectionOfResultMessage]";

        return this.CollectionOf<ResultMessage>(procedureName, 
                                                        new SqlParameter("@Id", messageType_Id), 
                                                        new SqlParameter("@jsonValue", resultMessage.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
