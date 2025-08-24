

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

public static class BusinessImage_Action
{
	
    public static async Task<DataResult<BusinessImage>> SaveAttached(this BusinessImage businessImage, UserCredit userCredit)
    {
        var permissionType = businessImage.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessImage.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessImage>(-1, "You don't have Save Permission for ''BusinessImage''", businessImage);

        return await businessImage.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessImage>> SaveAttached(this BusinessImage businessImage, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessImageService businessImageService = new BusinessImageService();

        var result = await businessImageService.Save(businessImage, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessImage>(businessImage);

        transaction.Commit();

        result = await businessImageService.RetrieveById(result.Id, BusinessImage.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessImage>> SaveCollection(this List<BusinessImage> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessImage> result = new SuccessfulDataResult<BusinessImage>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
