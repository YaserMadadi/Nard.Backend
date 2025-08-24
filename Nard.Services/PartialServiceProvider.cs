using EssentialCore.Tools.Security.Service;
using Microsoft.Extensions.DependencyInjection;
using Nard.Services.PartialServices.App;
using Nard.Services.PartialServices.App.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nard.Services;
public static class PartialServiceProvider
{
    public static void Load(IServiceCollection services)
    {
        services.AddScoped<IMenuSectionServicePartial, MenuSectionServicePartial>();
    }
}
