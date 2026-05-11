using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Application.Auth
{
    public record JwtResult(string AccessToken, DateTime ExpiresAtUtc);
}
