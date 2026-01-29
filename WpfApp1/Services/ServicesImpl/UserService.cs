using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.Services;
using WpfApp1.Models;
using WpfApp1.Repository;
using WpfApp1.Share;


namespace WpfApp1.Services.ServicesImpl
{
    public class UserService : IUserService

    {
        public int DeleteUser(int userId)
        {
            int nRet = 0;
            using (JccRepository hc = new JccRepository())
            {
                try
                {
                    hc.Users!.Remove(hc.Users.Where(u => u.UserId == userId).FirstOrDefault()!);
                    hc.SaveChanges();
                }
                catch (Exception ex)
                {

                }
            }
            return nRet;
        }

        public int AddUser(UserModel user)
        {
            int nRet = 0;
            // 创建数据访问对象
            using (JccRepository hc = new JccRepository())
            {
                try
                {
                    // 添加用户到数据集
                    hc.Users!.Add(user);
                    // 提交到数据库，返回受影响行数
                    nRet = hc.SaveChanges();
                }
                catch (Exception ex)
                {

                   
                }
            }
            return nRet;
        }

         public int EditUser(UserModel user)
        {
            int nRet = 0;
            using ( JccRepository hc=new JccRepository())
            {
                try
                {
                    hc.Users!.Update(user);
                    nRet = hc.SaveChanges();
                }
                catch (Exception ew)
                {

                    
                }
            }
            return nRet;
        }

        public List<UserModel> FindAllUser()
        {
            List<UserModel> data =new List<UserModel>();
            using (JccRepository hc=new JccRepository())
            {
                try
                {
                    data = hc.Users!.Select(u => u ).ToList();
                }
                catch (Exception ex)
                {

                }
            }
            return data;
        }

        public UserModel Login(string username, string password, bool IsChecked)
        {
            UserModel user = new UserModel();
            using (JccRepository hc=new JccRepository())
            {
                try
                {
                    var list = hc.Users!.Where(u => u.UserName == username && u.State == 1).ToList();
                    foreach (var item in list)
                    {
                        if(Cryptography.Decrypt(item.Password!)!=password)
                            list.Remove(item);
                        break;
                    }

                    if(list.Count>0)
                    {
                        var _user = list.FirstOrDefault();
                        if (_user != null)
                        {
                            user.UserId = _user.UserId;
                            user.UserName = _user.UserName;
                            user.Password = _user.Password;
                            user.UserIcon = _user.UserIcon;
                            user.State = _user.State;
                        }
                    }
                    else
                    {
                        return null;
                    }
                }
                catch (Exception ex)
                {

                    
                }
            }
            return user;
        }
    }
}
