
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

public class DiscountCreditService : Service<DiscountCredit>, IDiscountCreditService
{
    public DiscountCreditService() : base()
    {
    }

    public override async Task<DataResult<DiscountCredit>> SaveAttached(DiscountCredit discountCredit, UserCredit userCredit)
    {
        return await discountCredit.SaveAttached(userCredit);
    }

    public DataResult<List<ApplyDiscountCredit>> CollectionOfApplyDiscountCredit(int discountCredit_Id, ApplyDiscountCredit applyDiscountCredit, UserCredit userCredit)
    {
        var procedureName = "[Trade].[DiscountCredit.CollectionOfApplyDiscountCredit]";

        return this.CollectionOf<ApplyDiscountCredit>(procedureName, 
                                                        new SqlParameter("@Id", discountCredit_Id), 
                                                        new SqlParameter("@jsonValue", applyDiscountCredit.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
