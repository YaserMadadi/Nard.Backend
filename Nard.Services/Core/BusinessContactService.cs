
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

public class BusinessContactService : Service<BusinessContact>, IBusinessContactService
{
    public BusinessContactService() : base()
    {
    }

    public override async Task<DataResult<BusinessContact>> SaveAttached(BusinessContact businessContact, UserCredit userCredit)
    {
        return await businessContact.SaveAttached(userCredit);
    }

    
}
