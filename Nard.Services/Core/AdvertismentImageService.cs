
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

public class AdvertismentImageService : Service<AdvertismentImage>, IAdvertismentImageService
{
    public AdvertismentImageService() : base()
    {
    }

    public override async Task<DataResult<AdvertismentImage>> SaveAttached(AdvertismentImage advertismentImage, UserCredit userCredit)
    {
        return await advertismentImage.SaveAttached(userCredit);
    }

    
}
