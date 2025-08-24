
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Core;
using Nard.Services.Core.Actions;
using Nard.Services.Core.Abstract;

namespace Nard.Services.Core;

public class WeekDayService : Service<WeekDay>, IWeekDayService
{
    public WeekDayService() : base()
    {
    }

    public override async Task<DataResult<WeekDay>> SaveAttached(WeekDay weekDay, UserCredit userCredit)
    {
        return await weekDay.SaveAttached(userCredit);
    }

    public DataResult<List<BusinessActiveTime>> CollectionOfBusinessActiveTime(int weekDay_Id, BusinessActiveTime businessActiveTime, UserCredit userCredit)
    {
        var procedureName = "[Core].[WeekDay.CollectionOfBusinessActiveTime]";

        return this.CollectionOf<BusinessActiveTime>(procedureName, 
                                                        new SqlParameter("@Id", weekDay_Id), 
                                                        new SqlParameter("@jsonValue", businessActiveTime.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
