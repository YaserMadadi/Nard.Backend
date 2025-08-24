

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

public static class Industry_Action
{
	
    public static async Task<DataResult<Industry>> SaveAttached(this Industry industry, UserCredit userCredit)
    {
        var permissionType = industry.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(industry.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Industry>(-1, "You don't have Save Permission for ''Industry''", industry);

        return await industry.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Industry>> SaveAttached(this Industry industry, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IIndustryService industryService = new IndustryService();

        var result = await industryService.Save(industry, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        Result childResult = new Result(false);


        if (depth > 0)

            return new SuccessfulDataResult<Industry>(industry);

        transaction.Commit();

        result = await industryService.RetrieveById(result.Id, Industry.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Industry>> SaveCollection(this List<Industry> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Industry> result = new SuccessfulDataResult<Industry>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
