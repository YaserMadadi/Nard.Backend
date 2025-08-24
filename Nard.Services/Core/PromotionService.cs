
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

public class PromotionService : Service<Promotion>, IPromotionService
{
    public PromotionService() : base()
    {
    }

    public override async Task<DataResult<Promotion>> SaveAttached(Promotion promotion, UserCredit userCredit)
    {
        return await promotion.SaveAttached(userCredit);
    }

    public DataResult<List<AdvertisementPlan>> CollectionOfAdvertisementPlan(int promotion_Id, AdvertisementPlan advertisementPlan, UserCredit userCredit)
    {
        var procedureName = "[Core].[Promotion.CollectionOfAdvertisementPlan]";

        return this.CollectionOf<AdvertisementPlan>(procedureName, 
                                                        new SqlParameter("@Id", promotion_Id), 
                                                        new SqlParameter("@jsonValue", advertisementPlan.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
