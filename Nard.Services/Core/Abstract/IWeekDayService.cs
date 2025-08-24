
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IWeekDayService : IService<WeekDay>
{
    DataResult<List<BusinessActiveTime>> CollectionOfBusinessActiveTime(int businessActiveTime_Id, BusinessActiveTime businessActiveTime, UserCredit userCredit);
}
