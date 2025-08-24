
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

public class TestimonialService : Service<Testimonial>, ITestimonialService
{
    public TestimonialService() : base()
    {
    }

    public override async Task<DataResult<Testimonial>> SaveAttached(Testimonial testimonial, UserCredit userCredit)
    {
        return await testimonial.SaveAttached(userCredit);
    }

    
}
