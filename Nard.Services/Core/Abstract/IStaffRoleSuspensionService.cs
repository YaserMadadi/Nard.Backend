
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IStaffRoleSuspensionService : IService<StaffRoleSuspension>
{
    DataResult<List<StaffRoleSuspensionResolve>> CollectionOfStaffRoleSuspensionResolve(int staffRoleSuspensionResolve_Id, StaffRoleSuspensionResolve staffRoleSuspensionResolve, UserCredit userCredit);
}
