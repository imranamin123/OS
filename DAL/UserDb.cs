using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data.Entity;

namespace DAL
{
    public class UserDb
    {
        private OSDBContext db;

        public UserDb()
        {
            db = new OSDBContext();
        }

        public IEnumerable<User> GetAll()
        {
            return db.Users.ToList();
        }

        public User GetByUserNamePassword(string username, string password)
        {
            return db.Users.Where(x => x.username.Trim().ToLower() == username.Trim().ToLower() &&  x.password.Trim().ToLower() == password.Trim().ToLower()).FirstOrDefault();
        }

        public User GetById(long id)
        {
            return db.Users.Find(id);
        }

        public void Insert(User user)
        {
            db.Users.Add(user);
            Save();
        }

        public void Update(User user)
        {
            db.Entry(user).State = EntityState.Modified;
            Save();
        }

        public void Delete(long id)
        {
            User user = db.Users.Find(id);
            db.Users.Remove(user);
            Save();
        }
        public void Save()
        {
            db.SaveChanges();
        }
        public string GetPassword(long id)
        {
            User user = db.Users.Find(id);
            if(user!= null)
            {
                return user.password;
            }
            return string.Empty;
        }

        public int ChangePassword(long userID, string oldPassword, string newPassword)
        {
            try
            {
                int HttpStatusCode; // Ok = 200
                var user = db.Users.Where(u => u.Id == userID).FirstOrDefault();
                if (user != null)
                {
                    if (user.password != oldPassword)
                    {
                        
                        HttpStatusCode = 401; //   Unauthorized = 401
                    }
                    else
                    {
                        user.password = newPassword;
                        db.Entry(user).State = EntityState.Modified;
                        Save();
                        HttpStatusCode = 200;
                    }
                }
                else
                {
                    HttpStatusCode = 400; //BadRequest = 400
                }
                return HttpStatusCode;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
