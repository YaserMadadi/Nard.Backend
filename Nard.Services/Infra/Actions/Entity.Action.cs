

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
using Nard.Services.Core.Actions;
using Nard.Entities.Core;
using Nard.Services.Core.Actions;
using Nard.Entities.Core;


namespace Nard.Services.Infra.Actions;

public static class Entity_Action
{
	
    public static async Task<DataResult<Entity>> SaveAttached(this Entity entity, UserCredit userCredit)
    {
        var permissionType = entity.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(entity.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Entity>(-1, "You don't have Save Permission for ''Entity''", entity);

        return await entity.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Entity>> SaveAttached(this Entity entity, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IEntityService entityService = new EntityService();

        var result = await entityService.Save(entity, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Entity>(entity);

        transaction.Commit();

        result = await entityService.RetrieveById(result.Id, Entity.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Entity>> SaveCollection(this List<Entity> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Entity> result = new SuccessfulDataResult<Entity>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
