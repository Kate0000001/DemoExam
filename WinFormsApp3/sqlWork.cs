using bootsShop.models;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Diagnostics;
using Microsoft.IdentityModel.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp3
{
    public class sqlWork
    {
        private readonly Data data;
        public sqlWork(Data data)
        {
            this.data = data;
        }

        private SqlConnection getConnection() => new SqlConnection(data.getConnect());
        private SqlCommand getCommand(string cmd, SqlConnection conn) => new SqlCommand(cmd, conn);



        public async Task<bool> authenticate(string login, string password)
        {
            using(SqlConnection conn = getConnection())
            {
                await conn.OpenAsync();
                using(SqlCommand com = getCommand(data.getAuthRequest(), conn))
                {
                    com.Parameters.AddWithValue("@login", login);
                    com.Parameters.AddWithValue("@password", password);

                    return await com.ExecuteScalarAsync() != null;
                }
            }
        }

        public async Task<User> getUser(string login, string password)
        {
            using(SqlConnection conn = getConnection())
            {
                await conn.OpenAsync();
                using (SqlCommand com = getCommand(data.getUserInfoRequest(), conn))
                {
                    com.Parameters.AddWithValue("@login", login);
                    com.Parameters.AddWithValue("@password", password);

                    using(var reader = await com.ExecuteReaderAsync())
                    {
                        if(await reader.ReadAsync())
                        {
                            return new User (
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetString(3),
                                reader.GetString(4)
                                );
                        }
                    }
                }
            }
            throw new Exception("ex");
        }
    }
}
