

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

public static class AdvertisementType_Action
{
	
    public static async Task<DataResult<AdvertisementType>> SaveAttached(this AdvertisementType advertisementType, UserCredit userCredit)
    {
        var permissionType = advertisementType.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(advertisementType.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<AdvertisementType>(-1, "You don't have Save Permission for ''AdvertisementType''", advertisementType);

        return await advertisementType.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<AdvertisementType>> SaveAttached(this AdvertisementType advertisementType, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IAdvertisementTypeService advertisementTypeService = new AdvertisementTypeService();

        var result = await advertisementTypeService.Save(advertisementType, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<AdvertisementType>(advertisementType);

        transaction.Commit();

        result = await advertisementTypeService.RetrieveById(result.Id, AdvertisementType.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<AdvertisementType>> SaveCollection(this List<AdvertisementType> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<AdvertisementType> result = new SuccessfulDataResult<AdvertisementType>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
