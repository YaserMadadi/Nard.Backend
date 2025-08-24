
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Trade;
using Nard.Services.Trade.Actions;
using Nard.Services.Trade.Abstract;

namespace Nard.Services.Trade;

public class ApplyDiscountCreditService : Service<ApplyDiscountCredit>, IApplyDiscountCreditService
{
    public ApplyDiscountCreditService() : base()
    {
    }

    public override async Task<DataResult<ApplyDiscountCredit>> SaveAttached(ApplyDiscountCredit applyDiscountCredit, UserCredit userCredit)
    {
        return await applyDiscountCredit.SaveAttached(userCredit);
    }

    
}
