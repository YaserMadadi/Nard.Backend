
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
using Nard.Entities.Trade;

namespace Nard.Services.Core;

public class AdvertisementPlanService : Service<AdvertisementPlan>, IAdvertisementPlanService
{
    public AdvertisementPlanService() : base()
    {
    }

    public override async Task<DataResult<AdvertisementPlan>> SaveAttached(AdvertisementPlan advertisementPlan, UserCredit userCredit)
    {
        return await advertisementPlan.SaveAttached(userCredit);
    }

    public DataResult<List<Invoice>> CollectionOfInvoice(int advertisementPlan_Id, Invoice invoice, UserCredit userCredit)
    {
        var procedureName = "[Core].[AdvertisementPlan.CollectionOfInvoice]";

        return this.CollectionOf<Invoice>(procedureName, 
                                                        new SqlParameter("@Id", advertisementPlan_Id), 
                                                        new SqlParameter("@jsonValue", invoice.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
