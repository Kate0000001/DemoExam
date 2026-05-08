using bootsShop.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp3
{
    public class Service
    {
        private readonly sqlWork work;
        private User user;
        public Service(sqlWork work)
        {
            this.work = work;
        }

        public async Task<bool> authUser(string login, string password)
        {
            if (await work.authenticate(login, password))
            {
                user = await work.getUser(login, password);
                return true;
            }
            return false;
        }
        
        public string getSFS() => $"{user.surname} {user.f_name} {user.s_name}";
        public string getUserRole() => user.role;
    }
}
