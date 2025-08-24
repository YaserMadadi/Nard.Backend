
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

public class CityService : Service<City>, ICityService
{
    public CityService() : base()
    {
    }

    public override async Task<DataResult<City>> SaveAttached(City city, UserCredit userCredit)
    {
        return await city.SaveAttached(userCredit);
    }

    public DataResult<List<Business>> CollectionOfBusiness(int city_Id, Business business, UserCredit userCredit)
    {
        var procedureName = "[Core].[City.CollectionOfBusiness]";

        return this.CollectionOf<Business>(procedureName, 
                                                        new SqlParameter("@Id", city_Id), 
                                                        new SqlParameter("@jsonValue", business.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessBranch>> CollectionOfBusinessBranch(int city_Id, BusinessBranch businessBranch, UserCredit userCredit)
    {
        var procedureName = "[Core].[City.CollectionOfBusinessBranch]";

        return this.CollectionOf<BusinessBranch>(procedureName, 
                                                        new SqlParameter("@Id", city_Id), 
                                                        new SqlParameter("@jsonValue", businessBranch.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
