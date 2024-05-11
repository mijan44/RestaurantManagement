using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helper
{
    public static class AppConfigs
    {
        public static class InternalIdServer
        {
            public const string ValidAudience = "InternalIdServer:ValidAudience";
            public const string ValidIssuer = "InternalIdServer:ValidIssuer";
            public const string Secret = "InternalIdServer:Secret";
        }
    }
}
