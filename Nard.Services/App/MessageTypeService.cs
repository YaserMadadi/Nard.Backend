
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

public class MessageTypeService : Service<MessageType>, IMessageTypeService
{
    public MessageTypeService() : base()
    {
    }

    public override async Task<DataResult<MessageType>> SaveAttached(MessageType messageType, UserCredit userCredit)
    {
        return await messageType.SaveAttached(userCredit);
    }

    public DataResult<List<BusinessOwnerMessage>> CollectionOfBusinessOwnerMessage(int messageType_Id, BusinessOwnerMessage businessOwnerMessage, UserCredit userCredit)
    {
        var procedureName = "[App].[MessageType.CollectionOfBusinessOwnerMessage]";

        return this.CollectionOf<BusinessOwnerMessage>(procedureName, 
                                                        new SqlParameter("@Id", messageType_Id), 
                                                        new SqlParameter("@jsonValue", businessOwnerMessage.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<UserMessage>> CollectionOfUserMessage(int messageType_Id, UserMessage userMessage, UserCredit userCredit)
    {
        var procedureName = "[App].[MessageType.CollectionOfUserMessage]";

        return this.CollectionOf<UserMessage>(procedureName, 
                                                        new SqlParameter("@Id", messageType_Id), 
                                                        new SqlParameter("@jsonValue", userMessage.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
