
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

public class SubCategoryService : Service<SubCategory>, ISubCategoryService
{
    public SubCategoryService() : base()
    {
    }

    public override async Task<DataResult<SubCategory>> SaveAttached(SubCategory subCategory, UserCredit userCredit)
    {
        return await subCategory.SaveAttached(userCredit);
    }

    public DataResult<List<Industry>> CollectionOfIndustry(int subCategory_Id, Industry industry, UserCredit userCredit)
    {
        var procedureName = "[Core].[SubCategory.CollectionOfIndustry]";

        return this.CollectionOf<Industry>(procedureName, 
                                                        new SqlParameter("@Id", subCategory_Id), 
                                                        new SqlParameter("@jsonValue", industry.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
