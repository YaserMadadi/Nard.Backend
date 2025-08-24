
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

public class StaffRoleService : Service<StaffRole>, IStaffRoleService
{
    public StaffRoleService() : base()
    {
    }

    public override async Task<DataResult<StaffRole>> SaveAttached(StaffRole staffRole, UserCredit userCredit)
    {
        return await staffRole.SaveAttached(userCredit);
    }

    public DataResult<List<StaffRoleSuspension>> CollectionOfStaffRoleSuspension(int staffRole_Id, StaffRoleSuspension staffRoleSuspension, UserCredit userCredit)
    {
        var procedureName = "[Core].[StaffRole.CollectionOfStaffRoleSuspension]";

        return this.CollectionOf<StaffRoleSuspension>(procedureName, 
                                                        new SqlParameter("@Id", staffRole_Id), 
                                                        new SqlParameter("@jsonValue", staffRoleSuspension.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
