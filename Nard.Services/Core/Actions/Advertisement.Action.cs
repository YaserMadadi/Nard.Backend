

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

public static class Advertisement_Action
{
	
    public static async Task<DataResult<Advertisement>> SaveAttached(this Advertisement advertisement, UserCredit userCredit)
    {
        var permissionType = advertisement.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(advertisement.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Advertisement>(-1, "You don't have Save Permission for ''Advertisement''", advertisement);

        return await advertisement.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Advertisement>> SaveAttached(this Advertisement advertisement, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IAdvertisementService advertisementService = new AdvertisementService();

        var result = await advertisementService.Save(advertisement, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Advertisement>(advertisement);

        transaction.Commit();

        result = await advertisementService.RetrieveById(result.Id, Advertisement.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Advertisement>> SaveCollection(this List<Advertisement> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Advertisement> result = new SuccessfulDataResult<Advertisement>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
