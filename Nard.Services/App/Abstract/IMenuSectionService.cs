
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.App;

namespace Nard.Services.App.Abstract;

public interface IMenuSectionService : IService<MenuSection>
{
    DataResult<List<Menu>> CollectionOfMenu(int menu_Id, Menu menu, UserCredit userCredit);
}
