using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Enums
{
    public enum NETEnvironment
    {
        Local = 0,
        TestClub = 1,
        UatClub = 2,
        Production = 3,
        SandBox = 4,
        Development = 5, //Default in Asp Net
        Staging = 6, //Default in Asp Net
    }
}
