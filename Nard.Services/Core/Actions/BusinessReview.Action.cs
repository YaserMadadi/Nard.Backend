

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

public static class BusinessReview_Action
{
	
    public static async Task<DataResult<BusinessReview>> SaveAttached(this BusinessReview businessReview, UserCredit userCredit)
    {
        var permissionType = businessReview.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessReview.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessReview>(-1, "You don't have Save Permission for ''BusinessReview''", businessReview);

        return await businessReview.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessReview>> SaveAttached(this BusinessReview businessReview, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessReviewService businessReviewService = new BusinessReviewService();

        var result = await businessReviewService.Save(businessReview, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessReview>(businessReview);

        transaction.Commit();

        result = await businessReviewService.RetrieveById(result.Id, BusinessReview.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessReview>> SaveCollection(this List<BusinessReview> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessReview> result = new SuccessfulDataResult<BusinessReview>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
