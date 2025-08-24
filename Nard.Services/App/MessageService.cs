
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

namespace Nard.Services.App;

public class MessageService : Service<Message>, IMessageService
{
    public MessageService() : base()
    {
    }

    public override async Task<DataResult<Message>> SaveAttached(Message message, UserCredit userCredit)
    {
        return await message.SaveAttached(userCredit);
    }

    
}
