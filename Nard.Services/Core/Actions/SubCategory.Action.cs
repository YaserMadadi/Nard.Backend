

using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.DataAccess;
using EssentialCore.Tools.Permission;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using Nard.Entities.Core;
using Nard.Services.Core.Abstract;


namespace Nard.Services.Core.Actions;

public static class SubCategory_Action
{
	
    public static async Task<DataResult<SubCategory>> SaveAttached(this SubCategory subCategory, UserCredit userCredit)
    {
        var permissionType = subCategory.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(subCategory.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<SubCategory>(-1, "You don't have Save Permission for ''SubCategory''", subCategory);

        return await subCategory.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<SubCategory>> SaveAttached(this SubCategory subCategory, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        ISubCategoryService subCategoryService = new SubCategoryService();

        var result = await subCategoryService.Save(subCategory, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<SubCategory>(subCategory);

        transaction.Commit();

        result = await subCategoryService.RetrieveById(result.Id, SubCategory.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<SubCategory>> SaveCollection(this List<SubCategory> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<SubCategory> result = new SuccessfulDataResult<SubCategory>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
