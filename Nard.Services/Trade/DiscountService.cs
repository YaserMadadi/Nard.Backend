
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

public class DiscountService : Service<Discount>, IDiscountService
{
    public DiscountService() : base()
    {
    }

    public override async Task<DataResult<Discount>> SaveAttached(Discount discount, UserCredit userCredit)
    {
        return await discount.SaveAttached(userCredit);
    }

    public DataResult<List<DiscountCredit>> CollectionOfDiscountCredit(int discount_Id, DiscountCredit discountCredit, UserCredit userCredit)
    {
        var procedureName = "[Trade].[Discount.CollectionOfDiscountCredit]";

        return this.CollectionOf<DiscountCredit>(procedureName, 
                                                        new SqlParameter("@Id", discount_Id), 
                                                        new SqlParameter("@jsonValue", discountCredit.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
