
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface ICategoryService : IService<Category>
{
    DataResult<List<SubCategory>> CollectionOfSubCategory(int subCategory_Id, SubCategory subCategory, UserCredit userCredit);
}
