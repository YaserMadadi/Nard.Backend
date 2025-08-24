
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IAdvertisementService : IService<Advertisement>
{
    DataResult<List<AdvertisementPlan>> CollectionOfAdvertisementPlan(int advertisementPlan_Id, AdvertisementPlan advertisementPlan, UserCredit userCredit);

		DataResult<List<AdvertismentImage>> CollectionOfAdvertismentImage(int advertismentImage_Id, AdvertismentImage advertismentImage, UserCredit userCredit);
}
