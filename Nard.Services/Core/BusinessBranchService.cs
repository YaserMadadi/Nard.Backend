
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

public class BusinessBranchService : Service<BusinessBranch>, IBusinessBranchService
{
    public BusinessBranchService() : base()
    {
    }

    public override async Task<DataResult<BusinessBranch>> SaveAttached(BusinessBranch businessBranch, UserCredit userCredit)
    {
        return await businessBranch.SaveAttached(userCredit);
    }

    
}
