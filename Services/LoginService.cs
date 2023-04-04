using CClub.API.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Data;
using Dapper;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CCLUB.API.Services
{
    public interface ILoginService
    {

        string CustControl(string custphone);
        //string ControlValidPhone(string MobileNo);
        string UpdatePassword(string MobileNo, int Password);

    }

    public class LoginService : ILoginService
    {

        private IConfiguration _config;

        public LoginService(IConfiguration Config)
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




        public string CustControl( string custphone)  //AuthUsers authUser
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[gnr].[GetCustConfirm]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@phone", custphone);


                    var result = con.ExecuteScalar<string>(sQuery, param, commandType: CommandType.StoredProcedure);
                    return result.ToString();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public string UpdatePassword(string MobileNo,int Password)  //AuthUsers authUser
        {
            try
            {
                using (IDbConnection con = Connection)
                {

                    string sQuery = "[sms].[UpdatePassword]";
                    con.Open();

                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MobileNo", MobileNo);
                    param.Add("@Password", Password);



                    var result = con.ExecuteScalar<string>(sQuery, param, commandType: CommandType.StoredProcedure);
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
