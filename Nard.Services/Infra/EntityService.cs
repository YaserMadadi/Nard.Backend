
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Infra;
using Nard.Services.Infra.Actions;
using Nard.Services.Infra.Abstract;
using Nard.Entities.Core;

namespace Nard.Services.Infra;

public class EntityService : Service<Entity>, IEntityService
{
    public EntityService() : base()
    {
    }

    public override async Task<DataResult<Entity>> SaveAttached(Entity entity, UserCredit userCredit)
    {
        return await entity.SaveAttached(userCredit);
    }

    public DataResult<List<RolePermission>> CollectionOfRolePermission(int entity_Id, RolePermission rolePermission, UserCredit userCredit)
    {
        var procedureName = "[Infra].[Entity.CollectionOfRolePermission]";

        return this.CollectionOf<RolePermission>(procedureName, 
                                                        new SqlParameter("@Id", entity_Id), 
                                                        new SqlParameter("@jsonValue", rolePermission.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<StaffPermission>> CollectionOfStaffPermission(int entity_Id, StaffPermission staffPermission, UserCredit userCredit)
    {
        var procedureName = "[Infra].[Entity.CollectionOfStaffPermission]";

        return this.CollectionOf<StaffPermission>(procedureName, 
                                                        new SqlParameter("@Id", entity_Id), 
                                                        new SqlParameter("@jsonValue", staffPermission.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
