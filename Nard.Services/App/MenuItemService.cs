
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

public class MenuItemService : Service<MenuItem>, IMenuItemService
{
    public MenuItemService() : base()
    {
    }

    public override async Task<DataResult<MenuItem>> SaveAttached(MenuItem menuItem, UserCredit userCredit)
    {
        return await menuItem.SaveAttached(userCredit);
    }

    
}
