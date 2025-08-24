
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

public class MenuSectionService : Service<MenuSection>, IMenuSectionService
{
    public MenuSectionService() : base()
    {
    }

    public override async Task<DataResult<MenuSection>> SaveAttached(MenuSection menuSection, UserCredit userCredit)
    {
        return await menuSection.SaveAttached(userCredit);
    }

    public DataResult<List<Menu>> CollectionOfMenu(int menuSection_Id, Menu menu, UserCredit userCredit)
    {
        var procedureName = "[App].[MenuSection.CollectionOfMenu]";

        return this.CollectionOf<Menu>(procedureName, 
                                                        new SqlParameter("@Id", menuSection_Id), 
                                                        new SqlParameter("@jsonValue", menu.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
