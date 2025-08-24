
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

public class RoleService : Service<Role>, IRoleService
{
    public RoleService() : base()
    {
    }

    public override async Task<DataResult<Role>> SaveAttached(Role role, UserCredit userCredit)
    {
        return await role.SaveAttached(userCredit);
    }

    public DataResult<List<RolePermission>> CollectionOfRolePermission(int role_Id, RolePermission rolePermission, UserCredit userCredit)
    {
        var procedureName = "[Core].[Role.CollectionOfRolePermission]";

        return this.CollectionOf<RolePermission>(procedureName, 
                                                        new SqlParameter("@Id", role_Id), 
                                                        new SqlParameter("@jsonValue", rolePermission.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<StaffRole>> CollectionOfStaffRole(int role_Id, StaffRole staffRole, UserCredit userCredit)
    {
        var procedureName = "[Core].[Role.CollectionOfStaffRole]";

        return this.CollectionOf<StaffRole>(procedureName, 
                                                        new SqlParameter("@Id", role_Id), 
                                                        new SqlParameter("@jsonValue", staffRole.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
