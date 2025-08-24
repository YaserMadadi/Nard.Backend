
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Infra;
using Nard.Entities.Core;

namespace Nard.Services.Infra.Abstract;

public interface IEntityService : IService<Entity>
{
    DataResult<List<RolePermission>> CollectionOfRolePermission(int rolePermission_Id, RolePermission rolePermission, UserCredit userCredit);

	DataResult<List<StaffPermission>> CollectionOfStaffPermission(int staffPermission_Id, StaffPermission staffPermission, UserCredit userCredit);
}
