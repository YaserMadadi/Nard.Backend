

using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.DataAccess;
using EssentialCore.Tools.Permission;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using Nard.Entities.App;
using Nard.Services.App.Abstract;


namespace Nard.Services.App.Actions;

public static class MenuType_Action
{
	
    public static async Task<DataResult<MenuType>> SaveAttached(this MenuType menuType, UserCredit userCredit)
    {
        var permissionType = menuType.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(menuType.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<MenuType>(-1, "You don't have Save Permission for ''MenuType''", menuType);

        return await menuType.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<MenuType>> SaveAttached(this MenuType menuType, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IMenuTypeService menuTypeService = new MenuTypeService();

        var result = await menuTypeService.Save(menuType, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<MenuType>(menuType);

        transaction.Commit();

        result = await menuTypeService.RetrieveById(result.Id, MenuType.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<MenuType>> SaveCollection(this List<MenuType> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<MenuType> result = new SuccessfulDataResult<MenuType>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
