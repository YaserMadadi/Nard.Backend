

using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.DataAccess;
using EssentialCore.Tools.Permission;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using Nard.Entities.Infra;
using Nard.Services.Infra.Abstract;


namespace Nard.Services.Infra.Actions;

public static class HubMenu_Action
{
	
    public static async Task<DataResult<HubMenu>> SaveAttached(this HubMenu hubMenu, UserCredit userCredit)
    {
        var permissionType = hubMenu.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(hubMenu.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<HubMenu>(-1, "You don't have Save Permission for ''HubMenu''", hubMenu);

        return await hubMenu.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<HubMenu>> SaveAttached(this HubMenu hubMenu, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IHubMenuService hubMenuService = new HubMenuService();

        var result = await hubMenuService.Save(hubMenu, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<HubMenu>(hubMenu);

        transaction.Commit();

        result = await hubMenuService.RetrieveById(result.Id, HubMenu.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<HubMenu>> SaveCollection(this List<HubMenu> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<HubMenu> result = new SuccessfulDataResult<HubMenu>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
