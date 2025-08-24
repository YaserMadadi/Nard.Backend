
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

public class RolePermissionService : Service<RolePermission>, IRolePermissionService
{
    public RolePermissionService() : base()
    {
    }

    public override async Task<DataResult<RolePermission>> SaveAttached(RolePermission rolePermission, UserCredit userCredit)
    {
        return await rolePermission.SaveAttached(userCredit);
    }

    
}
