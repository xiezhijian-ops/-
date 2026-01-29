using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    public interface IUserService
    {
        public int AddUser(UserModel user);
        public int DeleteUser(int userId);

        public int EditUser(UserModel user);
        public List<UserModel> FindAllUser();
        public UserModel Login(string username, string password, bool IsChecked);
    }
}
