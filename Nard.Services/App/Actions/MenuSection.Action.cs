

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

public static class MenuSection_Action
{
	
    public static async Task<DataResult<MenuSection>> SaveAttached(this MenuSection menuSection, UserCredit userCredit)
    {
        var permissionType = menuSection.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(menuSection.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<MenuSection>(-1, "You don't have Save Permission for ''MenuSection''", menuSection);

        return await menuSection.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<MenuSection>> SaveAttached(this MenuSection menuSection, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IMenuSectionService menuSectionService = new MenuSectionService();

        var result = await menuSectionService.Save(menuSection, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<MenuSection>(menuSection);

        transaction.Commit();

        result = await menuSectionService.RetrieveById(result.Id, MenuSection.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<MenuSection>> SaveCollection(this List<MenuSection> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<MenuSection> result = new SuccessfulDataResult<MenuSection>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
