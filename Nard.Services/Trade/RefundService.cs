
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

public class RefundService : Service<Refund>, IRefundService
{
    public RefundService() : base()
    {
    }

    public override async Task<DataResult<Refund>> SaveAttached(Refund refund, UserCredit userCredit)
    {
        return await refund.SaveAttached(userCredit);
    }

    
}
