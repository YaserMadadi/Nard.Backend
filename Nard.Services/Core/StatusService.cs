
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

public class StatusService : Service<Status>, IStatusService
{
    public StatusService() : base()
    {
    }

    public override async Task<DataResult<Status>> SaveAttached(Status status, UserCredit userCredit)
    {
        return await status.SaveAttached(userCredit);
    }

    public DataResult<List<AdvertisementPlan>> CollectionOfAdvertisementPlan(int status_Id, AdvertisementPlan advertisementPlan, UserCredit userCredit)
    {
        var procedureName = "[Core].[Status.CollectionOfAdvertisementPlan]";

        return this.CollectionOf<AdvertisementPlan>(procedureName, 
                                                        new SqlParameter("@Id", status_Id), 
                                                        new SqlParameter("@jsonValue", advertisementPlan.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
