
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IStaffRoleService : IService<StaffRole>
{
    DataResult<List<StaffRoleSuspension>> CollectionOfStaffRoleSuspension(int staffRoleSuspension_Id, StaffRoleSuspension staffRoleSuspension, UserCredit userCredit);
}
