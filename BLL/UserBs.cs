using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BLL
{
    public class UserBs
    {
        private UserDb objDB;

        public UserBs()
        {
            objDB = new UserDb();
        }

        public IEnumerable<User> GetAll()
        {
            return objDB.GetAll();
        }

        public User GetByUserNamePassword(string username, string password)
        {
            return objDB.GetByUserNamePassword(username, password);
        }

        public User GetById(long Id)
        {
            return objDB.GetById(Id);
        }

        public void Insert(User user)
        {
            objDB.Insert(user);
        }

        public void Update(User user)
        {
            objDB.Update(user);
        }
        
        public void Delete(long Id)
        {
            objDB.Delete(Id);
        }
        
        public string GetPassword(long id)
        {
            string password = objDB.GetPassword(id);// db.Users.Find(id);
            return password;
        }

        public int ChangePassword(long userID, string oldPassword, string newPassword)
        {
            return objDB.ChangePassword(userID, oldPassword, newPassword);
        }
    }
}
