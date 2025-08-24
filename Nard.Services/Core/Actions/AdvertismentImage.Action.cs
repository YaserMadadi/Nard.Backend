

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

public static class AdvertismentImage_Action
{
	
    public static async Task<DataResult<AdvertismentImage>> SaveAttached(this AdvertismentImage advertismentImage, UserCredit userCredit)
    {
        var permissionType = advertismentImage.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(advertismentImage.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<AdvertismentImage>(-1, "You don't have Save Permission for ''AdvertismentImage''", advertismentImage);

        return await advertismentImage.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<AdvertismentImage>> SaveAttached(this AdvertismentImage advertismentImage, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IAdvertismentImageService advertismentImageService = new AdvertismentImageService();

        var result = await advertismentImageService.Save(advertismentImage, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<AdvertismentImage>(advertismentImage);

        transaction.Commit();

        result = await advertismentImageService.RetrieveById(result.Id, AdvertismentImage.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<AdvertismentImage>> SaveCollection(this List<AdvertismentImage> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<AdvertismentImage> result = new SuccessfulDataResult<AdvertismentImage>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
