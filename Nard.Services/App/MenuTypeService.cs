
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

public class MenuTypeService : Service<MenuType>, IMenuTypeService
{
    public MenuTypeService() : base()
    {
    }

    public override async Task<DataResult<MenuType>> SaveAttached(MenuType menuType, UserCredit userCredit)
    {
        return await menuType.SaveAttached(userCredit);
    }

    public DataResult<List<MenuSection>> CollectionOfMenuSection(int menuType_Id, MenuSection menuSection, UserCredit userCredit)
    {
        var procedureName = "[App].[MenuType.CollectionOfMenuSection]";

        return this.CollectionOf<MenuSection>(procedureName, 
                                                        new SqlParameter("@Id", menuType_Id), 
                                                        new SqlParameter("@jsonValue", menuSection.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
