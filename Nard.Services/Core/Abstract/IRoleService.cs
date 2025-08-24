
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IRoleService : IService<Role>
{
    DataResult<List<RolePermission>> CollectionOfRolePermission(int rolePermission_Id, RolePermission rolePermission, UserCredit userCredit);

		DataResult<List<StaffRole>> CollectionOfStaffRole(int staffRole_Id, StaffRole staffRole, UserCredit userCredit);
}
