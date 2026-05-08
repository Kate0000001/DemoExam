using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp3
{
    public class Data
    {
        private readonly string connect = "Server=KATE\\SQLEXPRESS;Database=trashWB;Trusted_Connection=True;TrustServerCertificate=True";
        private readonly string authRequest = "select 1 from users where login=@login and password=@password";
        private readonly string UserInfo = "select id, role, surname, f_name, s_name from users where login=@login and password=@password";

        public string getConnect() => connect;
        public string getAuthRequest() => authRequest;

        public string getUserInfoRequest() => UserInfo;
    }
}
