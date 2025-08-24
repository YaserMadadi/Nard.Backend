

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

public static class DailyViewReport_Action
{
	
    public static async Task<DataResult<DailyViewReport>> SaveAttached(this DailyViewReport dailyViewReport, UserCredit userCredit)
    {
        var permissionType = dailyViewReport.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(dailyViewReport.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<DailyViewReport>(-1, "You don't have Save Permission for ''DailyViewReport''", dailyViewReport);

        return await dailyViewReport.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<DailyViewReport>> SaveAttached(this DailyViewReport dailyViewReport, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        IDailyViewReportService dailyViewReportService = new DailyViewReportService();

        var result = await dailyViewReportService.Save(dailyViewReport, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<DailyViewReport>(dailyViewReport);

        transaction.Commit();

        result = await dailyViewReportService.RetrieveById(result.Id, DailyViewReport.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<DailyViewReport>> SaveCollection(this List<DailyViewReport> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<DailyViewReport> result = new SuccessfulDataResult<DailyViewReport>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
