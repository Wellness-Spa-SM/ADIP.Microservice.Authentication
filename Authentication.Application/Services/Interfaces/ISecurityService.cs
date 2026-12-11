using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Application.Services.Interfaces
{
    public interface ISecurityService
    {
        long? Decode(string hashString);
        string Encode(long seqId);

        string? DecodeString(string hashedString, string prefix);
        string EncodeString(string actualString, string prefix);
    }
}
