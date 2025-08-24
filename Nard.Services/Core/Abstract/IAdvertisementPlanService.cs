
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;
using Nard.Entities.Trade;

namespace Nard.Services.Core.Abstract;

public interface IAdvertisementPlanService : IService<AdvertisementPlan>
{
    DataResult<List<Invoice>> CollectionOfInvoice(int invoice_Id, Invoice invoice, UserCredit userCredit);
}
