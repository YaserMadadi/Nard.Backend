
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

public class MenuService : Service<Menu>, IMenuService
{
    public MenuService() : base()
    {
    }

    public override async Task<DataResult<Menu>> SaveAttached(Menu menu, UserCredit userCredit)
    {
        return await menu.SaveAttached(userCredit);
    }

    public DataResult<List<MenuItem>> CollectionOfMenuItem(int menu_Id, MenuItem menuItem, UserCredit userCredit)
    {
        var procedureName = "[App].[Menu.CollectionOfMenuItem]";

        return this.CollectionOf<MenuItem>(procedureName, 
                                                        new SqlParameter("@Id", menu_Id), 
                                                        new SqlParameter("@jsonValue", menuItem.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
