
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

public class BusinessActiveTimeService : Service<BusinessActiveTime>, IBusinessActiveTimeService
{
    public BusinessActiveTimeService() : base()
    {
    }

    public override async Task<DataResult<BusinessActiveTime>> SaveAttached(BusinessActiveTime businessActiveTime, UserCredit userCredit)
    {
        return await businessActiveTime.SaveAttached(userCredit);
    }

    
}
