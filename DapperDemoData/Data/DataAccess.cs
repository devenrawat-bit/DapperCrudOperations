using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoData.Data
{
    public class DataAccess:IDataAccess
    {
        private readonly IConfiguration _config;
        public DataAccess(IConfiguration config)
        {
            _config = config;
        }

        //interface definition for getting data from database
        public async Task<IEnumerable<T>> GetData<T,P> (string query, P parameters, string connectionId="DevenDB")
        {
            using IDbConnection connection =new SqlConnection(_config.GetConnectionString(connectionId)
                );
            return await connection.QueryAsync<T>(query, parameters);
        }


        //interface definition for saving data to database
        public async Task SaveData<P>(string query, P parameters, string connectionId = "DevenDB")
        {
            using IDbConnection connection = new SqlConnection(_config.GetConnectionString(connectionId)
                );
             await connection.ExecuteAsync(query, parameters); //this will save the changes in the database 
        }
    }
}
