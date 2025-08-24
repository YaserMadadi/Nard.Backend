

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

public static class Category_Action
{
	
    public static async Task<DataResult<Category>> SaveAttached(this Category category, UserCredit userCredit)
    {
        var permissionType = category.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(category.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Category>(-1, "You don't have Save Permission for ''Category''", category);

        return await category.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Category>> SaveAttached(this Category category, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        ICategoryService categoryService = new CategoryService();

        var result = await categoryService.Save(category, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Category>(category);

        transaction.Commit();

        result = await categoryService.RetrieveById(result.Id, Category.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Category>> SaveCollection(this List<Category> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Category> result = new SuccessfulDataResult<Category>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
