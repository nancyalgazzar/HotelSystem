using Dapper;
using Microsoft.Data.SqlClient;

using System.Data.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace HotelSystem.Context
{
    public class LoginDapper
    {
        static DbConnection CN;
        public LoginDapper()
        {
            CN = new SqlConnection("Data Source=.;Initial Catalog=HotelLogIn;Integrated Security=True;Encrypt=false");
        }
      
        public bool CheckCredentials(string username, string password)
        {

            try
            {
                return CN.QueryFirstOrDefault<bool>("[checkCredentials]", new { UserName = username, Password = password });
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
            return false;
        }
        public bool CheckKitchenCredentials(string username, string password)
        {

            try
            {
                return CN.QueryFirstOrDefault<bool>("[CheckKitchenCredentials]", new { UserName = username, Password = password});
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
            }
            return false;
        }
        public void dispose()
        {
            CN?.Dispose();
        }
    }
}
