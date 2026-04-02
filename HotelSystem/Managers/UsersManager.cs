using HotelSystem.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HotelSystem.Managers
{
    public   class UsersManager
    {

        LoginDapper loginDapper;

        public UsersManager()
        {
             loginDapper = new LoginDapper();

        }
          public async Task<bool> CheckKitchenCradentials(string userName, string password)
        {
            var res= loginDapper.CheckKitchenCredentials(userName,password);
            return res;
        }
         public async Task<bool> CheckCradentials(string userName, string password)
        {
            var res =  loginDapper.CheckCredentials(userName,password);
            return res;
        }

        public void Dispose()
        {
            loginDapper.dispose();
           
        }
    }
}
