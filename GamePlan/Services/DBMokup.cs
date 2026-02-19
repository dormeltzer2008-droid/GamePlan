using System.Collections.Generic;
using System.Linq;
using GamePlan.Models;

namespace GamePlan.Services
{
    public class DBMokup
    {
        private readonly List<AppUser> _users = new List<AppUser>();

        public DBMokup()
        {
            _users.Add(new AppUser { UserEmail = "admin@mail.com", UserPassword = "admin" });
            _users.Add(new AppUser { UserEmail = "a", UserPassword = "a" });
            _users.Add(new AppUser { UserEmail = "user2@mail.com", UserPassword = "pass2" });
        }

        public bool IsExist(string uEmail, string uPass)
        {
            return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
        }

        public AppUser? SignIn(string uEmail, string uPass)
        {
            return _users.FirstOrDefault(u => u.UserEmail == uEmail && u.UserPassword == uPass);
        }
    }
}
