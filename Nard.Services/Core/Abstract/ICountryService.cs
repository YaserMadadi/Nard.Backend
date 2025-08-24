
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface ICountryService : IService<Country>
{
    DataResult<List<Province>> CollectionOfProvince(int province_Id, Province province, UserCredit userCredit);
}
