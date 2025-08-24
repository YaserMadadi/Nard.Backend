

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

public static class BusinessKeyword_Action
{
	
    public static async Task<DataResult<BusinessKeyword>> SaveAttached(this BusinessKeyword businessKeyword, UserCredit userCredit)
    {
        var permissionType = businessKeyword.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(businessKeyword.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<BusinessKeyword>(-1, "You don't have Save Permission for ''BusinessKeyword''", businessKeyword);

        return await businessKeyword.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<BusinessKeyword>> SaveAttached(this BusinessKeyword businessKeyword, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IBusinessKeywordService businessKeywordService = new BusinessKeywordService();

        var result = await businessKeywordService.Save(businessKeyword, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<BusinessKeyword>(businessKeyword);

        transaction.Commit();

        result = await businessKeywordService.RetrieveById(result.Id, BusinessKeyword.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<BusinessKeyword>> SaveCollection(this List<BusinessKeyword> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<BusinessKeyword> result = new SuccessfulDataResult<BusinessKeyword>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
