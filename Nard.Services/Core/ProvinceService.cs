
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

public class ProvinceService : Service<Province>, IProvinceService
{
    public ProvinceService() : base()
    {
    }

    public override async Task<DataResult<Province>> SaveAttached(Province province, UserCredit userCredit)
    {
        return await province.SaveAttached(userCredit);
    }

    public DataResult<List<City>> CollectionOfCity(int province_Id, City city, UserCredit userCredit)
    {
        var procedureName = "[Core].[Province.CollectionOfCity]";

        return this.CollectionOf<City>(procedureName, 
                                                        new SqlParameter("@Id", province_Id), 
                                                        new SqlParameter("@jsonValue", city.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
