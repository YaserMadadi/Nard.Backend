
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IAdvertisementTypeService : IService<AdvertisementType>
{
    DataResult<List<Plan>> CollectionOfPlan(int plan_Id, Plan plan, UserCredit userCredit);

		DataResult<List<Promotion>> CollectionOfPromotion(int promotion_Id, Promotion promotion, UserCredit userCredit);
}
