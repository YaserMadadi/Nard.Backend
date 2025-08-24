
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

public class DiscountTypeService : Service<DiscountType>, IDiscountTypeService
{
    public DiscountTypeService() : base()
    {
    }

    public override async Task<DataResult<DiscountType>> SaveAttached(DiscountType discountType, UserCredit userCredit)
    {
        return await discountType.SaveAttached(userCredit);
    }

    public DataResult<List<Discount>> CollectionOfDiscount(int discountType_Id, Discount discount, UserCredit userCredit)
    {
        var procedureName = "[Trade].[DiscountType.CollectionOfDiscount]";

        return this.CollectionOf<Discount>(procedureName, 
                                                        new SqlParameter("@Id", discountType_Id), 
                                                        new SqlParameter("@jsonValue", discount.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
