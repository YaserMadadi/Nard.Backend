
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

public class AdvertisementTypeService : Service<AdvertisementType>, IAdvertisementTypeService
{
    public AdvertisementTypeService() : base()
    {
    }

    public override async Task<DataResult<AdvertisementType>> SaveAttached(AdvertisementType advertisementType, UserCredit userCredit)
    {
        return await advertisementType.SaveAttached(userCredit);
    }

    public DataResult<List<Plan>> CollectionOfPlan(int advertisementType_Id, Plan plan, UserCredit userCredit)
    {
        var procedureName = "[Core].[AdvertisementType.CollectionOfPlan]";

        return this.CollectionOf<Plan>(procedureName, 
                                                        new SqlParameter("@Id", advertisementType_Id), 
                                                        new SqlParameter("@jsonValue", plan.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<Promotion>> CollectionOfPromotion(int advertisementType_Id, Promotion promotion, UserCredit userCredit)
    {
        var procedureName = "[Core].[AdvertisementType.CollectionOfPromotion]";

        return this.CollectionOf<Promotion>(procedureName, 
                                                        new SqlParameter("@Id", advertisementType_Id), 
                                                        new SqlParameter("@jsonValue", promotion.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
