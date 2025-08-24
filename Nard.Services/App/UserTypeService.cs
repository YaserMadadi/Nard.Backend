
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.App;
using Nard.Services.App.Actions;
using Nard.Services.App.Abstract;

namespace Nard.Services.App;

public class UserTypeService : Service<UserType>, IUserTypeService
{
    public UserTypeService() : base()
    {
    }

    public override async Task<DataResult<UserType>> SaveAttached(UserType userType, UserCredit userCredit)
    {
        return await userType.SaveAttached(userCredit);
    }

    public DataResult<List<MenuSection>> CollectionOfMenuSection(int userType_Id, MenuSection menuSection, UserCredit userCredit)
    {
        var procedureName = "[App].[UserType.CollectionOfMenuSection]";

        return this.CollectionOf<MenuSection>(procedureName, 
                                                        new SqlParameter("@Id", userType_Id), 
                                                        new SqlParameter("@jsonValue", menuSection.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
