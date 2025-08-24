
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

public class CheckConstraintService : Service<CheckConstraint>, ICheckConstraintService
{
    public CheckConstraintService() : base()
    {
    }

    public override async Task<DataResult<CheckConstraint>> SaveAttached(CheckConstraint checkConstraint, UserCredit userCredit)
    {
        return await checkConstraint.SaveAttached(userCredit);
    }

    
}
