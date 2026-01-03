using DL.Abstarct;
using DL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DL.Repository
{
    public class UserMgmtRepository:IUserRepoInterface
    {
        UserMgmtDbContext db = new UserMgmtDbContext();

        public List<UserDetail> GetAllUsers()
        {
            return db.UserDetails.ToList();
        }
    }
}
