using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Application.Auth
{
    public class UserTokenModel
    {
        public string UserId { get; set; } = null!;
        public string Email { get; set; } = "";
        public string FullName { get; set; } = "";
        public IList<string> Roles { get; set; } = new List<string>();
    }
}
