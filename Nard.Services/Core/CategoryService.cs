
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

public class CategoryService : Service<Category>, ICategoryService
{
    public CategoryService() : base()
    {
    }

    public override async Task<DataResult<Category>> SaveAttached(Category category, UserCredit userCredit)
    {
        return await category.SaveAttached(userCredit);
    }

    public DataResult<List<SubCategory>> CollectionOfSubCategory(int category_Id, SubCategory subCategory, UserCredit userCredit)
    {
        var procedureName = "[Core].[Category.CollectionOfSubCategory]";

        return this.CollectionOf<SubCategory>(procedureName, 
                                                        new SqlParameter("@Id", category_Id), 
                                                        new SqlParameter("@jsonValue", subCategory.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
