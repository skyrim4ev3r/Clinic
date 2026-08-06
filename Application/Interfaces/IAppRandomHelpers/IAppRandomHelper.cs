using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IAppRandomHelpers
{
    public interface IAppRandomHelper
    {
        string GetRandomString(int len);
    }
}
