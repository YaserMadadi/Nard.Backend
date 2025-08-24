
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

public class StaffRoleSuspensionService : Service<StaffRoleSuspension>, IStaffRoleSuspensionService
{
    public StaffRoleSuspensionService() : base()
    {
    }

    public override async Task<DataResult<StaffRoleSuspension>> SaveAttached(StaffRoleSuspension staffRoleSuspension, UserCredit userCredit)
    {
        return await staffRoleSuspension.SaveAttached(userCredit);
    }

    public DataResult<List<StaffRoleSuspensionResolve>> CollectionOfStaffRoleSuspensionResolve(int staffRoleSuspension_Id, StaffRoleSuspensionResolve staffRoleSuspensionResolve, UserCredit userCredit)
    {
        var procedureName = "[Core].[StaffRoleSuspension.CollectionOfStaffRoleSuspensionResolve]";

        return this.CollectionOf<StaffRoleSuspensionResolve>(procedureName, 
                                                        new SqlParameter("@Id", staffRoleSuspension_Id), 
                                                        new SqlParameter("@jsonValue", staffRoleSuspensionResolve.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
