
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

public class IndustryService : Service<Industry>, IIndustryService
{
    public IndustryService() : base()
    {
    }

    public override async Task<DataResult<Industry>> SaveAttached(Industry industry, UserCredit userCredit)
    {
        return await industry.SaveAttached(userCredit);
    }

    public DataResult<List<Business>> CollectionOfBusiness(int industry_Id, Business business, UserCredit userCredit)
    {
        var procedureName = "[Core].[Industry.CollectionOfBusiness]";

        return this.CollectionOf<Business>(procedureName, 
                                                        new SqlParameter("@Id", industry_Id), 
                                                        new SqlParameter("@jsonValue", business.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<Testimonial>> CollectionOfTestimonial(int industry_Id, Testimonial testimonial, UserCredit userCredit)
    {
        var procedureName = "[Core].[Industry.CollectionOfTestimonial]";

        return this.CollectionOf<Testimonial>(procedureName, 
                                                        new SqlParameter("@Id", industry_Id), 
                                                        new SqlParameter("@jsonValue", testimonial.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
