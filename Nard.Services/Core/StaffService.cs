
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

public class StaffService : Service<Staff>, IStaffService
{
    public StaffService() : base()
    {
    }

    public override async Task<DataResult<Staff>> SaveAttached(Staff staff, UserCredit userCredit)
    {
        return await staff.SaveAttached(userCredit);
    }

    public DataResult<List<StaffPermission>> CollectionOfStaffPermission(int staff_Id, StaffPermission staffPermission, UserCredit userCredit)
    {
        var procedureName = "[Core].[Staff.CollectionOfStaffPermission]";

        return this.CollectionOf<StaffPermission>(procedureName, 
                                                        new SqlParameter("@Id", staff_Id), 
                                                        new SqlParameter("@jsonValue", staffPermission.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<StaffRole>> CollectionOfStaffRole(int staff_Id, StaffRole staffRole, UserCredit userCredit)
    {
        var procedureName = "[Core].[Staff.CollectionOfStaffRole]";

        return this.CollectionOf<StaffRole>(procedureName, 
                                                        new SqlParameter("@Id", staff_Id), 
                                                        new SqlParameter("@jsonValue", staffRole.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
