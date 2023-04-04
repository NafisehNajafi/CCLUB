using CClub.API.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CClub.API.Services
{

   public interface IBaseInfoService
    {

        string GetMenu();
        string GetContent();


    }
    public class BaseInfoService : IBaseInfoService

    {
        private IConfiguration _config;

        public BaseInfoService(IConfiguration Config)
        {

            _config = Config;
        }

        public IDbConnection Connection
        {
            get
            {
                return new SqlConnection(_config.GetConnectionString("DefaultConnection"));
            }
        }




        public string GetMenu()  //AuthUsers authUser
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[gnr].[getMenu]";
                    con.Open();

                    var result = con.ExecuteScalar<string>(sQuery, commandType: CommandType.StoredProcedure);
                    return result.ToString();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public string GetContent()  //AuthUsers authUser
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[gnr].[getContent]";
                    con.Open();

                    var result = con.ExecuteScalar<string>(sQuery, commandType: CommandType.StoredProcedure);
                    return result.ToString();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        

    }
}

