
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface ISubCategoryService : IService<SubCategory>
{
    DataResult<List<Industry>> CollectionOfIndustry(int industry_Id, Industry industry, UserCredit userCredit);
}
