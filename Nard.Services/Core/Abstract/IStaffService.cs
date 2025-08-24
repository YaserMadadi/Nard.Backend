
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IStaffService : IService<Staff>
{
    DataResult<List<StaffPermission>> CollectionOfStaffPermission(int staffPermission_Id, StaffPermission staffPermission, UserCredit userCredit);

		DataResult<List<StaffRole>> CollectionOfStaffRole(int staffRole_Id, StaffRole staffRole, UserCredit userCredit);
}
