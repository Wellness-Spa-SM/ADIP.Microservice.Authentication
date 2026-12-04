using Authentication.Domain.Models.Complex;
using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Domain.Interfaces
{
    public interface IServerManager
    {
        SecurityDeviceDetails GetSecurityDeviceDetails();
    }
}
