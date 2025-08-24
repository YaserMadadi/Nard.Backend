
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

public class AdvertisementService : Service<Advertisement>, IAdvertisementService
{
    public AdvertisementService() : base()
    {
    }

    public override async Task<DataResult<Advertisement>> SaveAttached(Advertisement advertisement, UserCredit userCredit)
    {
        return await advertisement.SaveAttached(userCredit);
    }

    public DataResult<List<AdvertisementPlan>> CollectionOfAdvertisementPlan(int advertisement_Id, AdvertisementPlan advertisementPlan, UserCredit userCredit)
    {
        var procedureName = "[Core].[Advertisement.CollectionOfAdvertisementPlan]";

        return this.CollectionOf<AdvertisementPlan>(procedureName, 
                                                        new SqlParameter("@Id", advertisement_Id), 
                                                        new SqlParameter("@jsonValue", advertisementPlan.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<AdvertismentImage>> CollectionOfAdvertismentImage(int advertisement_Id, AdvertismentImage advertismentImage, UserCredit userCredit)
    {
        var procedureName = "[Core].[Advertisement.CollectionOfAdvertismentImage]";

        return this.CollectionOf<AdvertismentImage>(procedureName, 
                                                        new SqlParameter("@Id", advertisement_Id), 
                                                        new SqlParameter("@jsonValue", advertismentImage.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
