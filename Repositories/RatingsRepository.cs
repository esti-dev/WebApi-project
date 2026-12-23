using Entities;
using Microsoft.Data.SqlClient;
using System.Data; 
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Repository
{
    public class RatingsRepository : IRatingsRepository
    {
        storeDBContext storeDBContext;
        IConfiguration configuration;
        public RatingsRepository(storeDBContext storeDBContext, IConfiguration configuration)
        {
            this.storeDBContext = storeDBContext;
            this.configuration = configuration;
        }
        public async Task Insert(Rating rating)
        {
            string connectionString = configuration.GetConnectionString("myConnectionString");
            string query = "INSERT INTO Ratings(host, method, path, referer, user_agent, record_date) " +
                           "VALUES (@host, @method, @path, @referer, @user_agent, @record_date)";

            using (SqlConnection cn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.Add("@host", SqlDbType.NVarChar, 50).Value = rating.Host;
                cmd.Parameters.Add("@method", SqlDbType.NChar, 10).Value = rating.Method;
                cmd.Parameters.Add("@path", SqlDbType.NVarChar, 50).Value = rating.Path;
                cmd.Parameters.Add("@referer", SqlDbType.NVarChar, 100).Value = rating.Referer;
                cmd.Parameters.Add("@user_agent", SqlDbType.NVarChar, -1).Value = rating.UserAgent;
                cmd.Parameters.Add("@record_date", SqlDbType.DateTime).Value = rating.RecordDate;

                cn.Open();
                cmd.ExecuteNonQuery();
                cn.Close();
            }
        }
    }
}
