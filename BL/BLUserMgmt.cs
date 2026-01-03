using DL.Model;
using DL.Repository;

namespace BL
{
    public class BLUserMgmt
    {
        UserMgmtRepository _repo = new UserMgmtRepository();

        public bool UserAuthenitication(UserDetail userDetail)
        {
            string verifyUser = string.Empty;
           var verifiedUser= _repo.GetAllUsers().FirstOrDefault(u => u.UserID == userDetail.UserID && u.Password == userDetail.Password);
            if (verifiedUser!=null)
                return true;
            else return false;
        }

    }
}
