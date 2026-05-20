using Azure.Core;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Microsoft.CodeAnalysis.Elfie.Model.Structures;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using Microsoft.Win32;
using Mono.TextTemplating;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using NuGet.Common;
using NuGet.Packaging;
using OfficeOpenXml;
using System;
using System;
using System.Data;
using System.Drawing;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Numerics;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using UIHis_Api.Controllers;
using UIHis_Hapis_API.Models;
using UIHisApi.Areas.Farmer_User.Models;
using UIHisApi.Areas.Ho_Activities.Models;
using UIHisApi.Controllers;
using UIHisApi.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;
using static UIHis_Api.Controllers.AdminApiController;
using State = UIHis_Hapis_API.Models.State;





namespace UIHis_Hapis_API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    //[ServiceFilter(typeof(ValidateJwtTokenAttribute))]
    public class UIHisController : ControllerBase
    {
        sample samp;
        Bendata bdata; 
        SqlConnection cons;
        DataSet ds = new DataSet();
        SqlCommandBuilder cmdbldr;
        //Random r = new Random();
        string numberpattern = "^[0-9]+$";
        string charactersPattern = "^[A-Za-z ]+$";
        string alphnumeric = "^[A-Za-z0-9 ]+$";
        string specialcharspattern = @"^[A-Za-z0-9./():+=\-@ ]+$";
        public const string IPAddress = "^[0-9.]+$";
        DataTable year;
        private hoHomeContext cxt;
        login log ;
        backlog blog;
        Filing file;
        Targets target;


        private readonly IConfiguration _configuration;
        public UIHisController(IConfiguration configuration)
        {
            _configuration = configuration;
            samp = new sample(configuration);
            bdata = new Bendata(configuration);
            cxt = new hoHomeContext(configuration);
            log = new login(configuration);
            blog = new backlog(configuration);
            file = new Filing(configuration);
            target = new Targets(configuration);

        }

        private void ConnectionOpen(string p)
        {
            int years, s1;
            if (DateTime.Today.Month >= 4)
                years = Convert.ToInt32(DateTime.Today.Year);
            else
                years = Convert.ToInt32(DateTime.Today.Year - 1);

            s1 = Convert.ToInt32(years.ToString().Substring(2, 2));
            

            //using var con = new SqlConnection("Data Source=.; Initial Catalog=PmksyOrissa;Integrated Security=True;Trusted_Connection=True;");
            try
            {if(s1>=25)
                { 
                int r = Convert.ToInt32(p);
                switch (r)
                {
                    case 0: cons = new SqlConnection(_configuration.GetConnectionString("uih0")); break;
                    case 1: cons = new SqlConnection(_configuration.GetConnectionString("uih1")); break;
                    case 2: cons = new SqlConnection(_configuration.GetConnectionString("uih2")); break;
                    case 3: cons = new SqlConnection(_configuration.GetConnectionString("uih3")); break;
                    case 4: cons = new SqlConnection(_configuration.GetConnectionString("uih4")); break;
                    case 5: cons = new SqlConnection(_configuration.GetConnectionString("uih5")); break;
                    case 6: cons = new SqlConnection(_configuration.GetConnectionString("uih6")); break;
                    case 7: cons = new SqlConnection(_configuration.GetConnectionString("uih7")); break;
                    case 8: cons = new SqlConnection(_configuration.GetConnectionString("uih8")); break;
                    case 9: cons = new SqlConnection(_configuration.GetConnectionString("uih9")); break;
                    case 10: cons = new SqlConnection(_configuration.GetConnectionString("uih10")); break;
                    case 11: cons = new SqlConnection(_configuration.GetConnectionString("uih11")); break;
                    case 12: cons = new SqlConnection(_configuration.GetConnectionString("uih12")); break;
                    case 13: cons = new SqlConnection(_configuration.GetConnectionString("uih13")); break;
                    case 14: cons = new SqlConnection(_configuration.GetConnectionString("uih14")); break;
                    case 15: cons = new SqlConnection(_configuration.GetConnectionString("uih15")); break;
                    case 16: cons = new SqlConnection(_configuration.GetConnectionString("uih16")); break;
                    case 17: cons = new SqlConnection(_configuration.GetConnectionString("uih17")); break;
                    case 18: cons = new SqlConnection(_configuration.GetConnectionString("uih18")); break;
                    case 19: cons = new SqlConnection(_configuration.GetConnectionString("uih19")); break;
                    case 20: cons = new SqlConnection(_configuration.GetConnectionString("uih20")); break;
                    case 21: cons = new SqlConnection(_configuration.GetConnectionString("uih21")); break;
                    case 22: cons = new SqlConnection(_configuration.GetConnectionString("uih22")); break;
                    case 23: cons = new SqlConnection(_configuration.GetConnectionString("uih23")); break;
                    case 24: cons = new SqlConnection(_configuration.GetConnectionString("uih24")); break;
                    case 25: cons = new SqlConnection(_configuration.GetConnectionString("uih25")); break;
                    case 26: cons = new SqlConnection(_configuration.GetConnectionString("uih26")); break;
                    case 27: cons = new SqlConnection(_configuration.GetConnectionString("uih27")); break;
                    case 28: cons = new SqlConnection(_configuration.GetConnectionString("uih28")); break;
                    case 29: cons = new SqlConnection(_configuration.GetConnectionString("uih29")); break;
                    case 30: cons = new SqlConnection(_configuration.GetConnectionString("uih30")); break;
                    case 31: cons = new SqlConnection(_configuration.GetConnectionString("uih31")); break;
                    case 32: cons = new SqlConnection(_configuration.GetConnectionString("uih32")); break;
                    case 33: cons = new SqlConnection(_configuration.GetConnectionString("uih33")); break;
                    case 34: cons = new SqlConnection(_configuration.GetConnectionString("uih34")); break;
                    case 35: cons = new SqlConnection(_configuration.GetConnectionString("uih35")); break;
                    case 36: cons = new SqlConnection(_configuration.GetConnectionString("uih36")); break;
                    case 37: cons = new SqlConnection(_configuration.GetConnectionString("uih37")); break;
                    case 38: cons = new SqlConnection(_configuration.GetConnectionString("uih38")); break;
                    case 39: cons = new SqlConnection(_configuration.GetConnectionString("uih39")); break;
                    case 40: cons = new SqlConnection(_configuration.GetConnectionString("uih40")); break;
                    case 41: cons = new SqlConnection(_configuration.GetConnectionString("uih41")); break;
                    case 42: cons = new SqlConnection(_configuration.GetConnectionString("uih42")); break;
                    case 43: cons = new SqlConnection(_configuration.GetConnectionString("uih43")); break;
                }
                }
            else
                {
                    int r = Convert.ToInt32(p);
                    switch (r)
                    {
                        case 0: cons = new SqlConnection(_configuration.GetConnectionString("olduih0")); break;
                        case 1: cons = new SqlConnection(_configuration.GetConnectionString("olduih1")); break;
                        case 2: cons = new SqlConnection(_configuration.GetConnectionString("olduih2")); break;
                        case 3: cons = new SqlConnection(_configuration.GetConnectionString("olduih3")); break;
                        case 4: cons = new SqlConnection(_configuration.GetConnectionString("olduih4")); break;
                        case 5: cons = new SqlConnection(_configuration.GetConnectionString("olduih5")); break;
                        case 6: cons = new SqlConnection(_configuration.GetConnectionString("olduih6")); break;
                        case 7: cons = new SqlConnection(_configuration.GetConnectionString("olduih7")); break;
                        case 8: cons = new SqlConnection(_configuration.GetConnectionString("olduih8")); break;
                        case 9: cons = new SqlConnection(_configuration.GetConnectionString("olduih9")); break;
                        case 10: cons = new SqlConnection(_configuration.GetConnectionString("olduih10")); break;
                        case 11: cons = new SqlConnection(_configuration.GetConnectionString("olduih11")); break;
                        case 12: cons = new SqlConnection(_configuration.GetConnectionString("olduih12")); break;
                        case 13: cons = new SqlConnection(_configuration.GetConnectionString("olduih13")); break;
                        case 14: cons = new SqlConnection(_configuration.GetConnectionString("olduih14")); break;
                        case 15: cons = new SqlConnection(_configuration.GetConnectionString("olduih15")); break;
                        case 16: cons = new SqlConnection(_configuration.GetConnectionString("olduih16")); break;
                        case 17: cons = new SqlConnection(_configuration.GetConnectionString("olduih17")); break;
                        case 18: cons = new SqlConnection(_configuration.GetConnectionString("olduih18")); break;
                        case 19: cons = new SqlConnection(_configuration.GetConnectionString("olduih19")); break;
                        case 20: cons = new SqlConnection(_configuration.GetConnectionString("olduih20")); break;
                        case 21: cons = new SqlConnection(_configuration.GetConnectionString("olduih21")); break;
                        case 22: cons = new SqlConnection(_configuration.GetConnectionString("olduih22")); break;
                        case 23: cons = new SqlConnection(_configuration.GetConnectionString("olduih23")); break;
                        case 24: cons = new SqlConnection(_configuration.GetConnectionString("olduih24")); break;
                        case 25: cons = new SqlConnection(_configuration.GetConnectionString("olduih25")); break;
                        case 26: cons = new SqlConnection(_configuration.GetConnectionString("olduih26")); break;
                        case 27: cons = new SqlConnection(_configuration.GetConnectionString("olduih27")); break;
                        case 28: cons = new SqlConnection(_configuration.GetConnectionString("olduih28")); break;
                        case 29: cons = new SqlConnection(_configuration.GetConnectionString("olduih29")); break;
                        case 30: cons = new SqlConnection(_configuration.GetConnectionString("olduih30")); break;
                        case 31: cons = new SqlConnection(_configuration.GetConnectionString("olduih31")); break;
                        case 32: cons = new SqlConnection(_configuration.GetConnectionString("olduih32")); break;
                        case 33: cons = new SqlConnection(_configuration.GetConnectionString("olduih33")); break;
                        case 34: cons = new SqlConnection(_configuration.GetConnectionString("olduih34")); break;
                        case 35: cons = new SqlConnection(_configuration.GetConnectionString("olduih35")); break;
                        case 36: cons = new SqlConnection(_configuration.GetConnectionString("olduih36")); break;
                        case 37: cons = new SqlConnection(_configuration.GetConnectionString("olduih37")); break;
                        case 38: cons = new SqlConnection(_configuration.GetConnectionString("olduih38")); break;
                        case 39: cons = new SqlConnection(_configuration.GetConnectionString("olduih39")); break;
                        case 40: cons = new SqlConnection(_configuration.GetConnectionString("olduih40")); break;
                        case 41: cons = new SqlConnection(_configuration.GetConnectionString("olduih41")); break;
                        case 42: cons = new SqlConnection(_configuration.GetConnectionString("olduih42")); break;
                        case 43: cons = new SqlConnection(_configuration.GetConnectionString("olduih43")); break;
                    }
                    }
            }
            catch (SqlException)
            {

            }
        }




        private static String sha256_hash(String value)
        {
            StringBuilder Sb = new StringBuilder();

            using (SHA256 hash = SHA256Managed.Create())
            {
                Encoding enc = Encoding.UTF8;
                Byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (Byte b in result)
                    Sb.Append(b.ToString("x2"));
            }

            return Sb.ToString();
        }
        private string tablename(string statecd, string yearcode, string distcd)
        {
            string stname, year;

            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }

            year = yearcode + (Convert.ToInt32(yearcode) + 1).ToString();

            return stname + "_bm" + year ;
        }

        private string tablenames_sch(string regno,string year)
        {

            string stname, yearcd, statecd, distcd;

            yearcd = year;
            statecd = regno.Substring(3, 2);
            distcd = regno.Substring(5, 2);

            int yr1 = Convert.ToInt32(yearcd);
            int yr2 = yr1 + 1;

            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }


            year = Convert.ToString(yr1) + Convert.ToString(yr2);

            return stname + "_Sch" + year ;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<CropSubDet> GetCropSubDet(string compTypecode, string compCode, string SubcompCode, string cropitem, string year, string kon)
        {
            ConnectionOpen(kon);
            List<CropSubDet> lstcropSubDet = new List<CropSubDet>();
            SqlCommand cmd = new SqlCommand("SELECT pb_npb,input_required,land_eligibility,unit_code FROM subsidy_master_ap10 WHERE component_type_code='" + compTypecode + "' AND component_code='" + compCode + "' AND sub_component_code='" + SubcompCode + "' AND crop_item_code='" + cropitem + "' AND year_code='" + year + "' ", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                CropSubDet cropSubDet = new CropSubDet();
                cropSubDet.unit_code = dr["unit_code"].ToString();
                cropSubDet.land_eligibility = dr["land_eligibility"].ToString();
                cropSubDet.pb_npb = dr["pb_npb"].ToString();
                cropSubDet.input_required = dr["input_required"].ToString();
                lstcropSubDet.Add(cropSubDet);
            }
            return lstcropSubDet;


        }


        private string tablenames(string regno)
        {

            string stname, year, yearcd, statecd, distcd;

            yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            statecd = regno.Substring(3, 2);
            distcd = regno.Substring(5, 2);

            int yr1 = Convert.ToInt32(yearcd);
            int yr2 = yr1 + 1;

            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }


            year = Convert.ToString(yr1) + Convert.ToString(yr2);

            return stname + "_bm" + year ;
        }
        private string tablenames(string regno,string year)
        {

            string stname, yearcd, statecd, distcd;

            yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            statecd = regno.Substring(3, 2);
            distcd = regno.Substring(5, 2);

            int yr1 = Convert.ToInt32(yearcd);
            int yr2 = yr1 + 1;

            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }


            year = Convert.ToString(yr1) + Convert.ToString(yr2);

            return stname + "_bm" + year ;
        }
        private string tabnameforws(string regno)
        {
            string stname, yearcd, statecd, distcd;
            string s1 = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            yearcd = s1 + (Convert.ToInt32(s1) + 1);
            yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            statecd = regno.Substring(3, 2);
            distcd = regno.Substring(5, 2);

            int yr1 = Convert.ToInt32(yearcd);
            int yr2 = yr1 + 1;

            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }
            return stname + "_ws" + yearcd ;
            //return "UIHis_Sch" + yearcd ;
        }
        private string tablenamesch(string state, string district, string year)
        {
            string stname, yearcd, statecd, distcd;
            statecd = state;
            distcd = district;
            year = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            yearcd = year + (Convert.ToInt32(year) + 1).ToString();

            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }


            return stname + "_Sch" + yearcd ;
        }
        private string checktable(string tabname, string kon)
        {

            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmdben = new SqlCommand(" SELECT * FROM sys.tables WHERE name = '" + tabname + "' AND schema_id = SCHEMA_ID('dbo')", cons);
            cons.Open();
            SqlDataReader dr = cmdben.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;

        }


        [HttpGet]
        [Route("[action]")]
        public string GenerateToken(string UserName, string adminid, string roles)
        {
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["JwtSettings:SecretKey"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, UserName),
            new Claim(ClaimTypes.NameIdentifier, adminid),
        };


            claims.Add(new Claim(ClaimTypes.Role, roles));


            var token = new JwtSecurityToken(
                _configuration["JwtSettings:Issuer"],
                _configuration["JwtSettings:Audience"],
                claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:DurationInMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }





        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        //[HttpPost("refresh")]
        //public IActionResult RefreshToken(string refreshToken,string UserName,string id,string roles)
        //{
        //    // Check if the refresh token is valid (e.g., by looking it up in a database)
        //    if (IsValidRefreshToken(refreshToken))
        //    {

        //        //// Generate a new access token with the desired claims and expiration
        //        //var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes("YourSecretKeyHere"));
        //        //var tokenDescriptor = new SecurityTokenDescriptor
        //        //{
        //        //    Subject = new ClaimsIdentity(new Claim[]
        //        //    {
        //        //new Claim(ClaimTypes.Name, "exampleuser")
        //        //    }),
        //        //    Expires = DateTime.UtcNow.AddMinutes(15), // Access token expiration
        //        //    SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature)
        //        //};

        //        //var tokenHandler = new JwtSecurityTokenHandler();
        //        //var token = tokenHandler.CreateToken(tokenDescriptor);

        //        return Ok(new
        //        {
        //            token = GenerateToken(UserName, id, roles);
        //        }



        //    else
        //    {
        //        return BadRequest("Invalid refresh token");
        //    }
        //}

        private bool IsValidRefreshToken(string refreshToken, string kon)
        {
            bool valid = false;
            ConnectionOpen(kon);
            SqlCommand cmd = new SqlCommand("select * from RefreshToken where RefreshToken = '" + refreshToken + "'", cons);
            cons.Open();
            int i = cmd.ExecuteNonQuery();
            if (i == 1)
            {
                valid = true;
            }
            return valid;
        }

        //private string GenerateToken(string username)
        //{
        //    var tokenhandler = new JwtSecurityTokenHandler();
        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:key"]));
        //    var credentials  = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
        //    var claims = new[]
        //    {
        //        new Claim(ClaimTypes.Email, username),
        //        new Claim("companyname","UIHis")
        //    };
        //    var token = new JwtSecurityToken(
        //        issuer: _configuration["Jwt:Issuer"],
        //        audience : _configuration["Jwt:Audience"],
        //        claims,
        //        expires :DateTime.Now.AddDays(1),
        //        signingCredentials : credentials

        //        );
        //    return tokenhandler.WriteToken(token);
        //}
        
        [HttpPost]
        [Route("[action]")]
        public IEnumerable<GetHNLoginData> checkcredentials(UIHisLogin UIHisLogin)
        {
            ConnectionOpen(UIHisLogin.kon);
            string pwd = "";
            string kak = UIHisLogin.hiddensalt;
            List<GetHNLoginData> lstgetlogindata = new List<GetHNLoginData>();
            SqlCommand cmd = new SqlCommand("select password from login where user_id=@UserID", cons);
            cmd.Parameters.AddWithValue("@UserID", UIHisLogin.username);
            cons.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                pwd = rdr[0].ToString();
            }
            cons.Close();
            string epwd = UIHisLogin.password;
            string eepwd = sha256_hash(epwd + kak);
            string eepwd1 = sha256_hash(pwd + kak);
            if (eepwd == epwd || eepwd1 == epwd)
            {
                SqlCommand command = new SqlCommand("select login.dept_code,login.scheme_code,login.level_code,login.role_code,adh_code,ho_code,Role_user.Role_name,state_code,district_code,mandal_code,panchayat_code,reg_code,user_id,user_name,Roles_Access.access_page,scheme from login Inner Join Role_user on login.level_code=Role_user.Level_id and login.role_code=Role_user.Role_id INNER JOIN Roles_Access on login.dept_code=Roles_Access.dept_code and login.scheme_code=Roles_Access.scheme_code and login.level_code=Roles_Access.level_code and login.role_code=Roles_Access.role_code where user_id='" + UIHisLogin.username + "' and Approval is NULL", cons);
                cons.Open();
                SqlDataReader dr = command.ExecuteReader();
                while (dr.Read())
                {
                    GetHNLoginData getHNLoginData = new GetHNLoginData();
                    getHNLoginData.dept_code = dr["dept_code"].ToString();
                    getHNLoginData.scheme_code = dr["scheme_code"].ToString();
                    getHNLoginData.level_code = dr["level_code"].ToString();
                    getHNLoginData.role_code = dr["role_code"].ToString();
                    getHNLoginData.adh_code = dr["adh_code"].ToString();
                    getHNLoginData.ho_code = dr["ho_code"].ToString();
                    getHNLoginData.Role_Name = dr["Role_Name"].ToString();
                    getHNLoginData.state_code = dr["state_code"].ToString();
                    getHNLoginData.district_code = dr["district_code"].ToString();
                    getHNLoginData.mandal_code = dr["mandal_code"].ToString();
                    getHNLoginData.Panchayat_code = dr["Panchayat_code"].ToString();
                    getHNLoginData.reg_code = dr["reg_code"].ToString();
                    getHNLoginData.user_id = dr["user_id"].ToString();
                    getHNLoginData.user_name = dr["user_name"].ToString();


                    if (getHNLoginData.level_code == "02" && getHNLoginData.role_code == "10")
                    {
                        getHNLoginData.access_page = "Admin";
                    }
                    else if (getHNLoginData.level_code == "04" && getHNLoginData.role_code == "01")
                    {
                        getHNLoginData.access_page = "Block";
                    }
                    else if (getHNLoginData.level_code == "03" && getHNLoginData.role_code == "01")
                    {
                        getHNLoginData.access_page = "District";
                    }
                
                    getHNLoginData.JWT = GenerateToken(UIHisLogin.username, getHNLoginData.user_id, getHNLoginData.Role_Name); ;
                    getHNLoginData.refreshToken = GenerateRefreshToken();
                    getHNLoginData.scheme = dr["scheme"].ToString();

                    Response.Cookies.Append("X-Refresh-Token", getHNLoginData.refreshToken, new CookieOptions() { HttpOnly = true, SameSite = SameSiteMode.Strict, Secure = true, Expires = DateTime.Now.AddMinutes(10) });
                    Response.Cookies.Append("X-UserName", getHNLoginData.user_id, new CookieOptions() { HttpOnly = true, SameSite = SameSiteMode.Strict, Secure = true, Expires = DateTime.Now.AddMinutes(10), });

                    lstgetlogindata.Add(getHNLoginData);

                }
            }
            else
            {

            }
            return lstgetlogindata;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<string> Getotp(string userid)
        {

            string otp= GenerateOtp();

            string txtMsg = "Dear Farmer, \n\nYour OTP to  Register / Login  into UIHortIS Portal is " + otp+ "  .\nHSHD";

            string mob = System.Uri.EscapeDataString(userid);
            string userId = "HORHRY";//
            //	string authCode = "Hshda@2019";
            string serverResponse="";
            try
            {
                if (userid.Length == 10)
                {
                    //HttpWebRequest request = (HttpWebRequest)WebRequest.Create("http://sms.vinaytraders.co.in/app/smsapi/index.php?key=611a20ba76289&type=Unicode&contacts=" + userid + "&senderid=HORHRY&peid=1201162788109739995&templateid=1207165718318521595&msg=" + txtMsg);
                    //WebResponse response = request.GetResponse();
                    //serverResponse = ((HttpWebResponse)response).StatusDescription;   

                    using HttpClient client = new HttpClient();
                    //serverResponse = await client.GetStringAsync("https://sms.vinaytraders.co.in/app/smsapi/index.php?key=611a20ba76289&type=Text&contacts=" + userid + "&senderid=HORHRY&peid=1201162788109739995&templateid=1207174931236717651&msg=" + txtMsg);
                        serverResponse = await client.GetStringAsync("https://softsms.in/app/smsapi/index.php?key=611a20ba76289&type=text&contacts="+ userid + "&senderid=HORHRY&peid=1201162788109739995&templateid=1207175308682430641&msg=Dear%20Farmer%2C%20%0A%0AYour%20OTP%20to%20%20Register%20%2F%20Login%20%20into%20UIHortIS%20Portal%20is%20"+otp+"%C2%A0%C2%A0.%0A%0AHSHD");
                    return otp;
                }
                else
                {
                    serverResponse = "-- Invalid mobile number --";
                    return serverResponse;
                }
            }
            catch
            {
                serverResponse = "-- Remote site server is not responding. --";
                return serverResponse;
            }

            
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("[action]")]
        public IActionResult Login([FromBody] JsonElement requestData)
        {
            try
            {
                string encryptedData = requestData.GetProperty("encryptedData").GetString();
                string decryptedData = AesEncryptionHelper.Decrypt(encryptedData);
                var UIHisLogin = JsonConvert.DeserializeObject<UIHisLogin>(decryptedData);
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState); 
                }
                ConnectionOpen(UIHisLogin.kon);
                string pwd = "";
                string kak = UIHisLogin.hiddensalt;
                List<TokenDetails> lstgetlogindata = new List<TokenDetails>();
                SqlCommand cmd = new SqlCommand("select password from login where user_id=@UserID", cons);
                cmd.Parameters.AddWithValue("@UserID", UIHisLogin.username);
                cons.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    pwd = rdr[0].ToString();
                }
                cons.Close();
                string epwd = UIHisLogin.password;
                string eepwd = sha256_hash(epwd + kak);
                string eepwd1 = sha256_hash(pwd + kak);
                if (eepwd == epwd || eepwd1 == epwd)
                {
                    SqlCommand command = new SqlCommand("select login.dept_code,login.scheme_code,login.level_code,login.role_code,adh_code,ho_code,Role_user.Role_name,login.state_code,login.district_code,login.mandal_code,mandal_name,panchayat_code,reg_code,user_id,user_name,Roles_Access.access_page,scheme, state_master.state_name, district_master.district_name from login Inner Join Role_user on login.level_code=Role_user.Level_id and login.role_code=Role_user.Role_id INNER JOIN Roles_Access on login.dept_code=Roles_Access.dept_code and login.scheme_code=Roles_Access.scheme_code and login.level_code=Roles_Access.level_code and login.role_code=Roles_Access.role_code left Join state_master on login.state_code = state_master.state_code left Join district_master on login.district_code = district_master.district_code and login.state_code = district_master.state_code left Join mandal_master on login.district_code = mandal_master.district_code and login.state_code = mandal_master.state_code and login.mandal_code=mandal_master.mandal_code where user_id='" + UIHisLogin.username + "' and Approval is NULL", cons);
                    cons.Open();
                    SqlDataReader dr = command.ExecuteReader();
                    while (dr.Read())
                    {
                        TokenDetails logdetails = new();
                        if (dr != null)
                        {
                            logdetails.scheme_code = dr["scheme_code"].ToString();
                            logdetails.uid = dr["user_id"].ToString();
                            logdetails.desig = dr["Role_name"].ToString();
                            logdetails.officercd = dr["reg_code"].ToString();
                            logdetails.reg_code = dr["reg_code"].ToString();
                            logdetails.dept_code = dr["dept_code"].ToString();
                            logdetails.ho_code = dr["reg_code"].ToString();
                            logdetails.adh_code = dr["reg_code"].ToString();
                            logdetails.role_code = dr["role_code"].ToString();
                            logdetails.level_code = dr["level_code"].ToString();
                            logdetails.district_code = dr["district_code"].ToString();
                            logdetails.Role_Name = dr["Role_name"].ToString();
                            logdetails.adh_code = dr["adh_code"].ToString();
                            logdetails.mandal_code = dr["mandal_code"].ToString();
                            logdetails.district_code = dr["district_code"].ToString();
                            logdetails.scheme = dr["scheme"].ToString();
                            logdetails.user_name = dr["user_name"].ToString();
                            logdetails.user_id = dr["user_id"].ToString();
                            logdetails.state_name = dr["state_name"].ToString();
                            logdetails.dist_name = dr["district_name"].ToString();


                            if (dr["level_code"].ToString() == "04")
                            {
                                logdetails.adh_code = dr["adh_code"].ToString();
                                logdetails.state_code = dr["state_code"].ToString();
                                logdetails.uid = dr["user_id"].ToString();
                                logdetails.district_code = dr["district_code"].ToString();
                                logdetails.desig = dr["Role_name"].ToString();
                                logdetails.level_code = dr["level_code"].ToString();
                                logdetails.role_code = dr["role_code"].ToString();
                                logdetails.ho_code = dr["reg_code"].ToString();
                                logdetails.mandal_code = dr["mandal_code"].ToString();
                                logdetails.mandal_name = dr["mandal_name"].ToString();
                            }
                            else if (dr["level_code"].ToString() == "03")
                            {
                                logdetails.uid = dr["user_id"].ToString();
                                logdetails.Role_Name = dr["Role_name"].ToString();
                                logdetails.district_code = dr["district_code"].ToString();
                                logdetails.level_code = dr["level_code"].ToString();
                                logdetails.ho_code = dr["reg_code"].ToString();
                                logdetails.role_code = dr["role_code"].ToString();
                            }
                            else if (dr["level_code"].ToString() == "02")
                            {
                                logdetails.uid = dr["user_id"].ToString();
                                logdetails.Role_Name = dr["Role_name"].ToString();
                                logdetails.district_code = dr["district_code"].ToString();
                                logdetails.level_code = dr["level_code"].ToString();
                                logdetails.ho_code = dr["reg_code"].ToString();
                                logdetails.role_code = dr["role_code"].ToString();
                            }
                            else if (dr["level_code"].ToString() == "05")
                            {
                                logdetails.ho_code = dr["ho_code"].ToString();
                            }

                            logdetails.district_code = dr["district_code"].ToString();
                            logdetails.state_code = dr["state_code"].ToString();

                            string j = "";
                            try
                            {
                                j = dr["level_code"].ToString();
                                logdetails.access_page = dr["access_page"].ToString();
                            }
                            catch
                            {
                                j = dr["level_code"].ToString();
                                logdetails.access_page = dr["access_page"].ToString();
                            }

                            //if (logdetails.level_code == "02" && logdetails.role_code == "10")
                            //{
                            //    logdetails.access_page = "Admin";
                            //}
                            //else if (logdetails.level_code == "04" && logdetails.role_code == "01")
                            //{
                            //    logdetails.access_page = "Block";
                            //}
                            //else if (logdetails.level_code == "03" && logdetails.role_code == "01")
                            //{
                            //    logdetails.access_page = "District";
                            //}
                            //else if (logdetails.level_code == "02" && logdetails.role_code == "05")
                            //{
                            //    logdetails.access_page = "Adplg";
                            //}
                            //else if (logdetails.level_code == "02" && logdetails.role_code == "01")
                            //{
                            //    logdetails.access_page = "Coh";
                            //}
                            //else if (logdetails.level_code == "02" && logdetails.role_code == "02")
                            //{
                            //    logdetails.access_page = "EDshm";
                            //}
                            //else if (logdetails.level_code == "02" && logdetails.role_code == "31")
                            //{
                            //    logdetails.access_page = "Ppo";
                            //}
                            //else if (logdetails.level_code == "02" && logdetails.role_code == "25")
                            //{
                            //    logdetails.access_page = "Tevr";
                            //}
                            //else if (logdetails.level_code == "02" && logdetails.role_code == "11")
                            //{
                            //    logdetails.access_page = "Slec";
                            //}
                            //else if (logdetails.level_code == "02" && logdetails.role_code == "32")
                            //{
                            //    logdetails.access_page = "Idbc";
                            //}
                            logdetails.access_page = getpageName(logdetails.access_page);
                            NavigationContext cxt = new(_configuration);

                            string jwtToken =  cxt.GenerateToken(logdetails);

                            var jsonSettings = new JsonSerializerSettings
                            {
                                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                                Formatting = Newtonsoft.Json.Formatting.Indented
                            };
                            string logdetailsJson = JsonConvert.SerializeObject(logdetails, jsonSettings);
                            var logdetailsCamelCase = JsonConvert.DeserializeObject<dynamic>(logdetailsJson);

                            var responseObj = new
                            {
                                data = logdetailsCamelCase,
                                jwt = jwtToken
                            };
                            string encryptedResponse = AesEncryptionHelper.Encrypt(JsonConvert.SerializeObject(responseObj));
                            return Ok(new { encryptedData = encryptedResponse });
                        }
                        else
                        {
                            return BadRequest(new { Message = "Invalid Login Details!Contact Admin for Approval" });
                        }
                    }
                }

                return BadRequest(new { Message = "Invalid Login Details." });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Something Went Wrong, Try again Later" });
            }
        }


        private string getpageName(string pageName)
        {
            var result = pageName switch
            {
                "~/Access_Pages/Accounts.aspx" => "Page Not Developed", //"Page Not Developed"
                "~/Access_Pages/Adh_Activities.aspx" => "District",
                "~/Access_Pages/Adinputs_Act.aspx" => "Page Not Developed", //"Page Not Developed"
                "~/Access_Pages/ADPlaning_Act.aspx" => "Adplg",
                "~/Access_Pages/DataEntryIndex.aspx" => "Page Not Developed", //"Page Not Developed"
                "~/Access_Pages/Dlec_Activities.aspx" => "Page Not Developed", //"Page Not Developed"
                "~/Access_Pages/Ho_Activities.aspx" => "Block",
                "~/Access_Pages/Hti_Activities.aspx" => "Page Not Developed", //"Page Not Developed"
                "~/Access_Pages/IBDC_Act.aspx" => "Idbc",
                "~/Access_Pages/Masterindex.aspx" => "Admin",
                "~/Access_Pages/NIC_Activities.aspx" => "Page Not Developed", //"Page Not Developed"
                "~/Access_Pages/Shmdir.aspx" => "Coh",
                "~/Access_Pages/Shmindex.aspx" => "EDshm",
                "~/Access_Pages/SLECindex.aspx" => "Slec",
                "~/Access_Pages/PPO_Act.aspx" => "Ppo",
                "~/Access_Pages/SSO_Act.aspx" => "SSO",
                "~/FMS_State/FMS_State_Activities.aspx"=>"FMS",
                "~/FMS_State/FMS_District_Activities.aspx" => "FMSdist",
                "~/Access_Pages/Tevr_Activities.aspx" => "Tevr",
                "~/Access_Pages/Farmer.aspx" => "Farmer",
                "~/Access_Pages/SSUser_SSAdmin.aspx" => "super-admin",
                "~/Access_Pages/Hdo_Activites.aspx" => "HDOofficer",
                "~/Access_Pages/DDH_Activities.aspx" => "DDHofficer",
                "~/Access_Pages/TechOff_PC.aspx" => "Techoffpc",
                "~/Access_Pages/TechOff_AE.aspx" => "Techoffae",
                "~/Access_Pages/TechOff_HM.aspx" => "Techoffhm",
                "~/Access_Pages/TechOff_WR.aspx" => "Techoffwr",
                "~/Access_Pages/TechOff_IPM.aspx" => "Techoffipm",
                "~/Access_Pages/TechOff_PPC.aspx" => "Techoffppc",

                _ => "Page Not Developed"
            };

            return result;
        }


        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> FarmerRegisteration(FarmerRegistration1 farmerRegistration)
        {

            //string year1 = yearcd.Substring(2, 2);

            string Applicationregno = "";
            ConnectionOpen(farmerRegistration.state_code);

            SqlDataAdapter npda = new SqlDataAdapter();

            SqlCommandBuilder cmdbldr = new SqlCommandBuilder();

            //DataRow rec = new DataRow();
            string tabname = "UIHis_nmsa_bm_pmksy";
            cons.Open();
            npda = new SqlDataAdapter("select * from  UIHis_nmsa_bm_pmksy", cons);
            ds = new DataSet();
            npda.Fill(ds, "benficiarynpb");

            string user = checkuserexit(tabname, farmerRegistration.state_code, farmerRegistration.applicant_name, farmerRegistration.swdh_name, farmerRegistration.state_code, farmerRegistration.district_code, farmerRegistration.mandal_code, farmerRegistration.village_code, farmerRegistration.caste_code, farmerRegistration.category_code, farmerRegistration.survey_no);

            DataRow rec;
            if (user == "0")
            {
                rec = ds.Tables["benficiarynpb"].NewRow();
                string regNo = farmerRegistration.year_code + Convert.ToString(farmerRegistration.state_code) + Convert.ToString(farmerRegistration.district_code);
                Applicationregno = GenerateRandomNo(regNo);
                rec["appl_reg_no"] = Applicationregno;
                rec["state_code"] = farmerRegistration.state_code;
                rec["district_code"] = farmerRegistration.district_code;
                rec["mandal_code"] = farmerRegistration.mandal_code;
                rec["panchayat_code"] = farmerRegistration.panchayat_code;
                rec["village_code"] = farmerRegistration.village_code;
                rec["habitation_code"] = farmerRegistration.habitation_code;
                //rec["date_appl"] = DateTime.Now.ToShortDateString();
                //rec["appl_type"] = farmerRegistration.appl_type;
                rec["applicant_name"] = farmerRegistration.applicant_name;
                //rec["applicant_sirname"] = farmerRegistration.applicant_sirname;
                // rec["gender"] = farmerRegistration.gender;
                rec["swdh_name"] = farmerRegistration.swdh_name;
                // rec["so_wo_do_ho"] = farmerRegistration.so_wo_do_ho;
                // rec["h_no"] = farmerRegistration.h_no;
                // rec["street_location"] = farmerRegistration.street_location;
                // rec["email_id"] = farmerRegistration.email_id;
                // rec["pin_code"] = farmerRegistration.pin_code;
                // rec["mobile_no"] = farmerRegistration.mobile_no;
                // rec["std_code"] = farmerRegistration.std_code;
                // rec["phone_resi"] = farmerRegistration.phone_resi;
                // rec["dept_code"] = farmerRegistration.dept_code;
                // rec["applicant_age"] = farmerRegistration.applicant_age;
                // rec["caste_code"] = farmerRegistration.caste_code;
                // rec["category_code"] = farmerRegistration.category_code;
                //// rec["qualification_code"] = farmerRegistration.qualification_code;
                // rec["year_code"] = farmerRegistration.year_code;
                // rec["pan_card_no"] = farmerRegistration.pan_card_no;
                //  rec["Kissan_card_no"] = farmerRegistration.Kissan_card_no;
                // rec["Ration_no"] = farmerRegistration.Ration_no;
                // rec["Ellection_no"] = farmerRegistration.Ellection_no;
                //  rec["Aadhaar_no"] = farmerRegistration.Aadhaar_no;
                ////  rec["Profession"] = farmerRegistration.Profession;
                //  rec["income"] = farmerRegistration.income;
                //  rec["bank_code"] = farmerRegistration.bank_code;
                //  rec["branch_code"] = farmerRegistration.branch_code;
                //  rec["branch_ECS_code"] = farmerRegistration.branch_ECS_code;
                //  rec["account_no"] = farmerRegistration.account_no;
                //  rec["UserName"] = farmerRegistration.UserName;
                // rec["IPAddress"] = farmerRegistration.IPAddress;
                //rec["Date"] = DateTime.Now.Date.ToString("dd-MM-yyyy");
                //rec["Time"] = DateTime.Now.ToString("HH:mm:ss");
                //rec["UIHisRegno"] = UIHisRegno;
                //rec["KisanRegno"] = KisanRegno;
                //rec["OthersIPRegno"] = OthersIPRegno;
                ds.Tables["benficiarynpb"].Rows.Add(rec);
                try
                {
                    cmdbldr = new SqlCommandBuilder(npda);
                    npda.Update(ds, "benficiarynpb");
                    cons.Close();
                }

                catch (Exception ex1)
                {

                }

            }
            return Applicationregno;
        }

        
        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> AddBeneficiary(string kon, FarmerRegistration1 freg)

        {
            //if (string.IsNullOrEmpty(freg.state_code) || string.IsNullOrEmpty(freg.district_code) ||
            //    string.IsNullOrEmpty(freg.mandal_code) || string.IsNullOrEmpty(freg.panchayat_code) ||
            //    string.IsNullOrEmpty(freg.village_code) || string.IsNullOrEmpty(freg.ll_village_code) ||
            //    string.IsNullOrEmpty(freg.ll_state_code) || string.IsNullOrEmpty(freg.ll_district_code) ||
            //    string.IsNullOrEmpty(freg.ll_mandal_code) || string.IsNullOrEmpty(freg.ll_panchayat_code) ||
            //    string.IsNullOrEmpty(freg.account_no) || string.IsNullOrEmpty(freg.bank_code) ||
            //    string.IsNullOrEmpty(freg.applicant_name) || string.IsNullOrEmpty(freg.swdh_name) ||
            //    string.IsNullOrEmpty(freg.category_code) || string.IsNullOrEmpty(freg.caste_code) ||
            //    string.IsNullOrEmpty(freg.year_code) || string.IsNullOrEmpty(freg.survey_no) ||
            //    string.IsNullOrEmpty(freg.appl_type) || string.IsNullOrEmpty(freg.gender) ||
            //    string.IsNullOrEmpty(freg.h_no) || string.IsNullOrEmpty(freg.street_location) ||
            //    string.IsNullOrEmpty(freg.email_id) || string.IsNullOrEmpty(freg.pin_code) ||
            //    string.IsNullOrEmpty(freg.mobile_no) || string.IsNullOrEmpty(freg.std_code) ||
            //    string.IsNullOrEmpty(freg.phone_resi) || freg.applicant_age == 0 ||
            //    string.IsNullOrEmpty(freg.qualification_code) || string.IsNullOrEmpty(freg.land_area_own.ToString()) ||
            //    string.IsNullOrEmpty(freg.pan_card_no) || string.IsNullOrEmpty(freg.kissan_card_no) ||
            //    string.IsNullOrEmpty(freg.ration_no) || string.IsNullOrEmpty(freg.ellection_no) ||
            //    string.IsNullOrEmpty(freg.aadhaar_no) || string.IsNullOrEmpty(freg.income) ||
            //    string.IsNullOrEmpty(freg.dept_code) || string.IsNullOrEmpty(freg.branch_code) ||
            //    string.IsNullOrEmpty(freg.branch_ECS_code)
            //    )
            //{
            //    return BadRequest();
            //}
            //if (!Regex.IsMatch(freg.branch_ECS_code, alphnumeric) || !Regex.IsMatch(freg.applicant_name, alphnumeric) || !Regex.IsMatch(freg.pan_card_no, specialcharspattern) ||
            //    !Regex.IsMatch(freg.ellection_no, specialcharspattern) || !Regex.IsMatch(freg.kissan_card_no, specialcharspattern) || !Regex.IsMatch(freg.ration_no, specialcharspattern) ||
            //    !Regex.IsMatch(freg.swdh_name, alphnumeric) || !Regex.IsMatch(freg.state_code, numberpattern) || !Regex.IsMatch(freg.gender, charactersPattern) ||
            //    !Regex.IsMatch(freg.district_code, numberpattern) || !Regex.IsMatch(freg.mandal_code, numberpattern) || !Regex.IsMatch(freg.land_area_own.ToString(), numberpattern) ||
            //    !Regex.IsMatch(freg.panchayat_code, numberpattern) || !Regex.IsMatch(freg.village_code, numberpattern) || !Regex.IsMatch(freg.street_location, specialcharspattern) ||
            //    !Regex.IsMatch(freg.ll_village_code, numberpattern) || !Regex.IsMatch(freg.ll_panchayat_code, numberpattern) || !Regex.IsMatch(freg.survey_no, specialcharspattern) ||
            //    !Regex.IsMatch(freg.ll_mandal_code, numberpattern) || !Regex.IsMatch(freg.ll_district_code, numberpattern) || !Regex.IsMatch(freg.h_no, specialcharspattern) ||
            //    !Regex.IsMatch(freg.ll_state_code, numberpattern) || !Regex.IsMatch(freg.aadhaar_no, specialcharspattern) || !Regex.IsMatch(freg.email_id, specialcharspattern) ||
            //    !Regex.IsMatch(freg.account_no, specialcharspattern) || !Regex.IsMatch(freg.dept_code, numberpattern) ||
            //    !Regex.IsMatch(freg.category_code, numberpattern) || !Regex.IsMatch(freg.branch_code, numberpattern) ||
            //    !Regex.IsMatch(freg.year_code, numberpattern) || !Regex.IsMatch(freg.income, numberpattern) ||
            //    !Regex.IsMatch(freg.appl_type, numberpattern) || !Regex.IsMatch(freg.std_code, numberpattern) ||
            //    !Regex.IsMatch(freg.mobile_no, specialcharspattern) || !Regex.IsMatch(freg.pin_code, numberpattern) ||
            //    !Regex.IsMatch(freg.phone_resi, numberpattern) || !Regex.IsMatch(freg.caste_code, numberpattern) ||
            //    !Regex.IsMatch(freg.qualification_code, numberpattern) || !Regex.IsMatch(freg.bank_code, numberpattern)

            //    )
            //{
            //    return BadRequest();
            //}
            ConnectionOpen(kon);
            string benCode = "";
            string Applicationregno = "";
            DataRow rec;
            string tabname = check_create(kon, freg.state_code, freg.year_code, freg.district_code);
            cons.Open();
            SqlDataAdapter npda = new SqlDataAdapter("select * from " + tabname, cons);
            ds = new DataSet();
            npda.Fill(ds, "benficiarynpb");
            string user = checkuserexit(tabname, freg.state_code, freg.applicant_name, freg.swdh_name, freg.state_code, freg.district_code, freg.mandal_code, freg.village_code, freg.caste_code, freg.category_code, freg.survey_no);
            if (user == "0")
            {
                user = checkuserexitmb(tabname, freg.state_code, freg.mobile_no);
            }
            if (user == "0")
            {
                user = checkuserexitam(tabname, freg.state_code, freg.aadhaar_no,freg.Uniqueid2);
            }
            

            if (user == "0")
            {
                rec = ds.Tables["benficiarynpb"].NewRow();
                string regNo = "U" + freg.year_code + Convert.ToString(freg.state_code) + Convert.ToString(freg.ll_district_code) + Convert.ToString(freg.ll_mandal_code);
                benCode = getRegNo(regNo, tabname, kon);

                if (benCode != "")
                {
                    string bid = benCode.Substring(9, 4);
                    int benNo = Convert.ToInt32(bid);
                    benNo = benNo + 1;
                    bid = String.Format("{0:0000}", benNo);
                    Applicationregno = regNo + bid;
                }
                else
                {
                    Applicationregno = regNo + "0001";
                }
                rec["appl_reg_no"] = Applicationregno;
                rec["state_code"] = freg.state_code;
                rec["district_code"] = freg.ll_district_code;
                rec["mandal_code"] = freg.ll_mandal_code;
                rec["panchayat_code"] = freg.ll_panchayat_code;
                rec["village_code"] = freg.ll_village_code;
                rec["habitation_code"] = freg.ll_habitation_code;
                rec["date_appl"] = DateTime.Now;
                rec["appl_type"] = freg.appl_type;
                rec["applicant_name"] = freg.applicant_name;
                // rec["applicant_sirname"] = freg.applicant_sirname;
                rec["gender"] = freg.gender;
                rec["swdh_name"] = freg.swdh_name;
                rec["so_wo_do_ho"] = freg.so_wo_do_ho;
                rec["h_no"] = freg.h_no;
                rec["street_location"] = freg.street_location;
                rec["email_id"] = freg.email_id;
                rec["pin_code"] = freg.pin_code;
                rec["mobile_no"] = freg.mobile_no;
                rec["applicant_age"] = freg.applicant_age;
                rec["caste_code"] = freg.caste_code;
                rec["category_code"] = freg.category_code;
                rec["qualification_code"] = freg.qualification_code;
                rec["year_code"] = freg.year_code;
                rec["survey_no"] = freg.survey_no;
                rec["land_area_own"] = freg.land_area_own;
                rec["ll_state_code"] = freg.ll_state_code;
                rec["ll_district_code"] = freg.district_code;
                rec["ll_mandal_code"] = freg.mandal_code;
                rec["ll_panchayat_code"] = freg.panchayat_code;
                rec["ll_village_code"] = freg.village_code;
                rec["ll_habitation_code"] = freg.habitation_code;
                rec["pan_card_no"] = freg.pan_card_no;
                rec["Kissan_card_no"] = freg.kissan_card_no;
                rec["Ration_no"] = freg.ration_no;
                rec["Ellection_no"] = freg.ellection_no;
                rec["Aadhaar_no"] = freg.aadhaar_no;
                rec["income"] = freg.income;
                rec["dept_code"] = freg.dept_code;
                //rec["scheme_code"] = freg.scheme_code;
                rec["bank_code"] = freg.bank_code;
                rec["branch_code"] = freg.branch_code;
                rec["branch_ECS_code"] = freg.branch_ECS_code;
                rec["account_no"] = freg.account_no;
                //rec["fax_no"] = freg.;
                //rec["agency_code"] = freg.agency_code;
                //rec["agency_regno"] = Borewell;
                //rec["Loc_name"] = LLName;
                //rec["Loc_relation"] = LLAdd;
                //rec["Loc_location"] = freg;
                ////rec["unit_code"] = freg.un;
                //rec["Profession"] = freg.pr;
                //rec["UserName"] = Username;
                rec["IPAddress"] = Request.HttpContext.Connection.RemoteIpAddress;
                rec["Date_created"] = DateTime.Now;
                rec["Time"] = DateTime.Now.TimeOfDay;
                //rec["photo_id"] = Agriuid;
                rec["Uniqueid2"] = freg.Uniqueid2;
                rec["Uniqueid1"] = freg.Uniqueid1;
                rec["scheme_nonmfmb"] = freg.scheme_nonmfmb;
                //rec["year_main"] = year_main;
                //rec["remarks1"] = Remarks1;
                //rec["remarks2"] = Remarks2;
                ds.Tables["benficiarynpb"].Rows.Add(rec);
                cmdbldr = new SqlCommandBuilder(npda);
                npda.Update(ds, "benficiarynpb");
                cons.Close();

                try
                {
                    getapi(freg.Uniqueid2, kon, Applicationregno);
                }
                catch { }
                return Applicationregno;
            }
            else
            {
                return "0";
                cons.Close();
            }
        }

        protected string getapi(string mbby,string kon,string appl)
        {
            string ResponseString = "";
            HttpWebResponse response = null;
            String[] f = new String[11];
            try
            {
                //var request = (HttpWebRequest)WebRequest.Create("http://164.100.137.245/PPPapi/api/Account/GetFamilyIDbyUID");
                var request = (HttpWebRequest)WebRequest.Create("http://103.127.140.148:8443/api/EKharid/GetFarmerDetailMBBY?value=" + mbby);
                request.Accept = "application/json"; //"application/xml";
                request.Method = "GET";

                response = (HttpWebResponse)request.GetResponse();

                dynamic k;

                ResponseString = new StreamReader(response.GetResponseStream()).ReadToEnd();

                dynamic data = JObject.Parse(ResponseString);
                k = data.Payload.Table;
                f[0] = k[0].NameEng;
                f[1] = k[0].FarmerID;
                f[2] = k[0].PPPID;
                f[3] = k[0].NameHindi;
                f[4] = k[0].MemberId;
                f[5] = k[0].Mobile;
                f[6] = k[0].IFSC;
                f[7] = k[0].Account;
                f[8] = k[0].DistrictName;
                f[9] = k[0].Block;
                f[10] = k[0].Village;

                //  ppp.Text = ResponseString;
                String strSQL = "INSERT INTO [dbo].[HAR_MFMB] ([appl_reg_no],[MemberId],[LandCropID],[FarmerID],[Season],[Seasonid],[NameEng],[PPPID],[NameHindi],[Mobile],[IFSC],[Account],[DistrictName],[Block],[Village]) VALUES           ('"+ appl + "','" + k[0].MemberId + "','0','" + mbby + "','','','" + k[0].NameEng + "','" + k[0].PPPID + "',N'" + k[0].NameHindi + "','" + k[0].Mobile + "','" + k[0].IFSC + "','" + k[0].Account + "','" + k[0].DistrictName + "','" + k[0].Block + "','" + k[0].Village + "')";
                String returns = insertFilling(strSQL, kon);
                return "ok";
            }
            catch (WebException ex)
            {
                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    response = (HttpWebResponse)ex.Response;
                    ResponseString = "Some error occured: " + response.StatusCode.ToString();
                    //  ppp.Text = ResponseString;
                    f[0] = ResponseString;
                    return ResponseString;
                }
                else
                {
                    ResponseString = "Some error occured: " + ex.Status.ToString();
                    // ppp.Text = ResponseString;
                    f[0] = ResponseString;
                    return ResponseString;
                }
            }
        }

        private string insertFilling(string stmt, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                SqlCommand cmd = new SqlCommand(stmt, cons);
                cons.Open();
                cmd.ExecuteNonQuery();
                cons.Close();
                return "1";
            }
            catch (Exception)
            {
                return "0";
            }
        }

        //public ActionResult<string> AddBeneficiary(string kon, FarmerRegistration1 freg)

        //{
        //    //if (string.IsNullOrEmpty(freg.state_code) || string.IsNullOrEmpty(freg.district_code) ||
        //    //    string.IsNullOrEmpty(freg.mandal_code) || string.IsNullOrEmpty(freg.panchayat_code) ||
        //    //    string.IsNullOrEmpty(freg.village_code) || string.IsNullOrEmpty(freg.ll_village_code) ||
        //    //    string.IsNullOrEmpty(freg.ll_state_code) || string.IsNullOrEmpty(freg.ll_district_code) ||
        //    //    string.IsNullOrEmpty(freg.ll_mandal_code) || string.IsNullOrEmpty(freg.ll_panchayat_code) ||
        //    //    string.IsNullOrEmpty(freg.account_no) || string.IsNullOrEmpty(freg.bank_code) ||
        //    //    string.IsNullOrEmpty(freg.applicant_name) || string.IsNullOrEmpty(freg.swdh_name) ||
        //    //    string.IsNullOrEmpty(freg.category_code) || string.IsNullOrEmpty(freg.caste_code) ||
        //    //    string.IsNullOrEmpty(freg.year_code) || string.IsNullOrEmpty(freg.survey_no) ||
        //    //    string.IsNullOrEmpty(freg.appl_type) || string.IsNullOrEmpty(freg.gender) ||
        //    //    string.IsNullOrEmpty(freg.h_no) || string.IsNullOrEmpty(freg.street_location) ||
        //    //    string.IsNullOrEmpty(freg.email_id) || string.IsNullOrEmpty(freg.pin_code) ||
        //    //    string.IsNullOrEmpty(freg.mobile_no) || string.IsNullOrEmpty(freg.std_code) ||
        //    //    string.IsNullOrEmpty(freg.phone_resi) || freg.applicant_age == 0 ||
        //    //    string.IsNullOrEmpty(freg.qualification_code) || string.IsNullOrEmpty(freg.land_area_own.ToString()) ||
        //    //    string.IsNullOrEmpty(freg.pan_card_no) || string.IsNullOrEmpty(freg.kissan_card_no) ||
        //    //    string.IsNullOrEmpty(freg.ration_no) || string.IsNullOrEmpty(freg.ellection_no) ||
        //    //    string.IsNullOrEmpty(freg.aadhaar_no) || string.IsNullOrEmpty(freg.income) ||
        //    //    string.IsNullOrEmpty(freg.dept_code) || string.IsNullOrEmpty(freg.branch_code) ||
        //    //    string.IsNullOrEmpty(freg.branch_ECS_code)
        //    //    )
        //    //{
        //    //    return BadRequest();
        //    //}
        //    //if (!Regex.IsMatch(freg.branch_ECS_code, alphnumeric) || !Regex.IsMatch(freg.applicant_name, alphnumeric) || !Regex.IsMatch(freg.pan_card_no, specialcharspattern) ||
        //    //    !Regex.IsMatch(freg.ellection_no, specialcharspattern) || !Regex.IsMatch(freg.kissan_card_no, specialcharspattern) || !Regex.IsMatch(freg.ration_no, specialcharspattern) ||
        //    //    !Regex.IsMatch(freg.swdh_name, alphnumeric) || !Regex.IsMatch(freg.state_code, numberpattern) || !Regex.IsMatch(freg.gender, charactersPattern) ||
        //    //    !Regex.IsMatch(freg.district_code, numberpattern) || !Regex.IsMatch(freg.mandal_code, numberpattern) || !Regex.IsMatch(freg.land_area_own.ToString(), numberpattern) ||
        //    //    !Regex.IsMatch(freg.panchayat_code, numberpattern) || !Regex.IsMatch(freg.village_code, numberpattern) || !Regex.IsMatch(freg.street_location, specialcharspattern) ||
        //    //    !Regex.IsMatch(freg.ll_village_code, numberpattern) || !Regex.IsMatch(freg.ll_panchayat_code, numberpattern) || !Regex.IsMatch(freg.survey_no, specialcharspattern) ||
        //    //    !Regex.IsMatch(freg.ll_mandal_code, numberpattern) || !Regex.IsMatch(freg.ll_district_code, numberpattern) || !Regex.IsMatch(freg.h_no, specialcharspattern) ||
        //    //    !Regex.IsMatch(freg.ll_state_code, numberpattern) || !Regex.IsMatch(freg.aadhaar_no, specialcharspattern) || !Regex.IsMatch(freg.email_id, specialcharspattern) ||
        //    //    !Regex.IsMatch(freg.account_no, specialcharspattern) || !Regex.IsMatch(freg.dept_code, numberpattern) ||
        //    //    !Regex.IsMatch(freg.category_code, numberpattern) || !Regex.IsMatch(freg.branch_code, numberpattern) ||
        //    //    !Regex.IsMatch(freg.year_code, numberpattern) || !Regex.IsMatch(freg.income, numberpattern) ||
        //    //    !Regex.IsMatch(freg.appl_type, numberpattern) || !Regex.IsMatch(freg.std_code, numberpattern) ||
        //    //    !Regex.IsMatch(freg.mobile_no, specialcharspattern) || !Regex.IsMatch(freg.pin_code, numberpattern) ||
        //    //    !Regex.IsMatch(freg.phone_resi, numberpattern) || !Regex.IsMatch(freg.caste_code, numberpattern) ||
        //    //    !Regex.IsMatch(freg.qualification_code, numberpattern) || !Regex.IsMatch(freg.bank_code, numberpattern)

        //    //    )
        //    //{
        //    //    return BadRequest();
        //    //}
        //    ConnectionOpen(kon);
        //    string benCode = "";
        //    string Applicationregno = "";
        //    DataRow rec;
        //    string tabname = check_create(kon, freg.state_code, freg.year_code, freg.district_code);
        //    cons.Open();
        //    SqlDataAdapter npda = new SqlDataAdapter("select * from " + tabname, cons);
        //    ds = new DataSet();
        //    npda.Fill(ds, "benficiarynpb");
        //    string user = checkuserexit(tabname, freg.state_code, freg.applicant_name, freg.swdh_name, freg.state_code, freg.district_code, freg.mandal_code, freg.village_code, freg.caste_code, freg.category_code, freg.survey_no);
        //    if (user == "0")
        //    {
        //        rec = ds.Tables["benficiarynpb"].NewRow();
        //        string regNo = "U" + freg.year_code + Convert.ToString(freg.state_code) + Convert.ToString(freg.district_code) + Convert.ToString(freg.mandal_code);
        //        benCode = getRegNo(regNo, tabname, kon);

        //        if (benCode != "")
        //        {
        //            string bid = benCode.Substring(9, 4);
        //            int benNo = Convert.ToInt32(bid);
        //            benNo = benNo + 1;
        //            bid = String.Format("{0:0000}", benNo);
        //            Applicationregno = regNo + bid;
        //        }
        //        else
        //        {
        //            Applicationregno = regNo + "0001";
        //        }
        //        rec["appl_reg_no"] = Applicationregno;
        //        rec["state_code"] = freg.state_code;
        //        rec["district_code"] = freg.district_code;
        //        rec["mandal_code"] = freg.mandal_code;
        //        rec["panchayat_code"] = freg.panchayat_code;
        //        rec["village_code"] = freg.village_code;
        //        rec["habitation_code"] = freg.habitation_code;
        //        rec["date_appl"] = DateTime.Now;
        //        rec["appl_type"] = freg.appl_type;
        //        rec["applicant_name"] = freg.applicant_name;
        //        // rec["applicant_sirname"] = freg.applicant_sirname;
        //        rec["gender"] = freg.gender;
        //        rec["swdh_name"] = freg.swdh_name;
        //        rec["so_wo_do_ho"] = freg.so_wo_do_ho;
        //        rec["h_no"] = freg.h_no;
        //        rec["street_location"] = freg.street_location;
        //        rec["email_id"] = freg.email_id;
        //        rec["pin_code"] = freg.pin_code;
        //        rec["mobile_no"] = freg.mobile_no;
        //        rec["applicant_age"] = freg.applicant_age;
        //        rec["caste_code"] = freg.caste_code;
        //        rec["category_code"] = freg.category_code;
        //        rec["qualification_code"] = freg.qualification_code;
        //        rec["year_code"] = freg.year_code;
        //        rec["survey_no"] = freg.survey_no;
        //        rec["land_area_own"] = freg.land_area_own;
        //        rec["ll_state_code"] = freg.ll_state_code;
        //        rec["ll_district_code"] = freg.ll_district_code;
        //        rec["ll_mandal_code"] = freg.ll_mandal_code;
        //        rec["ll_panchayat_code"] = freg.ll_panchayat_code;
        //        rec["ll_village_code"] = freg.ll_village_code;
        //        rec["ll_habitation_code"] = freg.ll_habitation_code;
        //        rec["pan_card_no"] = freg.pan_card_no;
        //        rec["Kissan_card_no"] = freg.kissan_card_no;
        //        rec["Ration_no"] = freg.ration_no;
        //        rec["Ellection_no"] = freg.ellection_no;
        //        rec["Aadhaar_no"] = freg.aadhaar_no;
        //        rec["income"] = freg.income;
        //        rec["dept_code"] = freg.dept_code;
        //        //rec["scheme_code"] = freg.scheme_code;
        //        rec["bank_code"] = freg.bank_code;
        //        rec["branch_code"] = freg.branch_code;
        //        rec["branch_ECS_code"] = freg.branch_ECS_code;
        //        rec["account_no"] = freg.account_no;
        //        //rec["fax_no"] = freg.;
        //        //rec["agency_code"] = freg.agency_code;
        //        //rec["agency_regno"] = Borewell;
        //        //rec["Loc_name"] = LLName;
        //        //rec["Loc_relation"] = LLAdd;
        //        //rec["Loc_location"] = freg;
        //        ////rec["unit_code"] = freg.un;
        //        //rec["Profession"] = freg.pr;
        //        //rec["UserName"] = Username;
        //        rec["IPAddress"] = Request.HttpContext.Connection.RemoteIpAddress;
        //        rec["Date_created"] = DateTime.Now;
        //        rec["Time"] = DateTime.Now.TimeOfDay;
        //        //rec["photo_id"] = Agriuid;
        //        rec["Uniqueid2"] = freg.Uniqueid2;
        //        rec["Uniqueid1"] = freg.Uniqueid1;
        //        rec["scheme_nonmfmb"] = freg.scheme_nonmfmb;
        //        //rec["year_main"] = year_main;
        //        //rec["remarks1"] = Remarks1;
        //        //rec["remarks2"] = Remarks2;
        //        ds.Tables["benficiarynpb"].Rows.Add(rec);
        //        cmdbldr = new SqlCommandBuilder(npda);
        //        npda.Update(ds, "benficiarynpb");
        //        cons.Close();
        //        return Applicationregno;
        //    }
        //    else
        //    {
        //        return "0";
        //        cons.Close();
        //    }
        //}

        private string GenerateRandomNo(string regNo)
        {
            //string regNo = yearcd + Convert.ToString(Statecode) + Convert.ToString(Districtcode);
            string random = Convert.ToString(RandomNumber(100000, 999999));
            //return random;
            string BenID = regNo + random;

            ConnectionOpen(regNo.Substring(2, 2).ToString());
            string no = "0";
            string distcode = regNo.Substring(4, 2).ToString();
            SqlCommand cmd = new SqlCommand("select count(appl_reg_no) as counts from UIHis_nmsa_bm_pmksy where district_code='" + distcode + "' and appl_reg_no='" + BenID + "'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();
            if (no != "0")
            {
                BenID = GenerateRandomNo(regNo);
            }

            return BenID;

        }

        private int RandomNumber(int min, int max)
        {
            Random random = new Random();
            return random.Next(min, max);
        }


        private string checkuserexit(string tabname, string kon, string Applicantfname, string Guardian, string Statecode, string Districtcode, string Mandalcode, string Villagecode, string Applicantcaste, string Applicantcategory, string Surveyno)
        {
            //tabname = "UIHis_nmsa_bm_pmksy";
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select count(*) from " + tabname + "  where applicant_name like '" + Applicantfname + "%' and swdh_name like '" + Guardian + "%' and state_code='" + Statecode + "' and district_code='" + Districtcode + "' and mandal_code='" + Mandalcode + "' and village_code='" + Villagecode + "' and caste_code='" + Applicantcaste + "' and category_code='" + Applicantcategory + "' and survey_no='" + Surveyno + "' and (appl_reg_no like 'N%' or appl_reg_no like 'U%')", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }

        private string checkuserexitmb(string tabname, string kon, string mobileno)
        {
            //tabname = "UIHis_nmsa_bm_pmksy";
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select count(*) from " + tabname + "  where mobile_no  ='" + mobileno + "' and (appl_reg_no like 'N%' or appl_reg_no like 'U%')", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }

        private string checkuserexitam(string tabname, string kon, string aadhaar,string mfmb)
        {
            //tabname = "UIHis_nmsa_bm_pmksy";
            ConnectionOpen(kon);
            string no = "0";
            if(mfmb==null)
            {
                mfmb = "dummy";
            }
            SqlCommand cmd = new SqlCommand("select count(*) from " + tabname + "  where (aadhaar_no  ='" + aadhaar + "' or Uniqueid2  ='" + mfmb + "' ) and (appl_reg_no like 'N%' or appl_reg_no like 'U%')", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }

        private string checkuserexitupdate(string tabname, string kon, string appl_reg_no)
        {
            //tabname = "UIHis_nmsa_bm_pmksy";
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select count(*) from " + tabname + "  where appl_reg_no='" + appl_reg_no + "' and appli_status_bc is NULL", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }

        private string GenerateOtp()
        {
            Random random = new Random();
            return random.Next(100000, 999999).ToString();
        }



        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Applicant_type> getApplicantTypes(string kon)
        {
            ConnectionOpen(kon);
            List<Applicant_type> lstapplicantTypes = new List<Applicant_type>();
            SqlCommand cmd = new SqlCommand("select type_code,type_name from Applicant_type_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Applicant_type applicant_Type = new Applicant_type();
                applicant_Type.type_code = dr["type_code"].ToString();
                applicant_Type.type_name = dr["type_name"].ToString();
                lstapplicantTypes.Add(applicant_Type);
            }
            cons.Close();
            return lstapplicantTypes;
        }

        //    
        //[HttpGet]
        //[Route("[action]")]
        //public IEnumerable<Applicant_type> getApplicantTypes(string kon)
        //{
        //    ConnectionOpen(kon);
        //    List<Applicant_type> lstapplicantTypes = new List<Applicant_type>();
        //    SqlCommand cmd = new SqlCommand("select type_code,type_name from Applicant_type_master", cons);
        //    cons.Open();
        //    SqlDataReader dr = cmd.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        Applicant_type applicant_Type = new Applicant_type();
        //        applicant_Type.type_code = dr["type_code"].ToString();
        //        applicant_Type.type_name = dr["type_name"].ToString();
        //        lstapplicantTypes.Add(applicant_Type);
        //    }
        //    cons.Close();
        //    return lstapplicantTypes;
        //}
        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Caste> GetCaste(string kon)
        {
            ConnectionOpen(kon);
            List<Caste> lstcastes = new List<Caste>();
            SqlCommand cmd = new SqlCommand("select * From caste_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Caste castes = new Caste();
                castes.caste_code = dr["caste_code"].ToString();
                castes.caste_name = dr["caste_name"].ToString();
                lstcastes.Add(castes);
            }
            return lstcastes;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<State> GetStates(string kon)
        {
            ConnectionOpen(kon);
            List<State> lststates = new List<State>();
            SqlCommand cmd = new SqlCommand("Select * From state_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                State state = new State();
                state.state_code = dr["state_code"].ToString();
                state.state_name = dr["state_name"].ToString();
                lststates.Add(state);
            }
            return lststates;
        }


        //[HttpPost]
        //[Route("[action]")]
        //public void Getfiles()
        //{
        //    string folderPath = @"C:\ExcelFiles\";   // Folder path
        //    string outputPath = Path.Combine(folderPath, "MergedData.xlsx");

        //    // ✅ EPPlus 8.2.1 license setup
        //    ExcelPackage.License = new EpplusLicense
        //    {
        //        Licensee = "NonCommercial",
        //        Type = LicenseType.NonCommercial
        //    };

        //    FileInfo outputFile = new FileInfo(outputPath);
        //    if (outputFile.Exists)
        //        outputFile.Delete();

        //    using (var package = new ExcelPackage(outputFile))
        //    {
        //        var mergedSheet = package.Workbook.Worksheets.Add("MergedData");
        //        int startRow = 1;
        //        bool isFirstFile = true;

        //        foreach (var file in Directory.GetFiles(folderPath, "*.xlsx"))
        //        {
        //            using (var tempPackage = new ExcelPackage(new FileInfo(file)))
        //            {
        //                var ws = tempPackage.Workbook.Worksheets[0]; // first sheet
        //                if (ws?.Dimension == null)
        //                    continue;

        //                int rows = ws.Dimension.End.Row;
        //                int cols = ws.Dimension.End.Column;

        //                int sourceStartRow = isFirstFile ? 1 : 2; // Skip header row after first file
        //                int rowsToCopy = rows - sourceStartRow + 1;
        //                if (rowsToCopy <= 0)
        //                    continue;

        //                var sourceRange = ws.Cells[sourceStartRow, 1, rows, cols];
        //                var targetRange = mergedSheet.Cells[startRow, 1, startRow + rowsToCopy - 1, cols];
        //                sourceRange.Copy(targetRange);

        //                startRow += rowsToCopy;
        //                isFirstFile = false;
        //            }
        //        }

        //        package.Save();
        //    }

        //    Console.WriteLine("✅ All Excel files merged successfully into one sheet!");

        //}

[HttpGet]
        [Route("[action]")]
        public IEnumerable<Category> GetCategories(string kon)
        {
            ConnectionOpen(kon);
            List<Category> lstcategories = new List<Category>();
            SqlCommand cmd = new SqlCommand("select category_code,category_name from category_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Category cat = new Category();
                cat.category_code = dr["category_code"].ToString();
                cat.category_name = dr["category_name"].ToString();
                lstcategories.Add(cat);
            }
            return lstcategories;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Qualification> GetEduQualification(string kon)
        {
            ConnectionOpen(kon);
            List<Qualification> lstqualification = new List<Qualification>();
            SqlCommand cmd = new SqlCommand("Select * From qualification_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Qualification qualification = new Qualification();
                qualification.qualification_code = dr["qualification_code"].ToString();
                qualification.qualification_name = dr["qualification_name"].ToString();
                lstqualification.Add(qualification);
            }
            return lstqualification;
        }

        
        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> InsertGeneralInformation(string kon, GeneralInformation generalInformation)
        {


            if (string.IsNullOrEmpty(generalInformation.emaiId) || string.IsNullOrEmpty(generalInformation.relation_name) ||
                string.IsNullOrEmpty(generalInformation.applicant_name) || string.IsNullOrEmpty(generalInformation.qualification_code) ||
                string.IsNullOrEmpty(generalInformation.voter_id) || string.IsNullOrEmpty(generalInformation.aadhaar_no) ||
                string.IsNullOrEmpty(generalInformation.applicant_type_code) || string.IsNullOrEmpty(generalInformation.category_id) ||
                string.IsNullOrEmpty(generalInformation.gender_code) || string.IsNullOrEmpty(generalInformation.income) ||
                string.IsNullOrEmpty(generalInformation.rationcard_no) || string.IsNullOrEmpty(generalInformation.social_status_code) ||
                string.IsNullOrEmpty(generalInformation.pancard_no) || string.IsNullOrEmpty(generalInformation.kisan_creditcard_no) ||
                string.IsNullOrEmpty(kon) || generalInformation.age == 0
                )
            {
                return BadRequest("Data is Empty");
            }

            if (!Regex.IsMatch(generalInformation.emaiId, specialcharspattern) || !Regex.IsMatch(generalInformation.relation_name, alphnumeric) ||
                !Regex.IsMatch(generalInformation.applicant_name, alphnumeric) || !Regex.IsMatch(generalInformation.qualification_code, numberpattern) ||
                !Regex.IsMatch(generalInformation.voter_id, specialcharspattern) || !Regex.IsMatch(generalInformation.aadhaar_no, specialcharspattern) ||
                !Regex.IsMatch(generalInformation.applicant_type_code, numberpattern) || !Regex.IsMatch(generalInformation.category_id, numberpattern) ||
                !Regex.IsMatch(generalInformation.gender_code, charactersPattern) || !Regex.IsMatch(generalInformation.income, numberpattern) ||
                !Regex.IsMatch(generalInformation.rationcard_no, specialcharspattern) || !Regex.IsMatch(generalInformation.social_status_code, numberpattern) ||
                !Regex.IsMatch(generalInformation.pancard_no, specialcharspattern) || !Regex.IsMatch(generalInformation.kisan_creditcard_no, specialcharspattern)
                )
            {
                return BadRequest("Data is Invalid");
            }
            ConnectionOpen(kon);
            string msg = "";
            string query = "INSERT INTO BeneficiaryGeneralInfo(applicant_type_code,category_code,applicant_name,social_status_code,qualification_code,gender_code,age,emaiId,income,rationcard_no,pancard_no,voter_id,aadhaar_no,kisan_creditcard_no) Output Inserted.id VALUES (@applicant_type_code,@category_code,@applicant_name,@social_status_code,@qualification_code,@gender_code,@age,@emaiId,@income,@rationcard_no,@pancard_no,@voter_id,@aadhaar_no,@kisan_creditcard_no);";
            SqlCommand command = new SqlCommand(query, cons);
            cons.Open();
            command.Parameters.AddWithValue("@applicant_name", generalInformation.applicant_name);
            command.Parameters.AddWithValue("@income", generalInformation.income);
            command.Parameters.AddWithValue("@applicant_type_code", generalInformation.applicant_type_code);
            command.Parameters.AddWithValue("@voter_id", generalInformation.voter_id);
            command.Parameters.AddWithValue("@social_status_code", generalInformation.social_status_code);
            command.Parameters.AddWithValue("@aadhaar_no", generalInformation.aadhaar_no);
            command.Parameters.AddWithValue("@age", generalInformation.age);
            command.Parameters.AddWithValue("@category_code", generalInformation.category_id);
            command.Parameters.AddWithValue("@relation_name", generalInformation.relation_name);
            command.Parameters.AddWithValue("@qualification_code", generalInformation.qualification_code);
            command.Parameters.AddWithValue("@gender_code", generalInformation.gender_code);
            command.Parameters.AddWithValue("@emaiId", generalInformation.emaiId);
            command.Parameters.AddWithValue("@rationcard_no", generalInformation.rationcard_no);
            command.Parameters.AddWithValue("@pancard_no", generalInformation.pancard_no);
            command.Parameters.AddWithValue("@kisan_creditcard_no", generalInformation.kisan_creditcard_no);

            int i = command.ExecuteNonQuery();
            if (i == 1)
            {
                SqlDataReader dr = command.ExecuteReader();
                if (dr.Read())
                {
                    msg = dr["id"].ToString();
                }
            }

            return msg;
        }

        
        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> InsertGeneralInformation_PB(string kon, GeneralInformation generalInformation)
        {
            if (string.IsNullOrEmpty(generalInformation.emaiId) || string.IsNullOrEmpty(generalInformation.relation_name) ||
                string.IsNullOrEmpty(generalInformation.applicant_name) || string.IsNullOrEmpty(generalInformation.qualification_code) ||
                string.IsNullOrEmpty(generalInformation.voter_id) || string.IsNullOrEmpty(generalInformation.aadhaar_no) ||
                string.IsNullOrEmpty(generalInformation.applicant_type_code) || string.IsNullOrEmpty(generalInformation.category_id) ||
                string.IsNullOrEmpty(generalInformation.gender_code) || string.IsNullOrEmpty(generalInformation.income) ||
                string.IsNullOrEmpty(generalInformation.rationcard_no) || string.IsNullOrEmpty(generalInformation.social_status_code) ||
                string.IsNullOrEmpty(generalInformation.pancard_no) || string.IsNullOrEmpty(generalInformation.kisan_creditcard_no) ||
                string.IsNullOrEmpty(kon) || generalInformation.age == 0
                )
            {
                return BadRequest("Data is Empty");
            }

            if (!Regex.IsMatch(generalInformation.emaiId, specialcharspattern) || !Regex.IsMatch(generalInformation.relation_name, alphnumeric) ||
                !Regex.IsMatch(generalInformation.applicant_name, alphnumeric) || !Regex.IsMatch(generalInformation.qualification_code, numberpattern) ||
                !Regex.IsMatch(generalInformation.voter_id, alphnumeric) || !Regex.IsMatch(generalInformation.aadhaar_no, numberpattern) ||
                !Regex.IsMatch(generalInformation.applicant_type_code, numberpattern) || !Regex.IsMatch(generalInformation.category_id, numberpattern) ||
                !Regex.IsMatch(generalInformation.gender_code, charactersPattern) || !Regex.IsMatch(generalInformation.income, numberpattern) ||
                !Regex.IsMatch(generalInformation.rationcard_no, alphnumeric) || !Regex.IsMatch(generalInformation.social_status_code, numberpattern) ||
                !Regex.IsMatch(generalInformation.pancard_no, alphnumeric) || !Regex.IsMatch(generalInformation.kisan_creditcard_no, alphnumeric)
                )
            {
                return BadRequest("Data is Invalid");
            }
            ConnectionOpen(kon);
            string msg = "";
            string query = "INSERT INTO BeneficiaryGeneralInfo_PB(applicant_type_code,category_code,applicant_name,social_status_code,qualification_code,gender_code,age,emaiId,income,rationcard_no,pancard_no,voter_id,aadhaar_no,kisan_creditcard_no) Output Inserted.id VALUES (@applicant_type_code,@category_code,@applicant_name,@social_status_code,@qualification_code,@gender_code,@age,@emaiId,@income,@rationcard_no,@pancard_no,@voter_id,@aadhaar_no,@kisan_creditcard_no);";
            SqlCommand command = new SqlCommand(query, cons);
            cons.Open();
            command.Parameters.AddWithValue("@applicant_name", generalInformation.applicant_name);
            command.Parameters.AddWithValue("@income", generalInformation.income);
            command.Parameters.AddWithValue("@applicant_type_code", generalInformation.applicant_type_code);
            command.Parameters.AddWithValue("@voter_id", generalInformation.voter_id);
            command.Parameters.AddWithValue("@social_status_code", generalInformation.social_status_code);
            command.Parameters.AddWithValue("@aadhaar_no", generalInformation.aadhaar_no);
            command.Parameters.AddWithValue("@age", generalInformation.age);
            command.Parameters.AddWithValue("@category_code", generalInformation.category_id);
            command.Parameters.AddWithValue("@relation_name", generalInformation.relation_name);
            command.Parameters.AddWithValue("@qualification_code", generalInformation.qualification_code);
            command.Parameters.AddWithValue("@gender_code", generalInformation.gender_code);
            command.Parameters.AddWithValue("@emaiId", generalInformation.emaiId);
            command.Parameters.AddWithValue("@rationcard_no", generalInformation.rationcard_no);
            command.Parameters.AddWithValue("@pancard_no", generalInformation.pancard_no);
            command.Parameters.AddWithValue("@kisan_creditcard_no", generalInformation.kisan_creditcard_no);

            int i = command.ExecuteNonQuery();
            if (i == 1)
            {
                SqlDataReader dr = command.ExecuteReader();
                if (dr.Read())
                {
                    msg = dr["id"].ToString();
                }
            }

            return msg;
        }
        [HttpPost]
        [Route("UpdateMobileNumber")]
        public ActionResult<string> UpdateMobileNumber(string kon, string applRegNo, string mobileNo)
        {
            try
            {
                ConnectionOpen(kon);
                string tabname = check_create(kon, applRegNo.Substring(3, 2), applRegNo.Substring(1, 2), applRegNo.Substring(5, 2)); // Adjust based on your applRegNo format

                using (SqlCommand updateCmd = new SqlCommand(@"UPDATE " + tabname + @" SET mobile_no = @mobile_no WHERE appl_reg_no = @appl_reg_no", cons))
                {
                    updateCmd.Parameters.AddWithValue("@mobile_no", string.IsNullOrEmpty(mobileNo) ? DBNull.Value : (object)mobileNo);
                    updateCmd.Parameters.AddWithValue("@appl_reg_no", applRegNo);

                    cons.Open();
                    int rowsAffected = updateCmd.ExecuteNonQuery();
                    cons.Close();

                    if (rowsAffected > 0)
                    {
                        return Ok("Mobile number updated successfully.");
                    }
                    else
                    {
                        return "No record found with the provided Application Registration Number.";
                    }
                }
            }
            catch (Exception ex)
            {
                cons.Close();
                return BadRequest("Error: " + ex.Message);
            }
        }


        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> InsertFarmerAddress_PB(string kon, FarmerAddress farmerAddress)
        {

            if (string.IsNullOrEmpty(farmerAddress.state_code) || string.IsNullOrEmpty(farmerAddress.district_code) ||
                string.IsNullOrEmpty(farmerAddress.mandal_code) || string.IsNullOrEmpty(farmerAddress.panchayat_code) ||
                string.IsNullOrEmpty(farmerAddress.house_no) || string.IsNullOrEmpty(farmerAddress.street_location) ||
                string.IsNullOrEmpty(farmerAddress.pincode) || string.IsNullOrEmpty(farmerAddress.std_code) ||
                string.IsNullOrEmpty(farmerAddress.phone_residence) || string.IsNullOrEmpty(farmerAddress.mobile) ||
                string.IsNullOrEmpty(kon) || farmerAddress.id == 0
                )
            {
                return BadRequest("Data is Empty");
            }

            if (!Regex.IsMatch(farmerAddress.state_code, numberpattern) || !Regex.IsMatch(farmerAddress.district_code, numberpattern) ||
                !Regex.IsMatch(farmerAddress.mandal_code, numberpattern) || !Regex.IsMatch(farmerAddress.panchayat_code, numberpattern) ||
                !Regex.IsMatch(farmerAddress.house_no, specialcharspattern) || !Regex.IsMatch(farmerAddress.street_location, specialcharspattern) ||
                !Regex.IsMatch(farmerAddress.pincode, numberpattern) || !Regex.IsMatch(farmerAddress.std_code, numberpattern) ||
                !Regex.IsMatch(farmerAddress.phone_residence, numberpattern) || !Regex.IsMatch(farmerAddress.mobile, specialcharspattern)
                )
            {
                return BadRequest("Data is Invalid");
            }
            ConnectionOpen(kon);
            string msg = "";
            string query = "INSERT INTO FarmerAddressInformation_PB(id,state_code,district_code,mandal_code,panchayat_code,village_code,house_no,Street_location,pincode,std_code,phone_residence,mobile) VALUES (@id,@state_code,@district_code,@mandal_code,@panchayat_code,@village_code,@house_no,@Street_location,@pincode,@std_code,@phone_residence,@mobile);";
            SqlCommand command = new SqlCommand(query, cons);
            cons.Open();
            command.Parameters.AddWithValue("@id", farmerAddress.id);
            command.Parameters.AddWithValue("@state_code", farmerAddress.state_code);
            command.Parameters.AddWithValue("@district_code", farmerAddress.district_code);
            command.Parameters.AddWithValue("@mandal_code", farmerAddress.mandal_code);
            command.Parameters.AddWithValue("@panchayat_code", farmerAddress.panchayat_code);
            command.Parameters.AddWithValue("@village_code", farmerAddress.village_code);
            command.Parameters.AddWithValue("@house_no", farmerAddress.house_no);
            command.Parameters.AddWithValue("@pincode", farmerAddress.pincode);
            command.Parameters.AddWithValue("@std_code", farmerAddress.std_code);
            command.Parameters.AddWithValue("@phone_residence", farmerAddress.phone_residence);
            command.Parameters.AddWithValue("@Street_location", farmerAddress.street_location);
            command.Parameters.AddWithValue("@mobile", farmerAddress.mobile);

            int i = command.ExecuteNonQuery();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            return msg;
        }

        
        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> InsertFarmerAddress(string kon, FarmerAddress farmerAddress)
        {

            if (string.IsNullOrEmpty(farmerAddress.state_code) || string.IsNullOrEmpty(farmerAddress.district_code) ||
                string.IsNullOrEmpty(farmerAddress.mandal_code) || string.IsNullOrEmpty(farmerAddress.panchayat_code) ||
                string.IsNullOrEmpty(farmerAddress.house_no) || string.IsNullOrEmpty(farmerAddress.street_location) ||
                string.IsNullOrEmpty(farmerAddress.pincode) || string.IsNullOrEmpty(farmerAddress.std_code) ||
                string.IsNullOrEmpty(farmerAddress.phone_residence) || string.IsNullOrEmpty(farmerAddress.mobile) ||
                string.IsNullOrEmpty(kon) || farmerAddress.id == 0
                )
            {
                return BadRequest("Data is Empty");
            }

            if (!Regex.IsMatch(farmerAddress.state_code, numberpattern) || !Regex.IsMatch(farmerAddress.district_code, numberpattern) ||
                !Regex.IsMatch(farmerAddress.mandal_code, numberpattern) || !Regex.IsMatch(farmerAddress.panchayat_code, numberpattern) ||
                !Regex.IsMatch(farmerAddress.house_no, specialcharspattern) || !Regex.IsMatch(farmerAddress.street_location, specialcharspattern) ||
                !Regex.IsMatch(farmerAddress.pincode, numberpattern) || !Regex.IsMatch(farmerAddress.std_code, numberpattern) ||
                !Regex.IsMatch(farmerAddress.phone_residence, numberpattern) || !Regex.IsMatch(farmerAddress.mobile, specialcharspattern)
                )
            {
                return BadRequest("Data is Invalid");
            }
            ConnectionOpen(kon);
            string msg = "";
            string query = "INSERT INTO FarmerAddressInformation(id,state_code,district_code,mandal_code,panchayat_code,village_code,house_no,Street_location,pincode,std_code,phone_residence,mobile) VALUES (@id,@state_code,@district_code,@mandal_code,@panchayat_code,@village_code,@house_no,@Street_location,@pincode,@std_code,@phone_residence,@mobile);";
            SqlCommand command = new SqlCommand(query, cons);
            cons.Open();
            command.Parameters.AddWithValue("@id", farmerAddress.id);
            command.Parameters.AddWithValue("@state_code", farmerAddress.state_code);
            command.Parameters.AddWithValue("@district_code", farmerAddress.district_code);
            command.Parameters.AddWithValue("@mandal_code", farmerAddress.mandal_code);
            command.Parameters.AddWithValue("@panchayat_code", farmerAddress.panchayat_code);
            command.Parameters.AddWithValue("@village_code", farmerAddress.village_code);
            command.Parameters.AddWithValue("@house_no", farmerAddress.house_no);
            command.Parameters.AddWithValue("@pincode", farmerAddress.pincode);
            command.Parameters.AddWithValue("@std_code", farmerAddress.std_code);
            command.Parameters.AddWithValue("@phone_residence", farmerAddress.phone_residence);
            command.Parameters.AddWithValue("@Street_location", farmerAddress.street_location);
            command.Parameters.AddWithValue("@mobile", farmerAddress.mobile);

            int i = command.ExecuteNonQuery();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            return msg;
        }

        
        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> InsertFarmerFarmerBankDetail_PB(string kon, FarmerBankDetails farmerBankDetails)
        {

            if (string.IsNullOrEmpty(farmerBankDetails.bank_code) || string.IsNullOrEmpty(farmerBankDetails.branch_code) ||
               string.IsNullOrEmpty(farmerBankDetails.ifsc_code) || string.IsNullOrEmpty(farmerBankDetails.account_no) ||
               string.IsNullOrEmpty(kon) || farmerBankDetails.id == 0
               )
            {
                return BadRequest("Data is Empty");
            }

            if (!Regex.IsMatch(farmerBankDetails.bank_code, numberpattern) || !Regex.IsMatch(farmerBankDetails.branch_code, numberpattern) ||
                !Regex.IsMatch(farmerBankDetails.ifsc_code, alphnumeric) || !Regex.IsMatch(farmerBankDetails.account_no, specialcharspattern)
                )
            {
                return BadRequest("Data is Invalid");
            }
            ConnectionOpen(kon);
            string msg = "";
            string query = "INSERT INTO FarmerBankInformation_PB(id,bank_code,branch_code,ifsc_code,account_no) VALUES (@id,@bank_code,@branch_code,@ifsc_code,@account_no);";
            SqlCommand command = new SqlCommand(query, cons);
            cons.Open();
            command.Parameters.AddWithValue("@id", farmerBankDetails.id);
            command.Parameters.AddWithValue("@bank_code", farmerBankDetails.bank_code);
            command.Parameters.AddWithValue("@branch_code", farmerBankDetails.branch_code);
            command.Parameters.AddWithValue("@ifsc_code", farmerBankDetails.ifsc_code);
            command.Parameters.AddWithValue("@account_no", farmerBankDetails.account_no);
            int i = command.ExecuteNonQuery();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            return msg;
        }

        
        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> InsertFarmerFarmerBankDetail(string kon, FarmerBankDetails farmerBankDetails)
        {

            if (string.IsNullOrEmpty(farmerBankDetails.bank_code) || string.IsNullOrEmpty(farmerBankDetails.branch_code) ||
                string.IsNullOrEmpty(farmerBankDetails.ifsc_code) || string.IsNullOrEmpty(farmerBankDetails.account_no) ||
                string.IsNullOrEmpty(kon) || farmerBankDetails.id == 0
                )
            {
                return BadRequest("Data is Empty");
            }

            if (!Regex.IsMatch(farmerBankDetails.bank_code, numberpattern) || !Regex.IsMatch(farmerBankDetails.branch_code, numberpattern) ||
                !Regex.IsMatch(farmerBankDetails.ifsc_code, alphnumeric) || !Regex.IsMatch(farmerBankDetails.account_no, specialcharspattern)
                )
            {
                return BadRequest("Data is Invalid");
            }


            ConnectionOpen(kon);
            string msg = "";
            string query = "INSERT INTO FarmerBankInformation(id,bank_code,branch_code,ifsc_code,account_no) VALUES (@id,@bank_code,@branch_code,@ifsc_code,@account_no);";
            SqlCommand command = new SqlCommand(query, cons);
            cons.Open();
            command.Parameters.AddWithValue("@id", farmerBankDetails.id);
            command.Parameters.AddWithValue("@bank_code", farmerBankDetails.bank_code);
            command.Parameters.AddWithValue("@branch_code", farmerBankDetails.branch_code);
            command.Parameters.AddWithValue("@ifsc_code", farmerBankDetails.ifsc_code);
            command.Parameters.AddWithValue("@account_no", farmerBankDetails.account_no);
            int i = command.ExecuteNonQuery();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            return msg;
        }

        
        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> InsertFarmerLandDetails(string kon, FarmerLanddetails farmer)
        {
            if (string.IsNullOrEmpty(farmer.year_code) || string.IsNullOrEmpty(farmer.dept_code) ||
               string.IsNullOrEmpty(farmer.mandal_code_ll) || string.IsNullOrEmpty(farmer.servey_no) ||
                string.IsNullOrEmpty(farmer.state_code_ll) || string.IsNullOrEmpty(farmer.district_code_ll) ||
                string.IsNullOrEmpty(farmer.panchayat_code_ll) || string.IsNullOrEmpty(farmer.village_code_ll) ||
                string.IsNullOrEmpty(kon) || farmer.id == 0
                )
            {
                return BadRequest("Data is Empty");
            }

            if (!Regex.IsMatch(farmer.year_code, numberpattern) || !Regex.IsMatch(farmer.dept_code, numberpattern) ||
                !Regex.IsMatch(farmer.mandal_code_ll, numberpattern) || !Regex.IsMatch(farmer.district_code_ll, numberpattern) ||
                !Regex.IsMatch(farmer.state_code_ll, numberpattern) || !Regex.IsMatch(farmer.servey_no, specialcharspattern) ||
                !Regex.IsMatch(farmer.panchayat_code_ll, numberpattern) || !Regex.IsMatch(farmer.village_code_ll, numberpattern) ||
                !Regex.IsMatch(kon, numberpattern) || !Regex.IsMatch(farmer.id.ToString(), numberpattern)
                )
            {
                return BadRequest("Data is Invalid");
            }
            ConnectionOpen(kon);
            string msg = "";
            string query = "INSERT INTO FarmerDeptLandInformation(id,year_code,dept_code,tot_land,servey_no,state_code_ll,district_code_ll,mandal_code_ll,panchayat_code_ll,village_code_ll) VALUES (@id,@year_code,@dept_code,@tot_land,@servey_no,@state_code_ll,@district_code_ll,@mandal_code_ll,@panchayat_code_ll,@village_code_ll);";
            SqlCommand command = new SqlCommand(query, cons);
            cons.Open();
            command.Parameters.AddWithValue("@id", farmer.id);
            command.Parameters.AddWithValue("@year_code", farmer.year_code);
            command.Parameters.AddWithValue("@dept_code", farmer.dept_code);
            command.Parameters.AddWithValue("@tot_land", farmer.tot_land);
            command.Parameters.AddWithValue("@servey_no", farmer.servey_no);
            command.Parameters.AddWithValue("@state_code_ll", farmer.state_code_ll);
            command.Parameters.AddWithValue("@district_code_ll", farmer.district_code_ll);
            command.Parameters.AddWithValue("@mandal_code_ll", farmer.mandal_code_ll);
            command.Parameters.AddWithValue("@panchayat_code_ll", farmer.panchayat_code_ll);
            command.Parameters.AddWithValue("@village_code_ll", farmer.village_code_ll);
            int i = command.ExecuteNonQuery();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            cons.Close();
            return msg;
        }


        private string check_create(string kon, string statecd, string yearcd, string districtcd)
        {
            string tabename, tabexit;
            tabename = tablename(statecd, yearcd, districtcd);
            tabexit = checktable(tabename, kon);
            if (tabexit == "0")
            {
                tabexit = createtablenpb(statecd, districtcd, yearcd, kon);
                if (tabexit == "success")
                    return tabename;
                else
                    return tabename;

            }
            else
            {
                return tabexit;
            }
        }
        private string createtablenpb(string statecd, string distcd, string yearcd, string kon)
        {
            ConnectionOpen(kon);

            string stname, year1, year2, year;

            //year1 = yearcd.Substring(2, 2);
            //year2 = yearcd.Substring(7, 2);
            //year = year1 + year2;
            year = yearcd + (Convert.ToInt32(yearcd) + 1).ToString();
            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }

            try
            {
                SqlCommand cmd = new SqlCommand("CREATE TABLE [dbo].[" + stname + "_bm" + year  + "]([state_code] [nvarchar](2) NOT NULL,[district_code] [nvarchar](2) NOT NULL,[division_code] [nvarchar](2) NULL,[mandal_code] [nvarchar](2) NOT NULL,[panchayat_code] [nvarchar](2) NULL,[village_code] [nvarchar](3) NULL,[habitation_code] [nvarchar](3) NULL,[appl_reg_no] [nvarchar](20) NOT NULL,[date_appl] [DateTime] NULL,[appl_type] [nvarchar](2) NULL,[applicant_name] [nvarchar](30) NULL,[applicant_sirname] [nvarchar](15) NULL,[so_wo_do_ho] [nvarchar](1) NULL,[gender] [nvarchar](1) NULL,[swdh_name] [nvarchar](30) NULL,[relation_applicant] [nvarchar](1) NULL,[h_no] [nvarchar](20) NULL,[street_location] [nvarchar](50) NULL,[email_id] [nvarchar](50) NULL,[pin_code] [nvarchar](6) NULL,[mobile_no] [nvarchar](12) NULL,[std_code] [nvarchar](5) NULL,[phone_resi] [nvarchar](8) NULL,[fax_no] [nvarchar](12) NULL,[Ration_no] [nvarchar](25) NULL,[Ellection_no] [nvarchar](25) NULL,[Aadhaar_no] [nvarchar](25) NULL,[Profession] [nvarchar](25) NULL,[income] [nvarchar](25) NULL,[applicant_age] [int] NULL,[caste_code] [nvarchar](2) NULL,[category_code] [nvarchar](2) NULL,[qualification_code] [nvarchar](2) NULL,[dept_code] [nvarchar](8) NULL,[scheme_code] [nvarchar](2) NULL,[year_code] [nvarchar](2) NULL,[survey_no] [nvarchar](15) NULL,[land_area_own] [decimal](10, 3) NULL,[ll_state_code] [nvarchar](2) NULL,[ll_district_code] [nvarchar](2) NULL,[ll_mandal_code] [nvarchar](2) NULL,[ll_panchayat_code] [nvarchar](2) NULL,[ll_village_code] [nvarchar](3) NULL,[ll_habitation_code] [nvarchar](3) NULL,[pan_card_no] [nvarchar](15) NULL,[Kissan_card_no] [nvarchar](15) NULL,[unit_code] [nvarchar](4) NULL,[appli_status_bc] [nvarchar](1) NULL,[appli_status_ac] [nvarchar](1) NULL,[adh_approval] [nvarchar](1) NULL,[adh_approved_date] [DateTime] NULL,[pre_counsel_date] [DateTime] NULL,[counsel_time] [nvarchar](15) NULL,[counsel_place] [nvarchar](50) NULL,[counsel_docs] [nvarchar](100) NULL,[counsel_status] [nvarchar](1) NULL,[bank_code] [nvarchar](3) NULL,[branch_code] [nvarchar](3) NULL,[branch_ECS_code] [nvarchar](15) NULL,[account_no] [nvarchar](20) NULL,[adh_code] [nvarchar](10) NULL,[ho_code] [nvarchar](10) NULL,[ppb_no] [nvarchar](30) NULL,[khatha_no] [nvarchar](30) NULL,[photo_id] [varchar](20) NULL,[photo] [image] NULL,[photo_type] [varchar](20) NULL,[ror_id] [nvarchar](20) NULL,[ror] [image] NULL,[ror_type] [nvarchar](20) NULL,[Passbook_id] [nvarchar](20) NULL,[passbook] [image] NULL,[passbook_type] [nvarchar](20) NULL,[docs_upload_status] [bit] NULL,[remarks1] [nvarchar](150) NULL,[remarks2] [nvarchar](150) NULL,[Loc_name] [nvarchar](50) NULL,[Loc_relation] [nvarchar](50) NULL,[Loc_location] [nvarchar](50) NULL,[agency_code] [nvarchar](3) NULL,[agency_regno] [nvarchar](20) NULL,[year_main] [nvarchar](5) NULL,[Attended_Not] [nvarchar](2) NULL,[Attended_Not_no] [nvarchar](3) NULL,Attended_Not_Date [DateTime] NULL,[IsDeleted] [bit] NULL DEFAULT ((0)),[UserName] [nvarchar](50) NULL,[IPAddress] [nvarchar](16) NULL,[Date_created] [DateTime] NULL,[Time] [nvarchar](20) NULL,[IsAadhar] [nvarchar](2) NULL,[EIDno] [nvarchar](20) NULL,[Uniqueid1] [nvarchar](30) NULL,[Uniqueid2] [nvarchar](30) NULL,Aadhaar_Hash varbinary(8000),Mobile_Hash varbinary(8000),Accountno_Hash varbinary(8000),[DOB] [nvarchar](20) NULL,[VLE_no] [nvarchar](20) NULL,[Pref_Lang] [nvarchar](20) NULL,[NREGA_card] [nvarchar](20) NULL,[Ownership] [nvarchar](20) NULL,[DagKhasra_no] [nvarchar](20) NULL,[HoH_EpicNo] [nvarchar](20) NULL,[voterid_no] [nvarchar](20) NULL,[driving_lic] [nvarchar](20) NULL,[passport_no] [nvarchar](20) NULL,[scheme_nonmfmb] [nvarchar](20) NULL, CONSTRAINT [PK_" + stname + "_bm" + year  + "] PRIMARY KEY CLUSTERED ([state_code] ASC,[district_code] ASC,[mandal_code] ASC,[appl_reg_no] ASC) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY]", cons);
                cons.Open();
                int i = cmd.ExecuteNonQuery();
                cons.Close();



                //cmd = new SqlCommand("CREATE TABLE [dbo].[" + stname + "_Sch" + year  + "]([appl_reg_no] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,	[year_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,[dept_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,[scheme_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,[component_type_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,[component_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,[sub_component_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,[crop_item_code] [nvarchar](3) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,[irrigation_source_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[soiltype_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[landtype_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[survey_no] [nvarchar](15) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,[land_area_own] [decimal](10, 3) NULL,[land_area] [decimal](10, 3) NULL,[ll_state_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[ll_district_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[ll_mandal_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[ll_panchayat_code] [nvarchar](2) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[ll_village_code] [nvarchar](3) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[ll_habitation_code] [nvarchar](3) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[unit_code] [nvarchar](4) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[drip_irrigation] [nvarchar](1) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[applied_apmip] [nvarchar](1) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[bore_well] [nvarchar](1) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[vermi_compost] [nvarchar](1) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,[pumps] [nvarchar](20) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,CONSTRAINT [PK_" + stname + "_Sch" + year  + "] PRIMARY KEY CLUSTERED ([appl_reg_no] ASC,[year_code] ASC,[dept_code] ASC,[scheme_code] ASC,[component_type_code] ASC,[component_code] ASC,[sub_component_code] ASC,[crop_item_code] ASC,[survey_no] ASC) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY]", cons);
                //cons.Open();
                //cmd.ExecuteNonQuery();
                //cons.Close();          


                //return stname + "_bm" + year ;

                try
                {
                    SqlCommand cmd1 = new SqlCommand("CREATE TABLE [dbo].[" + stname + "_Sch" + year  + "]([appl_reg_no] [nvarchar](20),[year_code] [nvarchar](2) NOT NULL,[dept_code] [nvarchar](2) NOT NULL,[scheme_code] [nvarchar](2) NOT NULL,[component_type_code] [nvarchar](2)  NOT NULL,[component_code] [nvarchar](2)  NOT NULL,[sub_component_code] [nvarchar](2)  NOT NULL,[crop_item_code] [nvarchar](3)  NOT NULL,[irrigation_source_code] [nvarchar](2)  NULL,[soiltype_code] [nvarchar](2)  NULL,[landtype_code] [nvarchar](2)  NULL,[survey_no] [nvarchar](15)  NOT NULL,[land_area_own] [decimal](10, 3) NULL,[land_area] [decimal](10, 3) NULL,[ll_state_code] [nvarchar](2)  NULL,[ll_district_code] [nvarchar](2)  NULL,[ll_mandal_code] [nvarchar](2)  NULL,[ll_panchayat_code] [nvarchar](2)  NULL,[ll_village_code] [nvarchar](3)  NULL,[ll_habitation_code] [nvarchar](3)  NULL,[unit_code] [nvarchar](4)  NULL,[drip_irrigation] [nvarchar](1)  NULL,[applied_apmip] [nvarchar](1)  NULL,[bore_well] [nvarchar](1)  NULL,[vermi_compost] [nvarchar](1)  NULL,[pumps] [nvarchar](20)  NULL,[No_plants_planted]	[int] NULL,[subsidy_allowed] [decimal](18, 2) NULL,[no_plants] [int] NULL,[survival_percentage]	[decimal](18, 2) NULL,[proceeding_dhma]	[nvarchar](100)	NULL,[proceeding_dhma_date]	[datetime] NULL,[proceeding_finapp]	[nvarchar](100)	NULL,[proceeding_finapp_date] [datetime] NULL,[proceeding_brel]	[nvarchar](100)	NULL,[proceeding_brel_date]	[datetime] NULL,[Cluster_group_id]	[nvarchar](50),pre_sanction_outward	nvarchar(50),pre_sanction_months	nvarchar(5),agency	nvarchar(3),changesdone	nvarchar(200),changesip	nvarchar(100),changesdate	datetime,PPO_Approval nvarchar(1),PPO_Approval_date datetime,PPO_Approval_R nvarchar(100),DPPO_Approval nvarchar(1),DPPO_Approval_date datetime,DPPO_Approval_R nvarchar(100),[PPO_A_Approval][nvarchar](1) NULL,    [PPO_A_Approval_date][datetime] NULL,    [PPO_A_Approval_R][nvarchar](100) NULL,    [Farmer_App][nvarchar](1) NULL,    [PPO_AB_Approval][nvarchar](1) NULL,    [PPO_AB_Approval_date][datetime] NULL,    [PPO_AB_Approval_R][nvarchar](100) NULL,    [PPO_AD_Approval][nvarchar](1) NULL,    [PPO_AD_Approval_date][datetime] NULL,    [PPO_AD_Approval_R][nvarchar](100) NULL,    [Farmer_App_date][datetime] NULL,    [Agency_ppo][nvarchar](10) NULL,    [Pre_Date][datetime] NULL,    [Pre_F_App][nvarchar](10) NULL,    [Pre_F_App_DOC][nvarchar](20) NULL,    [Pre_re_upload][datetime] NULL,    [BScru_R][datetime] NULL,    [PPO_Appo_Approval][nvarchar](1) NULL,    [PPO_Appo_Approval_date][datetime] NULL,    [Scheme_date_reg][datetime] NULL DEFAULT GETDATE(),    [PPO_Appo_Approval_R][nvarchar](100) NULL,[MIID] [nvarchar](100) NULL,[MI_check] [nvarchar](6) NULL,	[IBDC_Approval] [nvarchar](2) NULL,	[IBDC_Approval_Date] [datetime] NULL,	[IBDC_Approval_Reason] [nvarchar](100) NULL,	[SSO_Approval] [nvarchar](2) NULL,	[SSO_Approval_Date] [datetime] NULL,	[SSO_Approval_Reason] [nvarchar](100) NULL,	[objection_check] [nvarchar](1) NULL,	[objection_remarks] [nvarchar](100) NULL,	[objection_date] [datetime] NULL,	[counsel_status_blk] [nvarchar](1) NULL,	[counsel_date_blk] [datetime] NULL,	[counsel_rmk_blk] [nvarchar](100) NULL,	[counsel_status_dis] [nvarchar](1) NULL,	[counsel_date_dis] [datetime] NULL,	[counsel_rmk_dis] [nvarchar](100) NULL,	[counsel_time] [nvarchar](15) NULL,	[counsel_place] [nvarchar](50) NULL,	[counsel_docs] [nvarchar](100) NULL,	[counsel_date_blk_prev1] [datetime] NULL,	[counsel_date_dis_prev1] [datetime] NULL,	[objection_date_prev1] [datetime] NULL,	[counsel_date_blk_prev2] [datetime] NULL,	[counsel_date_dis_prev2] [datetime] NULL,	[objection_date_prev2] [datetime] NULL,	[counsel_date_rej_blk] [datetime] NULL,	[counsel_date_rej_dis] [datetime] NULL,	[counsel_date_rej_blk1] [datetime] NULL,	[counsel_date_rej_dis1] [datetime] NULL,	[counsel_date_rej_blk2] [datetime] NULL,	[counsel_date_rej_dis2] [datetime] NULL,	[date_sch_filing] [datetime] NULL,CONSTRAINT [PK_" + stname + "_Sch" + year  + "] PRIMARY KEY CLUSTERED ([appl_reg_no] ASC,[year_code] ASC,[dept_code] ASC,[scheme_code] ASC,[component_type_code] ASC,[component_code] ASC,[sub_component_code] ASC,[crop_item_code] ASC,[survey_no] ASC) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY]", cons);
                    cons.Open();
                    cmd1.ExecuteNonQuery();
                    cons.Close();
                }
                catch
                {
                    cons.Close();
                }

                try
                {
                    //Stage Spec Tabel
                    SqlCommand cmd2 = new SqlCommand("CREATE TABLE [dbo].[" + stname + "_StageInspec" + year  + "]([appl_reg_no] [nvarchar](20) NOT NULL,[component_type_code] [nvarchar](2) NOT NULL,[component_code] [nvarchar](2) NOT NULL,[sub_component_code] [nvarchar](2) NOT NULL,[crop_item_code] [nvarchar](3) NOT NULL,[survey_no] [nvarchar](15) NOT NULL,[stage_code] [nvarchar](3) NOT NULL,[land_area_approved] [decimal](10, 3) NULL,[year_code] [nvarchar](2) NULL,[stage_status] [bit] NULL,[insp_FC] [bit] NULL,[insp_BO] [bit] NULL,[insp_DO] [bit] NULL,[bill_invoice_id] [nvarchar](25) NULL,[bill_invoice_name] [nvarchar](25) NULL,[bill_invoice] [image] NULL,[stage_photo_id] [nvarchar](25) NULL,[stage_photo_name] [nvarchar](25) NULL,[Stage_photo] [image] NULL,[eligible_subsidy] [decimal](18, 2) NULL,[status_disb] [decimal](18, 2) NULL,[sub_amount_rel] [decimal](18, 2) NULL,[rel_date] [date] NULL,[cheque_no] [nvarchar](25) NULL,[cheque_date] [date] NULL,[bank_release_status] [bit] NULL,[bank_transid] [nvarchar](30) NULL,[farmer_share] [decimal](16, 2) NULL,[hda_share] [decimal](16, 2) NULL,[agency_share] [decimal](16, 2) NULL,[hda_name] [nvarchar](50) NULL,[agency_name] [nvarchar](50) NULL,[hda_bank_code] [nvarchar](50) NULL,[agency_bank_code] [nvarchar](50) NULL,[hda_branch_code] [nvarchar](50) NULL,[agency_branch_code] [nvarchar](50) NULL,[hda_account_no] [nvarchar](50) NULL,[agency_account_no] [nvarchar](50) NULL,[hda_ifsc] [nvarchar](50) NULL,[agency_ifsc] [nvarchar](50) NULL,[farmer_share2] [decimal](18, 2) NULL,[farmer_share3] [decimal](18, 2) NULL,[hda_share2] [decimal](18, 2) NULL,[hda_share3] [decimal](18, 2) NULL,[agency_share2] [decimal](18, 2) NULL,[agency_share3] [decimal](18, 2) NULL,[inst_date] [date] NULL,[inst_date2] [date] NULL,[inst_date3] [date] NULL,[Installments] [nvarchar](3) NULL,[AdhtoEd] [nvarchar](3) NULL,[AdhtoEd_date] [date] NULL,[AdhRemarks] [nvarchar](200) NULL,[findhmapproval] [nvarchar](5) NULL,[findhmapproval_date] [date] NULL,[finapproval_installments] [nvarchar](5) NULL,[rejadh_date] [date] NULL,[Installment_no_approved] [int] NULL,[EdtoCoh] [nvarchar](5) NULL,[EdtoCoh_date] [date] NULL,[CohApproval] [nvarchar](5) NULL,[CohApproval_date] [date] NULL,[Edpaymentpaid] [nvarchar](5) NULL,[Edpaymentpaid_date] [date] NULL,[AdhtoEd2] [nvarchar](3) NULL,[AdhtoEd_date2] [date] NULL,[AdhRemarks2] [nvarchar](200) NULL,[findhmapproval2] [nvarchar](5) NULL,[findhmapproval_date2] [date] NULL,[finapproval_installments2] [nvarchar](5) NULL,[rejadh_date2] [date] NULL,[EdtoCoh2] [nvarchar](5) NULL,[EdtoCoh_date2] [date] NULL,[CohApproval2] [nvarchar](5) NULL,[CohApproval_date2] [date] NULL,[Edpaymentpaid2] [nvarchar](5) NULL,[Edpaymentpaid_date2] [date] NULL,[AdhtoEd3] [nvarchar](3) NULL,[AdhtoEd_date3] [date] NULL,[AdhRemarks3] [nvarchar](200) NULL,[findhmapproval3] [nvarchar](5) NULL,[findhmapproval_date3] [date] NULL,[finapproval_installments3] [nvarchar](5) NULL,[rejadh_date3] [date] NULL,[EdtoCoh3] [nvarchar](5) NULL,[EdtoCoh_date3] [date] NULL,[CohApproval3] [nvarchar](5) NULL,[CohApproval_date3] [date] NULL,[Edpaymentpaid3] [nvarchar](5) NULL,[Edpaymentpaid_date3] [date] NULL,[CohRemarks] [nvarchar](200) NULL,[rejcoh_date] [date] NULL,[edRemarks] [nvarchar](200) NULL,[rejed_date] [date] NULL,[CohRemarks1] [nvarchar](200) NULL,[rejcoh_date1] [date] NULL,[edRemarks1] [nvarchar](200) NULL,[rejed_date1] [date] NULL,[CohRemarks2] [nvarchar](200) NULL,[rejcoh_date2] [date] NULL,[edRemarks2] [nvarchar](200) NULL,[rejed_date2] [date] NULL,[Edpaymentedit] [date] NULL,[Ftrno1] [nvarchar](15) NULL,[Ftrno2] [nvarchar](15) NULL,[Ftrno3] [nvarchar](15) NULL,[Paymentmode1] [nvarchar](5) NULL,[Paymentmode2] [nvarchar](5) NULL,[Paymentmode3] [nvarchar](5) NULL,[Check_no1] [nvarchar](50) NULL,[Check_no2] [nvarchar](50) NULL,[Check_no3] [nvarchar](50) NULL,[Check_date1] [datetime] NULL,[Check_date2] [datetime] NULL,[Check_date3] [datetime] NULL,[Payment_MMode] [nchar](10) NULL,[Farm_acc_check] [nchar](10) NULL,[Hda_acc_check] [nchar](10) NULL,[Agy_acc_check] [nchar](10) NULL,[Payment_M_Done] [nvarchar](2) NULL,[Payment_M_Done2] [nvarchar](2) NULL,[Payment_M_Done3] [nvarchar](2) NULL,[TDS] [decimal](18, 2) NULL,Critical_Edit	nchar(10),Edpaymentpaid_date_org	date,Edpaymentpaid_date_org2	date,Edpaymentpaid_date_org3	date,CONSTRAINT [PK_" + stname + "_StageInspec" + year + "_npb] PRIMARY KEY CLUSTERED ([appl_reg_no] ASC,[component_type_code] ASC,[component_code] ASC,[sub_component_code] ASC,[crop_item_code] ASC,[survey_no] ASC,[stage_code] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]", cons);
                    cons.Open();
                    cmd2.ExecuteNonQuery();
                    cons.Close();
                }
                catch
                {
                    cons.Close();
                    //return "exist";
                }
                return "success";
            }
            catch (Exception)
            {
                return "exist";
                cons.Close();

            }
        }


        [HttpGet]
        [Route("[action]")]
        public string getRegNo(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            string reg = string.Empty, sqlStr = String.Empty;
            sqlStr = "Select max(appl_reg_no) as MAXNUM from " + tabname + " where appl_reg_no like '" + regno + "%'";
            cons.Open();
            SqlCommand cmd = new SqlCommand(sqlStr, cons);
            SqlDataReader drAppli_reg = cmd.ExecuteReader();
            while (drAppli_reg.Read())
            {
                reg = drAppli_reg[0].ToString().Trim();
            }
            cons.Close();
            return reg;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Districts> getDistricts(string kon, string state_code)
        {
            ConnectionOpen(kon);
            List<Districts> lstdistricts = new List<Districts>();
            SqlCommand cmd = new SqlCommand("Select * from district_master where state_code=@state", cons);
            cmd.Parameters.AddWithValue("@state", state_code);
            cons.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                Districts districts = new Districts();
                districts.district_code = rdr["district_code"].ToString();
                districts.district_name = rdr["district_name"].ToString();
                lstdistricts.Add(districts);
            }
            cons.Close();
            return lstdistricts;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Mandals> getMandals(string kon, string state_code, string district_code)
        {
            ConnectionOpen(kon);
            List<Mandals> lstmandals = new List<Mandals>();
            SqlCommand cmd = new SqlCommand("Select * from mandal_master where state_code=@state and district_code = @district", cons);
            cmd.Parameters.AddWithValue("@state", state_code);
            cmd.Parameters.AddWithValue("@district", district_code);
            cons.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                Mandals mandals = new Mandals();
                mandals.Mandal_code = rdr["mandal_code"].ToString();
                mandals.Mandal_name = rdr["mandal_name"].ToString();
                lstmandals.Add(mandals);
            }
            cons.Close();
            return lstmandals;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Panchayat1> getPanchayats(string kon, string state_code, string district_code, string mandal_code)
        {
            ConnectionOpen(kon);
            List<Panchayat1> lstpanchayats = new List<Panchayat1>();
            SqlCommand cmd = new SqlCommand("Select * from panchayat_master where state_code=@state and district_code = @district and mandal_code=@mandal", cons);
            cmd.Parameters.AddWithValue("@state", state_code);
            cmd.Parameters.AddWithValue("@district", district_code);
            cmd.Parameters.AddWithValue("@mandal", mandal_code);
            cons.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                Panchayat1 panchayat = new Panchayat1();
                panchayat.panchayat_code = rdr["panchayat_code"].ToString();
                panchayat.panchayat_name = rdr["panchayat_name"].ToString();
                lstpanchayats.Add(panchayat);
            }
            cons.Close();
            return lstpanchayats;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Villages> getVillages(string kon, string state_code, string district_code, string mandal_code, string panchayat_code)
        {
            ConnectionOpen(kon);
            List<Villages> lstvillages = new List<Villages>();
            SqlCommand cmd = new SqlCommand("Select * from village_master where state_code=@state and district_code = @district and mandal_code=@mandal and panchayat_code=@panchayat", cons);
            cmd.Parameters.AddWithValue("@state", state_code);
            cmd.Parameters.AddWithValue("@district", district_code);
            cmd.Parameters.AddWithValue("@mandal", mandal_code);
            cmd.Parameters.AddWithValue("@panchayat", panchayat_code);
            cons.Open();
            SqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                Villages villages = new Villages();
                villages.village_code = rdr["village_code"].ToString();
                villages.village_name = rdr["village_name"].ToString();
                lstvillages.Add(villages);
            }
            cons.Close();
            return lstvillages;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Departments> getDepartments(string kon)
        {
            ConnectionOpen(kon);
            List<Departments> lstDepartments = new List<Departments>();
            SqlCommand cmd = new SqlCommand("select * from department_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Departments departments = new Departments();
                departments.department_code = dr["dept_code"].ToString();
                departments.department_name = dr["dept_name"].ToString();
                lstDepartments.Add(departments);
            }
            return lstDepartments;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Scheme> getSchemse(string kon, string dept_code)
        {
            ConnectionOpen(kon);
            List<Scheme> lstschemes = new List<Scheme>();
            SqlCommand cmd = new SqlCommand("select S_Schemecode,S_Schemename from SScheme_master where dept_code = @dept_code", cons);
            cmd.Parameters.AddWithValue("@dept_code", dept_code);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Scheme schemes = new Scheme();
                schemes.scheme_code = dr["S_Schemecode"].ToString();
                schemes.scheme_name = dr["S_Schemename"].ToString();
                lstschemes.Add(schemes);
            }
            return lstschemes;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Scheme> getSchemsepb(string kon, string dept_code)
        {
            ConnectionOpen(kon);
            List<Scheme> lstschemes = new List<Scheme>();
            SqlCommand cmd = new SqlCommand("select * from scheme_master where dept_code = @dept_code", cons);
            cmd.Parameters.AddWithValue("@dept_code", dept_code);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Scheme schemes = new Scheme();
                schemes.scheme_code = dr["scheme_code"].ToString();
                schemes.scheme_name = dr["scheme_name"].ToString();
                lstschemes.Add(schemes);
            }
            return lstschemes;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<ComponentType> getComponenttypes(string kon, string dept_code,string scheme)
        {
            ConnectionOpen(kon);
            List<ComponentType> lstcomponents = new List<ComponentType>();
            SqlCommand cmd = new SqlCommand("SELECT c.dept_code,c.scheme_code,component_type_code, component_type_name FROM component_type_master c inner join scheme_master as s on s.dept_code=c.dept_code and s.scheme_code=c.scheme_code Where c.scheme_code in ('07','31','32') and c.dept_code='" + dept_code + "' and s.scheme_code='"+ scheme + "' ORDER BY component_type_code", cons);
            //   cmd.Parameters.AddWithValue("@dept_code", dept_code);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ComponentType componentType = new ComponentType();
                componentType.component_type_code = dr["component_type_code"].ToString();
                componentType.component_type_name = dr["component_type_name"].ToString();
                lstcomponents.Add(componentType);
            }
            return lstcomponents;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<components> getcomponents(string kon, string component_type_code)
        {
            ConnectionOpen(kon);
            List<components> lstcomponents = new List<components>();
            SqlCommand cmd = new SqlCommand("SELECT component_type_code,component_code,component_name FROM dbo.component_master WHERE Component_type_code='" + component_type_code + "' order by component_code", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                components component = new components();
                component.component_type_code = dr["component_type_code"].ToString();
                component.component_code = dr["component_code"].ToString();
                component.component_name = dr["component_name"].ToString();
                lstcomponents.Add(component);
            }
            return lstcomponents;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<SubComponent> getsubcomponents(string kon, string component_type_code, string component_code)
        {
            ConnectionOpen(kon);
            List<SubComponent> lstcomponents = new List<SubComponent>();
            //and (component_type_code+component_code+sub_component_code!='F12605') 
            SqlCommand cmd = new SqlCommand("SELECT sub_component_code,sub_component_name FROM dbo.sub_component_master WHERE component_type_code=@componentType AND component_code=@component and ((component_type_code+component_code!='E205') ) ORDER BY sub_component_code", cons);
            cmd.Parameters.AddWithValue("@componentType", component_type_code);
            cmd.Parameters.AddWithValue("@component", component_code);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                SubComponent subComponent = new SubComponent();
                subComponent.sub_component_code = dr["sub_component_code"].ToString();
                subComponent.sub_component_name = dr["sub_component_name"].ToString();
                lstcomponents.Add(subComponent);
            }
            return lstcomponents;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<SourceIrrigation> getSourceIrrigations(string kon)
        {
            ConnectionOpen(kon);
            List<SourceIrrigation> lstsource = new List<SourceIrrigation>();
            SqlCommand cmd = new SqlCommand("select source_code,source_name from source_irrigation_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                SourceIrrigation sourceIrrigation = new SourceIrrigation();
                sourceIrrigation.source_code = dr["source_code"].ToString();
                sourceIrrigation.source_name = dr["source_name"].ToString();
                lstsource.Add(sourceIrrigation);
            }
            return lstsource;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Agency> getAgencies(string kon, string dept_code, string scheme_code)
        {
            ConnectionOpen(kon);
            List<Agency> lstagencies = new List<Agency>();
            SqlCommand cmd = new SqlCommand("SELECT distinct agreg_code,nameof_company,dept_code,scheme_code from Agency_registration where dept_code=@dept_code and scheme_code=@scheme_code ", cons);
            cmd.Parameters.AddWithValue("@dept_code", dept_code);
            cmd.Parameters.AddWithValue("@scheme_code", scheme_code);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Agency agency = new Agency();
                agency.agreg_code = dr["agreg_code"].ToString();
                agency.nameof_company = dr["nameof_company"].ToString();
                lstagencies.Add(agency);
            }
            return lstagencies;
        }





        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<SoilType> getSoilTypes(string kon)
        {
            ConnectionOpen(kon);
            List<SoilType> lstsoilTypes = new List<SoilType>();
            SqlCommand cmd = new SqlCommand("select soiltype_code,soiltype_name from soiltype_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                SoilType soilType = new SoilType();
                soilType.soiltype_code = dr["soiltype_code"].ToString();
                soilType.soiltype_name = dr["soiltype_name"].ToString();
                lstsoilTypes.Add(soilType);
            }
            return lstsoilTypes;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<LandType> getLandTypes(string kon)
        {
            ConnectionOpen(kon);
            List<LandType> lstlandtype = new List<LandType>();
            SqlCommand cmd = new SqlCommand("Select * From landtype_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                LandType landType = new LandType();
                landType.landtype_code = dr["landtype_code"].ToString();
                landType.landtype_name = dr["landtype_name"].ToString();
                lstlandtype.Add(landType);
            }
            return lstlandtype;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Year> getYears(string kon)
        {
            ConnectionOpen(kon);
            List<Year> lstYears = new List<Year>();
            SqlCommand cmd = new SqlCommand("Select * From year_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Year year = new Year();
                year.year_code = dr["year_code"].ToString();
                year.year_desc = dr["year_desc"].ToString();
                lstYears.Add(year);
            }
            return lstYears;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Banks> getBanks(string kon)
        {
            ConnectionOpen(kon);
            List<Banks> lstbanks = new List<Banks>();
            SqlCommand cmd = new SqlCommand("Select * From bank_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Banks banks = new Banks();
                banks.bank_code = dr["bank_code"].ToString();
                banks.bank_name = dr["bank_name"].ToString();
                lstbanks.Add(banks);
            }
            return lstbanks;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Branch> getBranches(string kon,string district, string bank_code)
        {
            ConnectionOpen(kon);
            List<Branch> lstbranches = new List<Branch>();
            SqlCommand cmd = new SqlCommand("Select * From branch_master where bank_code =@bank_code and district_code=@district", cons);
            cmd.Parameters.AddWithValue("@bank_code", bank_code);
            cmd.Parameters.AddWithValue("@district", district);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Branch branch = new Branch();
                branch.branch_code = dr["branch_code"].ToString();
                branch.branch_name = dr["branch_name"].ToString();
                lstbranches.Add(branch);
            }
            return lstbranches;
        }

        
        [HttpGet]
        [Route("[action]")]
        public String getIFSCcodes(string kon, string bank_code, string branch_code, string state_code, string district_code)
        {
            ConnectionOpen(kon);
            string ifsc = "";
            List<Branch> lstbranches = new List<Branch>();
            SqlCommand cmd = new SqlCommand("select branch_ECS_no from branch_master where bank_code =@bank_code and branch_code =@branch_code and state_code = @state_code and district_code = @district_code", cons);
            cmd.Parameters.AddWithValue("@bank_code", bank_code);
            cmd.Parameters.AddWithValue("@branch_code", branch_code);
            cmd.Parameters.AddWithValue("@state_code", state_code);
            cmd.Parameters.AddWithValue("@district_code", district_code);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                ifsc = dr["branch_ECS_no"].ToString();
            }
            return ifsc;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<beneficiaryData> getbeneficiarydetailsmob(string kon, string mobileno,string year)
        {
            ConnectionOpen(kon);
            List<beneficiaryData> lstbendata = new List<beneficiaryData>();
            string tablename = tablenames(mobileno, year);

            SqlCommand cmd = new SqlCommand("select applicant_name,swdh_name,Ellection_no,Aadhaar_no,Uniqueid2,appl_reg_no  from " + tablename + " where mobile_no ='" + mobileno + "'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                beneficiaryData beneficiary = new beneficiaryData();
                beneficiary.appl_reg_no = dr["appl_reg_no"].ToString();
                beneficiary.applicant_name = dr["applicant_name"].ToString();
                beneficiary.swdh_name = dr["swdh_name"].ToString();
                beneficiary.ellection_no = dr["ellection_no"].ToString();
                beneficiary.aadhaar_no = dr["aadhaar_no"].ToString();
                beneficiary.mfmb = dr["Uniqueid2"].ToString();
                lstbendata.Add(beneficiary);
            }
            return lstbendata;
        }

        [HttpPost]
        [Route("[action]")]
        public string TransferBen(string kon, string mobileno, string year, string year1)
        {
            ConnectionOpen(kon);
            string table = tablename(kon, year1);
            string table0 = tablename0(kon, year);

            string insert = "Insert into " + table0 + " (state_code ,district_code,division_code ,mandal_code ,panchayat_code ,village_code ,habitation_code ,appl_reg_no ,date_appl ,appl_type ,applicant_name ,applicant_sirname ,so_wo_do_ho ,gender ,swdh_name ,relation_applicant ,h_no ,street_location ,email_id ,pin_code ,mobile_no ,std_code ,phone_resi ,fax_no ,Ration_no ,Ellection_no ,Aadhaar_no ,Profession ,income ,applicant_age ,caste_code ,category_code ,qualification_code ,dept_code ,scheme_code ,year_code ,survey_no ,land_area_own ,ll_state_code ,ll_district_code ,ll_mandal_code ,ll_panchayat_code ,ll_village_code ,ll_habitation_code ,pan_card_no ,Kissan_card_no ,unit_code , appli_status_bc ,appli_status_ac ,adh_approval ,adh_approved_date ,pre_counsel_date ,counsel_time ,counsel_place ,counsel_docs ,counsel_status ,bank_code ,branch_code ,branch_ECS_code ,account_no ,adh_code ,ho_code ,ppb_no ,khatha_no ,photo_id  ,ror_id ,ror_type ,Passbook_id ,docs_upload_status ,remarks1 ,remarks2 ,Loc_name ,Loc_relation ,Loc_location ,agency_code ,agency_regno ,year_main ,Attended_Not ,Attended_Not_no ,Attended_Not_Date ,IsDeleted ,UserName ,IPAddress ,Time,Uniqueid1,Uniqueid2) Select distinct '" + kon + "' ,bm.district_code ,bm.division_code ,bm.mandal_code ,bm.panchayat_code ,bm.village_code ,bm.habitation_code ,bm.appl_reg_no ,Convert(Date, bm.date_appl,103) ,bm.appl_type ,bm.applicant_name ,bm.applicant_sirname ,bm.so_wo_do_ho ,bm.gender ,bm.swdh_name ,bm.relation_applicant ,bm.h_no ,bm.street_location ,bm.email_id ,bm.pin_code ,bm.mobile_no ,bm.std_code ,bm.phone_resi ,bm.fax_no ,bm.Ration_no ,bm.Ellection_no ,bm.Aadhaar_no ,bm.Profession ,bm.income ,bm.applicant_age ,bm.caste_code ,bm.category_code ,bm.qualification_code ,bm.dept_code ,'2' ,'" + year + "' ,bm.survey_no ,bm.land_area_own ,bm.ll_state_code ,bm.ll_district_code ,bm.ll_mandal_code ,bm.ll_panchayat_code ,bm.ll_village_code ,bm.ll_habitation_code ,bm.pan_card_no ,bm.Kissan_card_no ,bm.unit_code , bm.appli_status_bc ,bm.appli_status_ac ,bm.adh_approval ,bm.adh_approved_date ,bm.pre_counsel_date ,bm.counsel_time ,bm.counsel_place ,bm.counsel_docs ,bm.counsel_status ,bm.bank_code ,bm.branch_code ,bm.branch_ECS_code ,bm.account_no ,bm.adh_code ,bm.ho_code ,bm.ppb_no ,bm.khatha_no ,bm.photo_id  ,bm.ror_id ,bm.ror_type ,bm.Passbook_id ,bm.docs_upload_status ,bm.remarks1 ,bm.remarks2 ,bm.Loc_name ,bm.Loc_relation ,bm.Loc_location ,bm.agency_code ,bm.agency_regno ,bm.year_main ,bm.Attended_Not ,bm.Attended_Not_no ,bm.Attended_Not_Date ,bm.IsDeleted ,bm.UserName ,bm.IPAddress  ,bm.Time,Uniqueid1,Uniqueid2  from " + table + " as bm where bm.mobile_no='" + mobileno + "'";
            target.inserttargets(insert, kon);
           
            return "OK";
        }

        private string tablename0(string statecd, string yearcd)
        {
            string stname, year;

            try
            {

                stname = "UIHis";

                year = yearcd + (Convert.ToInt32(yearcd) + 1).ToString();

                return stname + "_bm" + year;
            }
            catch (Exception)
            {
                return "failed";
            }
        }

        private string tablename(string statecd, string yearcd)
        {
            string stname, year;

            try
            {

                stname = "UIHis";

                year = yearcd + (Convert.ToInt32(yearcd) + 1).ToString();

                return stname + "_bm" + year;
            }
            catch (Exception)
            {
                return "failed";
            }
        }




        //[HttpGet]
        //[Route("[action]")]
        //public IEnumerable<beneficiaryData> getbeneficiarydetails(string kon, string appl_reg_no)
        //{
        //    ConnectionOpen(kon);
        //    List<beneficiaryData> lstbendata = new List<beneficiaryData>();
        //    string tablename = tablenames(appl_reg_no);

        //    SqlCommand cmd = new SqlCommand("select applicant_name,swdh_name,Ellection_no,Aadhaar_no,appl_reg_no  from " + tablename + " where appl_reg_no ='" + appl_reg_no + "'", cons);
        //    cons.Open();
        //    SqlDataReader dr = cmd.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        beneficiaryData beneficiary = new beneficiaryData();
        //        beneficiary.appl_reg_no = dr["appl_reg_no"].ToString();
        //        beneficiary.applicant_name = dr["applicant_name"].ToString();
        //        beneficiary.swdh_name = dr["swdh_name"].ToString();
        //        beneficiary.ellection_no = dr["ellection_no"].ToString();
        //        beneficiary.aadhaar_no = dr["aadhaar_no"].ToString();
        //        lstbendata.Add(beneficiary);
        //    }
        //    return lstbendata;
        //}

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1> getbeneficiarydetails(string kon, string appl_reg_no)
        {
            ConnectionOpen(kon);
            var lstfarmerdata = new List<FarmerRegistration1>();
            string tablename = tablenames(appl_reg_no);

            // include every column from your model
            string sql = @"SELECT * FROM " + tablename + @" WHERE appl_reg_no = '" + appl_reg_no + "'";
            SqlCommand cmd = new SqlCommand(sql, cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                FarmerRegistration1 farmer = new FarmerRegistration1();
                farmer.state_code = dr["state_code"].ToString();
                farmer.district_code = dr["district_code"].ToString();
                farmer.mandal_code = dr["mandal_code"].ToString();
                farmer.panchayat_code = dr["panchayat_code"].ToString();
                farmer.village_code = dr["village_code"].ToString();
                farmer.habitation_code = dr["habitation_code"].ToString();
                farmer.applicant_name = dr["applicant_name"].ToString();
                farmer.swdh_name = dr["swdh_name"].ToString();
                farmer.so_wo_do_ho = dr["so_wo_do_ho"].ToString();
                farmer.category_code = dr["category_code"].ToString();
                farmer.caste_code = dr["caste_code"].ToString();
                farmer.year_code = dr["year_code"].ToString();
                farmer.survey_no = dr["survey_no"].ToString();
                farmer.appl_type = dr["appl_type"].ToString();
                farmer.gender = dr["gender"].ToString();
                farmer.h_no = dr["h_no"].ToString();
                farmer.street_location = dr["street_location"].ToString();
                farmer.email_id = dr["email_id"].ToString();
                farmer.pin_code = dr["pin_code"].ToString();
                farmer.mobile_no = dr["mobile_no"].ToString();
                farmer.std_code = dr["std_code"].ToString();
                farmer.phone_resi = dr["phone_resi"].ToString();
                farmer.applicant_age = dr["applicant_age"] as int? ?? 0;
                farmer.qualification_code = dr["qualification_code"].ToString();
                farmer.land_area_own = dr["land_area_own"].ToString();
                farmer.ll_state_code = dr["ll_state_code"].ToString();
                farmer.ll_district_code = dr["ll_district_code"].ToString();
                farmer.ll_mandal_code = dr["ll_mandal_code"].ToString();
                farmer.ll_panchayat_code = dr["ll_panchayat_code"].ToString();
                farmer.ll_village_code = dr["ll_village_code"].ToString();
                farmer.ll_habitation_code = dr["ll_habitation_code"].ToString();
                farmer.pan_card_no = dr["pan_card_no"].ToString();
                farmer.kissan_card_no = dr["kissan_card_no"].ToString();
                farmer.ration_no = dr["ration_no"].ToString();
                farmer.ellection_no = dr["Ellection_no"].ToString();
                farmer.aadhaar_no = dr["Aadhaar_no"].ToString();
                farmer.income = dr["income"].ToString();
                farmer.dept_code = dr["dept_code"].ToString();
                farmer.bank_code = dr["bank_code"].ToString();
                farmer.branch_code = dr["branch_code"].ToString();
                farmer.branch_ECS_code = dr["branch_ECS_code"].ToString();
                farmer.account_no = dr["account_no"].ToString();
                farmer.Uniqueid2 = dr["Uniqueid2"].ToString();
                farmer.Uniqueid1 = dr["Uniqueid1"].ToString();
                farmer.year_main = dr["year_main"].ToString();
                farmer.scheme_nonmfmb = dr["scheme_nonmfmb"].ToString();
                farmer.appl_reg_no = dr["appl_reg_no"].ToString();

                lstfarmerdata.Add(farmer);
            }
            cons.Close();

            return lstfarmerdata;
        }

        //[HttpPost]
        //[Route("[action]")]
        //public IActionResult updatebeneficiary(string kon, string appl_reg_no, [FromBody] FarmerRegistration1 farmer)
        //{

        //    if (string.IsNullOrWhiteSpace(appl_reg_no) || farmer == null)
        //        return BadRequest();

        //    // open shared connection
        //    ConnectionOpen(kon);

        //    // figure out table
        //    string table = tablenames(appl_reg_no);

        //    // collect only the non-null fields the caller wants to update
        //    var updates = new Dictionary<string, object?>();
        //    foreach (var prop in typeof(FarmerRegistration1).GetProperties())
        //    {
        //        if (prop.Name == nameof(FarmerRegistration1.appl_reg_no))
        //            continue;
        //        var val = prop.GetValue(farmer);
        //        if (val != null)
        //            updates.Add(prop.Name, val);
        //    }

        //    if (updates.Count == 0)
        //        return BadRequest();

        //    // build SET clause dynamically
        //    var setClause = string.Join(", ", updates.Keys.Select(col => $"{col} = @{col}"));
        //    var sql = $"UPDATE {table} SET {setClause} WHERE appl_reg_no = @appl_reg_no;";

        //    using (var cmd = new SqlCommand(sql, cons))
        //    {
        //        // add parameters for each updated column
        //        foreach (var kv in updates)
        //            cmd.Parameters.AddWithValue($"@{kv.Key}", kv.Value ?? DBNull.Value);

        //        // appl_reg_no parameter
        //        cmd.Parameters.AddWithValue("@appl_reg_no", appl_reg_no);

        //        if (cons.State != ConnectionState.Open) cons.Open();
        //        int affected = cmd.ExecuteNonQuery();
        //        cons.Close();

        //        if (affected > 0)
        //            return Ok("Updated successfully.");
        //        else
        //            return NotFound("No record found to update.");
        //    }
        //}


        [HttpPost]
        [Route("[action]")]
        public IActionResult updatebeneficiary(string kon, string appl_reg_no, [FromBody] FarmerRegistration1 farmer)
        {

            if (string.IsNullOrWhiteSpace(appl_reg_no) || farmer == null)
                return BadRequest();

            // open shared connection
            ConnectionOpen(kon);

           
         
           

            // figure out table
            string table = tablenames(appl_reg_no);

            string user = checkuserexitupdate(table, kon, appl_reg_no);

            if(user=="0")
            {

                // collect only the non-null fields the caller wants to update
                var updates = new Dictionary<string, object?>();
                foreach (var prop in typeof(FarmerRegistration1).GetProperties())
                {
                    if (prop.Name == nameof(FarmerRegistration1.appl_reg_no))
                        continue;
                    var val = prop.GetValue(farmer);
                    if (val != null)
                        updates.Add(prop.Name, val);
                }

                if (updates.Count == 0)
                    return BadRequest();

                // build SET clause dynamically
                var setClause = string.Join(", ", updates.Keys.Select(col => $"{col} = @{col}"));
                var sql = $"UPDATE {table} SET {setClause} WHERE appl_reg_no = @appl_reg_no;";

                using (var cmd = new SqlCommand(sql, cons))
                {
                    // add parameters for each updated column
                    foreach (var kv in updates)
                        cmd.Parameters.AddWithValue($"@{kv.Key}", kv.Value ?? DBNull.Value);

                    // appl_reg_no parameter
                    cmd.Parameters.AddWithValue("@appl_reg_no", appl_reg_no);

                    if (cons.State != ConnectionState.Open) cons.Open();
                    int affected = cmd.ExecuteNonQuery();
                    cons.Close();

                    if (affected > 0)
                        return Ok(new { message = "Updated successfully." });
                    else
                        return NotFound(new { error = "No record found to update." });
                }

            }
            else 
            {
                return NotFound(new { error = "Record Already Approved" });
            }


        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<beneficiaryData> getbeneficiarydetails_sch(string kon, string appl_reg_no, string year)
        {
            ConnectionOpen(kon);
            List<beneficiaryData> lstbendata = new List<beneficiaryData>();
            string tablename = tablenames(appl_reg_no, year);
            string tablenamesch = tablenames_sch(appl_reg_no, year);
            //SqlCommand cmd = new SqlCommand("select bm.applicant_name,bm.swdh_name,bm.Ellection_no,bm.appl_reg_no,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,sch.land_area,sch.survey_no,street_location,l.state_name,l.district_name,l.mandal_name,l.panchayat_name,l.village_name,b.bank_name,br.branch_name,case when sch.objection_check='Y' and sch.counsel_status_blk='R' then 'Objected by Block Officer-'+objection_remarks When sch.counsel_status_blk='R' then 'Rejected by Block Officer' When sch.counsel_status_dis='Y' then 'Approved By District Officer' When sch.counsel_status_blk='Y' then 'Approved by Block Officer'   End status  from " + tablename + " as bm Inner Join bank_master as b on b.bank_code=bm.bank_code inner join branch_master as br on br.bank_code=bm.bank_code and br.branch_code=bm.branch_code and br.district_code=bm.district_code Inner Join " + tablenamesch + " as sch on sch.appl_reg_no=bm.appl_reg_no Inner Join crop_Subsidy as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code=sch.year_code Inner Join Location as l on l.state_code=bm.state_code and l.district_code=bm.district_code and l.mandal_code=bm.mandal_code and l.panchayat_code=bm.panchayat_code and l.village_code=bm.village_code where bm.appl_reg_no ='" + appl_reg_no + "'", cons);
            SqlCommand cmd = new SqlCommand("select bm.applicant_name,bm.swdh_name,bm.Ellection_no,bm.appl_reg_no,bm.land_area_own,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,bm.category_code,bm.caste_code,bm.appl_type,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,sch.land_area,sch.survey_no,street_location,l.state_name,l.district_name,l.mandal_name,l.panchayat_name,l.village_name,b.bank_name,br.branch_name,case when sch.objection_check='Y' and sch.counsel_status_blk='R' then 'Objected by Block Officer-'+objection_remarks When sch.counsel_status_blk='R' then 'Rejected by Block Officer' When sch.counsel_status_dis='Y' then 'Approved By District Officer' When sch.counsel_status_blk='Y' then 'Approved by Block Officer'   End status    from " + tablename + " as bm Inner Join bank_master as b on b.bank_code=bm.bank_code left outer join branch_master as br on br.bank_code=bm.bank_code and br.branch_code=bm.branch_code and br.district_code=bm.district_code Inner Join " + tablenamesch + " as sch on sch.appl_reg_no=bm.appl_reg_no Inner Join crop_Subsidy as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code=sch.year_code Inner Join Location as l on l.state_code=bm.state_code and l.district_code=bm.district_code and l.mandal_code=bm.mandal_code and l.panchayat_code=bm.panchayat_code and l.village_code=bm.village_code where bm.appl_reg_no ='" + appl_reg_no + "'", cons);

            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                beneficiaryData beneficiary = new beneficiaryData
                {
                    appl_reg_no = dr["appl_reg_no"].ToString(),
                    applicant_name = dr["applicant_name"].ToString(),
                    swdh_name = dr["swdh_name"].ToString(),
                    ellection_no = dr["Ellection_no"].ToString(),
                    component_type_name = dr["component_type_name"].ToString(),
                    component_name = dr["component_name"].ToString(),
                    sub_component_name = dr["sub_component_name"].ToString(),
                    crop_item_name = dr["crop_item_name"].ToString(),
                    land_area = dr["land_area"].ToString(),
                    survey_no = dr["survey_no"].ToString(),
                    street_location = dr["street_location"].ToString(),
                    state_name = dr["state_name"].ToString(),
                    district_name = dr["district_name"].ToString(),
                    mandal_name = dr["mandal_name"].ToString(),
                    panchayat_name = dr["panchayat_name"].ToString(),
                    village_name = dr["village_name"].ToString(),
                    bank_name = dr["bank_name"].ToString(),
                    branch_name = dr["branch_name"].ToString(),
                    land_area_own = dr["land_area_own"].ToString(),
                    ll_state_code = dr["ll_state_code"].ToString(),
                    ll_district_code = dr["ll_district_code"].ToString(),
                    ll_mandal_code = dr["ll_mandal_code"].ToString(),
                    ll_panchayat_code = dr["ll_panchayat_code"].ToString(),
                    ll_village_code = dr["ll_village_code"].ToString(),
                    category_code = dr["category_code"].ToString(),
                    caste_code = dr["caste_code"].ToString(),
                    appl_type = dr["appl_type"].ToString(),
                };
                lstbendata.Add(beneficiary);
            }

            return lstbendata;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<beneficiaryData> getbeneficiarydetails_schst(string kon, string appl_reg_no, string year)
        {
            ConnectionOpen(kon);
            List<beneficiaryData> lstbendata = new List<beneficiaryData>();
            string tablename = tablenames(appl_reg_no, year);
            string tablenamesch = tablenames_sch(appl_reg_no, year);
            //SqlCommand cmd = new SqlCommand("select bm.applicant_name,bm.swdh_name,bm.Ellection_no,bm.appl_reg_no,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,sch.land_area,sch.survey_no,street_location,l.state_name,l.district_name,l.mandal_name,l.panchayat_name,l.village_name,b.bank_name,br.branch_name,case when sch.objection_check='Y' and sch.counsel_status_blk='R' then 'Objected by Block Officer-'+objection_remarks When sch.counsel_status_blk='R' then 'Rejected by Block Officer' When sch.counsel_status_dis='Y' then 'Approved By District Officer' When sch.counsel_status_blk='Y' then 'Approved by Block Officer'   End status  from " + tablename + " as bm Inner Join bank_master as b on b.bank_code=bm.bank_code inner join branch_master as br on br.bank_code=bm.bank_code and br.branch_code=bm.branch_code and br.district_code=bm.district_code Inner Join " + tablenamesch + " as sch on sch.appl_reg_no=bm.appl_reg_no Inner Join crop_Subsidy as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code=sch.year_code Inner Join Location as l on l.state_code=bm.state_code and l.district_code=bm.district_code and l.mandal_code=bm.mandal_code and l.panchayat_code=bm.panchayat_code and l.village_code=bm.village_code where bm.appl_reg_no ='" + appl_reg_no + "'", cons);
            SqlCommand cmd = new SqlCommand("select bm.applicant_name,bm.swdh_name,bm.Ellection_no,bm.appl_reg_no,bm.land_area_own,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,bm.category_code,bm.caste_code,bm.appl_type,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,sch.land_area,sch.survey_no,street_location,l.state_name,l.district_name,l.mandal_name,l.panchayat_name,l.village_name,ll.state_name as sll,ll.district_name as dll,ll.mandal_name as mll ,ll.panchayat_name as pll,ll.village_name as vll,b.bank_name,br.branch_name,case when sch.objection_check='Y' and sch.counsel_status_blk='R' then 'Objected by Block Officer-'+objection_remarks When sch.counsel_status_blk='R' then 'Rejected by Block Officer' When sch.counsel_status_dis='Y' then 'Approved By District Officer' When sch.counsel_status_blk='Y' then 'Approved by Block Officer' else 'Under Approval'   End status    from " + tablename + " as bm Inner Join bank_master as b on b.bank_code=bm.bank_code inner join branch_master as br on br.bank_code=bm.bank_code and br.branch_code=bm.branch_code and br.district_code=bm.district_code Inner Join " + tablenamesch + " as sch on sch.appl_reg_no=bm.appl_reg_no Inner Join crop_Subsidy as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code=sch.year_code Inner Join Location as l on l.state_code=bm.state_code and l.district_code=bm.district_code and l.mandal_code=bm.mandal_code and l.panchayat_code=bm.panchayat_code and l.village_code=bm.village_code Inner Join Location as ll on ll.state_code=sch.ll_state_code and ll.district_code=sch.ll_district_code and ll.mandal_code=sch.ll_mandal_code and ll.panchayat_code=sch.ll_panchayat_code and ll.village_code=sch.ll_village_code where bm.appl_reg_no ='" + appl_reg_no + "'", cons);

            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                beneficiaryData beneficiary = new beneficiaryData
                {
                    appl_reg_no = dr["appl_reg_no"].ToString(),
                    applicant_name = dr["applicant_name"].ToString(),
                    swdh_name = dr["swdh_name"].ToString(),
                    ellection_no = dr["Ellection_no"].ToString(),
                    component_type_name = dr["component_type_name"].ToString(),
                    component_name = dr["component_name"].ToString(),
                    sub_component_name = dr["sub_component_name"].ToString(),
                    crop_item_name = dr["crop_item_name"].ToString(),
                    land_area = dr["land_area"].ToString(),
                    survey_no = dr["survey_no"].ToString(),
                    street_location = dr["street_location"].ToString(),
                    state_name = dr["state_name"].ToString(),
                    district_name = dr["district_name"].ToString(),
                    mandal_name = dr["mandal_name"].ToString(),
                    panchayat_name = dr["panchayat_name"].ToString(),
                    village_name = dr["village_name"].ToString(),
                    bank_name = dr["bank_name"].ToString(),
                    branch_name = dr["branch_name"].ToString(),
                    land_area_own = dr["land_area_own"].ToString(),
                    ll_state_code = dr["sll"].ToString(),
                    ll_district_code = dr["dll"].ToString(),
                    ll_mandal_code = dr["mll"].ToString(),
                    ll_panchayat_code = dr["pll"].ToString(),
                    ll_village_code = dr["vll"].ToString(),
                    category_code = dr["category_code"].ToString(),
                    caste_code = dr["caste_code"].ToString(),
                    appl_type = dr["appl_type"].ToString(),
                    status= dr["status"].ToString()
                };
                lstbendata.Add(beneficiary);
            }

            return lstbendata;
        }



        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Crops> getcrops(string kon, string component_type_code, string component_code, string sub_component_code, string year_code)
        {
            ConnectionOpen(kon);
            List<Crops> lstcrops = new List<Crops>();
            SqlCommand cmd = new SqlCommand("SELECT distinct c.crop_item_code,c.crop_item_name FROM dbo.crop_item_master as c Inner Join subsidy_master_ap10 as sub on sub.component_type_code=c.component_type_code and sub.component_code=c.component_code and sub.sub_component_code=c.sub_component_code and sub.crop_item_code=c.crop_item_code and sub.year_code=c.year_code WHERE sub.component_type_code=@component_type_code AND sub.component_code=@component_code AND sub.sub_component_code=@sub_component_code and pb_npb!='p' and c.year_code=@year_code  ORDER BY c.crop_item_code", cons);
            cmd.Parameters.AddWithValue("@component_type_code", component_type_code);
            cmd.Parameters.AddWithValue("@component_code", component_code);
            cmd.Parameters.AddWithValue("@sub_component_code", sub_component_code);
            cmd.Parameters.AddWithValue("@year_code", year_code);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Crops crop = new Crops();
                crop.Crop_Code = dr["crop_item_code"].ToString();
                crop.Crop_Name = dr["crop_item_name"].ToString();
                lstcrops.Add(crop);
            }
            return lstcrops;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Crops> getprojectcropstuihis(string kon, string component_type_code, string component_code, string sub_component_code)
        {
            ConnectionOpen(kon);
            List<Crops> lstcrops = new List<Crops>();
            SqlCommand cmd = new SqlCommand("select distinct crop.crop_item_code,crop.crop_item_name from crop_item_master crop  where crop.Component_type_code='" + component_type_code + "' and crop.component_code='" + component_code + "' and crop.sub_component_code='" + sub_component_code + "'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Crops crop = new Crops();
                crop.Crop_Code = dr["crop_item_code"].ToString();
                crop.Crop_Name = dr["crop_item_name"].ToString();
                lstcrops.Add(crop);
            }
            return lstcrops;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<AttachedMandals> gethomaster(string statecd, string distcd, string kon)
        {
            List<AttachedMandals> lstattached = new List<AttachedMandals>();
            ConnectionOpen(kon);

            SqlCommand cmd = new SqlCommand("select attached_mandals,adh_code,ho_code from ho_master  where state_code='" + statecd + "' and district_code='" + distcd + "'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                AttachedMandals attachedMandals = new AttachedMandals();
                attachedMandals.attached_mandals = dr["attached_mandals"].ToString();
                attachedMandals.adh_code = dr["adh_code"].ToString();
                attachedMandals.ho_code = dr["ho_code"].ToString();
                lstattached.Add(attachedMandals);
            }
            return lstattached;

        }


        private string gethotargetscomp_ho2(string statecd, string distcd, string yearcd, string adh, string ho, string kon, string comptypecode, string compcode, string subcomp, string cropitemcode)
        {
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select distinct isnull(Sum(isnull(ma.phy_target_scp,0) + isnull(ma.phy_target_tsp,0) + isnull(ma.phy_target_gen,0) + isnull(ma.phy_target_women,0)),0) from mandal_target_achivements ma inner join subsidy_master_ap10 sm " +
            " on ma.component_type_code=sm.component_type_code " +
            " and ma.component_code=sm.component_code " +
            " and ma.sub_component_code=sm.sub_component_code " +
            " and ma.crop_item_code=sm.crop_item_code " +
            " and ma.year_code=sm.year_code " +
            " where ma.state_code='" + statecd + "' and ma.district_code='" + distcd + "' and ma.year_code='" + yearcd + "' and ma.adh_code='" + adh + "' and ma.ho_code='" + ho + "' and ma.component_type_code='" + comptypecode + "' and ma.component_code='" + compcode + "'  and ma.sub_component_code='" + subcomp + "' and ma.crop_item_code='" + cropitemcode + "' and sm.pb_npb='n'", cons);
            cons.Open();

            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }

        private string gethoachscomp_ho2(string statecd, string distcd, string yearcd, string tablename, string adh, string ho, string kon, string comptypecode, string compcode, string subcomp, string cropitemcode)
        {
            string no = "0";
            try
            {
                ConnectionOpen(kon);
                SqlCommand cmd = new SqlCommand("select distinct sum(isnull(land_area_sanctioned,0)) from " + tablename + " where state_code='" + statecd + "' and district_code='" + distcd + "' and adh_code='" + adh + "'and ho_code='" + ho + "' and component_type_code='" + comptypecode + "' and component_code='" + compcode + "'and sub_component_code='" + subcomp + "'and crop_item_code='" + cropitemcode + "'", cons);
                cons.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    no = dr[0].ToString();
                }
                cons.Close();

                return no;
            }
            catch
            {
                return no;
            }
        }

        private string getunittypefromnpb(string statecd, string distcd, string yearcd, string adh, string ho, string kon, string comptypecode, string compcode, string subcomp, string cropitemcode)
        {
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select  unit_code  from mandal_target_achivements ma inner join subsidy_master_ap10 sm " +
            " on ma.component_type_code=sm.component_type_code " +
            " and ma.component_code=sm.component_code " +
            " and ma.sub_component_code=sm.sub_component_code " +
            " and ma.crop_item_code=sm.crop_item_code " +
            " and ma.year_code=sm.year_code " +
            " where ma.state_code='" + statecd + "' and ma.district_code='" + distcd + "' and ma.year_code='" + yearcd + "' and ma.adh_code='" + adh + "'and ma.ho_code='" + ho + "'and ma.component_type_code='" + comptypecode + "' and ma.component_code='" + compcode + "'  and ma.sub_component_code='" + subcomp + "' and ma.crop_item_code='" + cropitemcode + "' and sm.pb_npb='n'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }
        private string getcountofNPBAppl(string statecd, string distcd, string yearcd, string tablename, string adh, string ho, string kon, string comptypecode, string compcode, string subcomp, string cropitemcode)
        {

            ConnectionOpen(kon);
            string no = "0";
            try
            {
                SqlCommand cmd = new SqlCommand("select distinct count(*) from " + tablename + " where state_code='" + statecd + "' and district_code='" + distcd + "' and adh_code='" + adh + "'and ho_code='" + ho + "' and component_type_code='" + comptypecode + "' and component_code='" + compcode + "'and sub_component_code='" + subcomp + "'and crop_item_code='" + cropitemcode + "'", cons);
                cons.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    no = dr[0].ToString();
                }
                cons.Close();

                return no;
            }
            catch
            {
                return no;
            }
        }
        private string gethotargetscomp_ho3(string statecd, string distcd, string yearcd, string adh, string ho, string kon, string comptypecode, string compcode, string subcomp, string cropitemcode)
        {
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select distinct isnull(Sum(isnull(ma.phy_target_scp,0) + isnull(ma.phy_target_tsp,0) + isnull(ma.phy_target_gen,0) + isnull(ma.phy_target_women,0)),0) from mandal_target_achivements ma inner join subsidy_master_ap10 sm " +
            " on ma.component_type_code=sm.component_type_code " +
            " and ma.component_code=sm.component_code " +
            " and ma.sub_component_code=sm.sub_component_code " +
            " and ma.crop_item_code=sm.crop_item_code " +
            " and ma.year_code=sm.year_code " +
            " where ma.state_code='" + statecd + "' and ma.district_code='" + distcd + "' and ma.year_code='" + yearcd + "' and ma.component_type_code='" + comptypecode + "' and ma.component_code='" + compcode + "'  and ma.sub_component_code='" + subcomp + "' and ma.crop_item_code='" + cropitemcode + "' and sm.pb_npb='n'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }
        private string gethotargetscomp_adh4(string statecd, string distcd, string yearcd, string adh, string ho, string kon, string comptypecode, string compcode, string subcomp, string cropitemcode)
        {
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select distinct isnull(ma.phy_target_total,0) from district_target_achivements ma inner join subsidy_master_ap10 sm " +
            " on ma.component_type_code=sm.component_type_code " +
             " and ma.component_code=sm.component_code " +
            " and ma.sub_component_code=sm.sub_component_code " +
            " and ma.crop_item_code=sm.crop_item_code " +
            " and ma.year_code=sm.year_code " +
            " where ma.state_code='" + statecd + "' and ma.district_code='" + distcd + "' and ma.year_code='" + yearcd + "' and ma.component_type_code='" + comptypecode + "' and ma.component_code='" + compcode + "'  and ma.sub_component_code='" + subcomp + "' and ma.crop_item_code='" + cropitemcode + "' and sm.pb_npb='n'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }
        private string getbendatalandexp(string tabname, string code, string ctype, string comp, string kon)
        {
            ConnectionOpen(kon);
            string totapps = "0";
            SqlCommand cmd = new SqlCommand("select sum(land_area) as Totalland  from " + tabname + " where appl_reg_no='" + code + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' ", cons);
            cons.Open();
            SqlDataReader dr;
            try
            {
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    totapps = dr["Totalland"].ToString();
                }
                if (totapps == null || totapps == "")
                {
                    totapps = "0";
                }
            }
            catch (Exception)
            {
                totapps = "0";
                return totapps;
            }
            finally
            {
                //dr.Close();
                cons.Close();
            }
            return totapps;
        }
        private string getbendataland(string tabname, string code, string kon)
        {
            ConnectionOpen(kon);
            string totapps = "0";
            SqlCommand cmd = new SqlCommand("select sum(land_area) as Totalland  from " + tabname + " where appl_reg_no='" + code + "' ", cons);
            cons.Open();
            SqlDataReader dr;
            try
            {
                dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    totapps = dr["Totalland"].ToString();
                }
                if (totapps == null)
                {
                    totapps = "0";
                }
            }
            catch (Exception)
            {
                totapps = "0";
                return totapps;
            }
            finally
            {
                //dr.Close();
                cons.Close();
            }
            return totapps;
        }

        private string gethotargetscomp_adh3(string statecd, string distcd, string yearcd, string adh, string ho, string kon, string comptypecode, string compcode, string subcomp, string cropitemcode)
        {
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select distinct isnull(ma.phy_target_total,0) from district_target_achivements ma inner join subsidy_master_ap10 sm " +
            " on ma.component_type_code=sm.component_type_code " +
            " and ma.component_code=sm.component_code " +
            " and ma.sub_component_code=sm.sub_component_code " +
            " and ma.crop_item_code=sm.crop_item_code " +
            " and ma.year_code=sm.year_code " +
            " where ma.state_code='" + statecd + "' and ma.district_code='" + distcd + "' and ma.year_code='" + yearcd + "' and ma.adh_code='" + adh + "' and ma.component_type_code='" + comptypecode + "' and ma.component_code='" + compcode + "'  and ma.sub_component_code='" + subcomp + "' and ma.crop_item_code='" + cropitemcode + "' and sm.pb_npb='n'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();

            return no;
        }

        
        [HttpPost]
        [Route("[action]")]
        public string AddScheme1(string kon, AddScheme addScheme)
        {

            string msg = "";
            ConnectionOpen(kon);
            try
            {
                //this is related to targets and achivements
                int FYear = Convert.ToInt32(addScheme.year_code);
                int years;
                int brk = 0;
                double lanarea = 0;
                double FinalArea = 0;
                double targetVal = 0;
                double achVal = 0;
                double achCountVal = 0;
                string s1 = "", eland = "";
                string[] mandls;

                if (FYear >= 18)
                {
                    if (DateTime.Today.Month >= 4)
                        years = DateTime.Today.Year;
                    else
                        years = DateTime.Today.Year - 1;
                    //s1 = years.ToString().Substring(2, 2);
                    s1 = addScheme.year_code;
                    DataTable hmnd = new DataTable();

                    List<AttachedMandals> lstattached = new List<AttachedMandals>();
                    //hmnd = gethomaster(addScheme.ll_state_code, addScheme.ll_district_code, addScheme.ll_state_code);

                    string adhcode = string.Empty;
                    string hocode = string.Empty;
                    for (int k = 0; k <= hmnd.Rows.Count - 1; k++)
                    {
                        mandls = hmnd.Rows[k][0].ToString().Split(',');
                        string frmMandal = addScheme.ll_mandal_code;

                        for (int i = 0; i <= mandls.Length - 1; i++)
                        {
                            if (frmMandal == mandls[i].ToString())
                            {
                                adhcode = hmnd.Rows[k][1].ToString();
                                hocode = hmnd.Rows[k][2].ToString();
                                brk = 1;
                                break;
                            }
                        }
                        if (brk == 1)
                        {
                            break;
                        }
                    }

                    //var schmecode = ddl_scheme1.SelectedValue.Trim();                    
                    var ComponentTypecode = addScheme.component_type_code;
                    var Componentcode = addScheme.component_code;
                    var Subcompcode = addScheme.sub_component_code;
                    var Cropitemcode = addScheme.crop_item_code;

                    string target = "";
                    if (addScheme.ll_state_code == "14")
                    {
                        target = gethotargetscomp_adh3(addScheme.ll_state_code, addScheme.ll_district_code, s1, adhcode, hocode, addScheme.ll_state_code, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);
                    }
                    else
                    {
                        target = gethotargetscomp_ho2(addScheme.ll_state_code, addScheme.ll_district_code, s1, adhcode, hocode, addScheme.ll_state_code, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

                    }
                    string tname = tabnameforws(addScheme.appl_reg_no);
                    string ach = gethoachscomp_ho2(addScheme.ll_state_code, addScheme.ll_district_code, s1, tname, adhcode, hocode, addScheme.ll_state_code, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

                    string compUnit = getunittypefromnpb(addScheme.ll_state_code, addScheme.ll_district_code, s1, adhcode, hocode, addScheme.ll_state_code, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);
                    string achcount = getcountofNPBAppl(addScheme.ll_state_code, addScheme.ll_district_code, s1, tname, adhcode, hocode, addScheme.ll_state_code, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

                    if (target == "" || target == null)
                    {
                        target = "0";
                    }
                    if (target == "0" || target == "0.00")
                    {
                        if (addScheme.ll_state_code != "14")
                        {
                            target = gethotargetscomp_ho3(addScheme.ll_state_code, addScheme.ll_district_code, s1, adhcode, hocode, addScheme.ll_state_code, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);
                        }
                        else
                        {
                            target = gethotargetscomp_adh4(addScheme.ll_state_code, addScheme.ll_district_code, s1, adhcode, hocode, addScheme.ll_state_code, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);
                        }
                    }
                    if (target == "" || target == null)
                    {
                        target = "0";
                    }
                    if (ach == "" || ach == null)
                    {
                        ach = "0";
                    }
                    if (compUnit == "" || compUnit == null)
                    {
                        compUnit = "0";
                    }
                    targetVal = Convert.ToDouble(target);

                    if ((addScheme.ll_state_code != "08"))
                    {
                        targetVal = targetVal + ((10 * targetVal) / 100);
                    }
                    else
                    {
                            targetVal = targetVal + ((10 * targetVal) / 100);
                        //  targetVal = targetVal + ((25 * targetVal) / 100);
                    }
                    achVal = Convert.ToDouble(ach);
                    achCountVal = Convert.ToDouble(achcount);

                    if (addScheme.land_area != "")
                    {
                        lanarea = Convert.ToDouble(addScheme.land_area);
                    }
                    if (compUnit == "Ha.")
                    {
                        FinalArea = achVal + lanarea;
                    }
                    else if (compUnit == "No.s")
                    {
                        // FinalArea = achCountVal + 1;
                        FinalArea = achVal + lanarea;
                    }
                    else
                    {
                        FinalArea = achVal + lanarea;
                    }
                }


                if (((addScheme.component_type_code == "56" && addScheme.component_code == "05") && addScheme.ll_state_code == "08"))
                {
                    if ((addScheme.ll_state_code == "08"))
                    {
                        //submit1();
                    }
                }
                else if (targetVal == 0 && FYear >= 18 && addScheme.ll_state_code != "14")
                {

                    if (addScheme.ll_state_code != "14")
                    {
                        msg = "Check whether District targets and Block/Mandal targets are Allocated/Updated as per AAP for current year";
                    }
                    else
                    {
                        msg = "Check whether District targets are updated as per AAP for current year";
                    }

                }
                else if (FinalArea > targetVal && FYear >= 18 && addScheme.ll_state_code != "14")
                {
                    //if ((addScheme.ll_state_code == "08"))
                    //{
                    //    submit1();
                    //}
                    //else
                    //{
                    msg = "Your Target is Exceeded";
                    //}
                }
                else
                {
                    string tabnamesch = tablenamesch(addScheme.ll_state_code, addScheme.ll_district_code, addScheme.year_code);
                    if (addScheme.land_area_own == "")
                        addScheme.land_area_own = "0";


                    if (addScheme.land_area == "")
                        addScheme.land_area = "0";

                    if (addScheme.component_type_code == "02" && addScheme.component_code == "02")
                    {
                        eland = getbendatalandexp(tabnamesch, addScheme.appl_reg_no, addScheme.component_type_code, addScheme.component_code, addScheme.ll_state_code);

                        if ((Convert.ToDecimal(eland) + Convert.ToDecimal(addScheme.land_area)) <= 4)
                        {
                            //submit();
                        }
                        else
                        {
                            decimal val = 4 - Convert.ToDecimal(addScheme.land_area);
                            if (val >= 0)
                                msg = "Land Available under Area Expansion is:" + val + "";
                            else
                                msg = "Land Available under Area Expansion is:0 or should be max 4 Ha.";
                            // cleardata();
                        }
                    }
                    else
                    {
                        //submit1();
                    }
                }
                try
                {
                    //if (Session["DATA"].ToString() != "")
                    //{

                    //    Response.Redirect("~/Farmers/SugamResponse.aspx");
                    //}
                }
                catch
                {

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return msg;
        }

        private DataTable gethomaster_new(string kon1, string ll_district_code, string kon2)
        {
            ds = new DataSet();
            ConnectionOpen(kon1);
            SqlDataAdapter da;
            da = new SqlDataAdapter("select attached_mandals,adh_code,ho_code from ho_master  where state_code='" + kon1 + "' and district_code='" + ll_district_code + "'", cons);
            da.Fill(ds, "mands3");
            return ds.Tables["mands3"];
        }

        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> AddScheme(string kon, AddScheme addscheme)
        {
            int years;
            int brk = 0;
            double lanarea = 0;
            double FinalArea = 0;
            double targetVal = 0;
            double achVal = 0;
            double achCountVal = 0;
            string target = "";
            string[] mandls;


            if (Convert.ToUInt32(addscheme.year_code) >= 18)
            {
                //0.000
                if (DateTime.Today.Month >= 4)
                    years = DateTime.Today.Year;
                else
                    years = DateTime.Today.Year - 1;
                // addscheme.year_code = years.ToString().Substring(2, 2);

                DataTable hmnd = new DataTable();

                hmnd = gethomaster_new(kon, addscheme.ll_district_code, kon);
                string adhcode = string.Empty;
                string hocode = string.Empty;
                for (int k = 0; k <= hmnd.Rows.Count - 1; k++)
                {
                    mandls = hmnd.Rows[k][0].ToString().Split(',');
                    string frmMandal = addscheme.ll_mandal_code;

                    for (int i = 0; i <= mandls.Length - 1; i++)
                    {
                        if (frmMandal == mandls[i].ToString())
                        {
                            adhcode = hmnd.Rows[k][1].ToString();
                            hocode = hmnd.Rows[k][2].ToString();
                            brk = 1;
                            break;
                        }
                    }
                    if (brk == 1)
                    {
                        break;
                    }
                }
                //var schmecode = ddl_scheme1.SelectedValue.Trim();                    
                var ComponentTypecode = addscheme.component_type_code;
                var Componentcode = addscheme.component_code;
                var Subcompcode = addscheme.sub_component_code;
                var Cropitemcode = addscheme.crop_item_code;

                target = gethotargetscomp_ho2(kon, addscheme.ll_district_code, addscheme.year_code, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);
                string tname = tabnameforws(addscheme.appl_reg_no);
                string ach = gethoachscomp_ho2(kon, addscheme.ll_district_code, addscheme.year_code, tname, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

                string compUnit = getunittypefromnpb(kon, addscheme.ll_district_code, addscheme.year_code, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);
                string achcount = getcountofNPBAppl(kon, addscheme.ll_district_code, addscheme.year_code, tname, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

                if (target == "" || target == null)
                {
                    target = "0";
                }
                if (target == "0" || target == "0.00")
                {

                    target = gethotargetscomp_adh4(kon, addscheme.ll_district_code, addscheme.year_code, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

                }
                if (target == "" || target == null)
                {
                    target = "0";
                }
                if (ach == "" || ach == null)
                {
                    ach = "0";
                }
                if (compUnit == "" || compUnit == null)
                {
                    compUnit = "0";
                }
                targetVal = Convert.ToDouble(target);



                targetVal = targetVal + ((10 * targetVal) / 100);
                // targetVal = targetVal + ((25 * targetVal) / 100);

                achVal = Convert.ToDouble(ach);
                achCountVal = Convert.ToDouble(achcount);

                if (addscheme.land_area != "")
                {
                    lanarea = Convert.ToDouble(addscheme.land_area);
                }
                if (compUnit == "Ha.")
                {
                    FinalArea = achVal + lanarea;
                }
                else if (compUnit == "No.s")
                {
                    //FinalArea = achCountVal + 1;
                    FinalArea = achVal + lanarea;
                }
                else
                {
                    FinalArea = achVal + lanarea;
                }
            }

            if (((addscheme.component_type_code == "56" && addscheme.component_code == "05") && kon == "08"))
            {

                //if (string.IsNullOrEmpty(addscheme.appl_reg_no) || string.IsNullOrEmpty(addscheme.year_code) ||
                //  string.IsNullOrEmpty(addscheme.dept_code) || string.IsNullOrEmpty(addscheme.scheme_code) ||
                //  string.IsNullOrEmpty(addscheme.component_type_code) || string.IsNullOrEmpty(addscheme.component_code) ||
                //  string.IsNullOrEmpty(addscheme.sub_component_code) || string.IsNullOrEmpty(addscheme.crop_item_code) ||
                //  string.IsNullOrEmpty(addscheme.irrigation_source_code) || string.IsNullOrEmpty(addscheme.soiltype_code) ||
                //  string.IsNullOrEmpty(addscheme.landtype_code) || string.IsNullOrEmpty(addscheme.survey_no) ||
                //  string.IsNullOrEmpty(addscheme.land_area_own) || string.IsNullOrEmpty(addscheme.land_area) ||
                //  string.IsNullOrEmpty(addscheme.ll_state_code) || string.IsNullOrEmpty(addscheme.ll_district_code) ||
                //  string.IsNullOrEmpty(addscheme.ll_panchayat_code) || string.IsNullOrEmpty(addscheme.ll_village_code) ||
                //  string.IsNullOrEmpty(addscheme.unit_code) || string.IsNullOrEmpty(addscheme.drip_irrigation) ||
                //  string.IsNullOrEmpty(addscheme.applied_apmip) || string.IsNullOrEmpty(addscheme.vermi_compost) ||
                //  string.IsNullOrEmpty(addscheme.pumps)
                //  )
                //{
                //    return BadRequest("Data is Empty");
                //}

                //if (!Regex.IsMatch(addscheme.appl_reg_no, alphnumeric) || !Regex.IsMatch(addscheme.year_code, numberpattern) ||
                //    !Regex.IsMatch(addscheme.dept_code, numberpattern) || !Regex.IsMatch(addscheme.scheme_code, numberpattern) ||
                //    !Regex.IsMatch(addscheme.sub_component_code, numberpattern) || !Regex.IsMatch(addscheme.component_code, numberpattern) ||
                //    !Regex.IsMatch(addscheme.component_type_code, numberpattern) || !Regex.IsMatch(addscheme.crop_item_code, alphnumeric) ||
                //    !Regex.IsMatch(addscheme.irrigation_source_code, numberpattern) || !Regex.IsMatch(addscheme.soiltype_code, numberpattern) ||
                //    !Regex.IsMatch(addscheme.landtype_code, numberpattern) || !Regex.IsMatch(addscheme.survey_no, specialcharspattern) ||
                //    !Regex.IsMatch(addscheme.land_area_own, specialcharspattern) || !Regex.IsMatch(addscheme.land_area, specialcharspattern) ||
                //    !Regex.IsMatch(addscheme.ll_state_code, numberpattern) || !Regex.IsMatch(addscheme.ll_district_code, numberpattern) ||
                //    !Regex.IsMatch(addscheme.ll_panchayat_code, numberpattern) || !Regex.IsMatch(addscheme.ll_village_code, numberpattern) ||
                //    !Regex.IsMatch(addscheme.unit_code, charactersPattern) || !Regex.IsMatch(addscheme.drip_irrigation, numberpattern) ||
                //    !Regex.IsMatch(addscheme.applied_apmip, numberpattern) || !Regex.IsMatch(addscheme.vermi_compost, numberpattern) ||
                //    !Regex.IsMatch(kon, numberpattern)
                //    )
                //{
                //    return BadRequest("Data is Invalid");
                //}
                string msg = "";
                DataRow rec;
                string tabname = tablenamesch(addscheme.ll_state_code, addscheme.ll_district_code, addscheme.year_code);
                ConnectionOpen(kon);
                SqlDataAdapter dk = new SqlDataAdapter("select * from " + tabname, cons);
                ds = new DataSet();
                dk.Fill(ds, "benf");
                cons.Open();
                try
                {
                    rec = ds.Tables["benf"].NewRow();

                    rec["appl_reg_no"] = addscheme.appl_reg_no;
                    rec["year_code"] = addscheme.year_code;
                    rec["dept_code"] = addscheme.dept_code;
                    rec["scheme_code"] = addscheme.scheme_code;
                    rec["component_type_code"] = addscheme.component_type_code;
                    rec["component_code"] = addscheme.component_code;
                    rec["sub_component_code"] = addscheme.sub_component_code;
                    rec["crop_item_code"] = addscheme.crop_item_code;
                    rec["irrigation_source_code"] = addscheme.irrigation_source_code;
                    rec["soiltype_code"] = addscheme.soiltype_code;
                    rec["landtype_code"] = addscheme.landtype_code;
                    rec["survey_no"] = addscheme.survey_no;
                    rec["land_area_own"] = addscheme.land_area_own;
                    rec["land_area"] = addscheme.land_area;
                    rec["ll_state_code"] = addscheme.ll_state_code;
                    rec["ll_district_code"] = addscheme.ll_district_code;
                    rec["ll_mandal_code"] = addscheme.ll_mandal_code;
                    rec["ll_panchayat_code"] = addscheme.ll_panchayat_code;
                    rec["ll_village_code"] = addscheme.ll_village_code;
                    rec["ll_habitation_code"] = addscheme.ll_habitation_code;
                    rec["unit_code"] = addscheme.unit_code;
                    rec["drip_irrigation"] = addscheme.drip_irrigation;
                    rec["applied_apmip"] = addscheme.applied_apmip;
                    //rec["bore_well"] = addscheme.bore_well;
                    rec["vermi_compost"] = addscheme.vermi_compost;
                    rec["pumps"] = addscheme.pumps;
                    rec["date_sch_filing"] = DateAndTime.Now;
                    rec["Agency_ppo"] = addscheme.Agency_ppo;
                    rec["IPAddress"] = Request.HttpContext.Connection.RemoteIpAddress;

                    ds.Tables["benf"].Rows.Add(rec);
                    cmdbldr = new SqlCommandBuilder(dk);
                    dk.Update(ds, "benf");
                    cons.Close();
                    return Ok($"Scheme Added Successfully");
                }
                catch (Exception ex)
                {
                    cons.Close();
                    return StatusCode(500, $"Error Adding Scheme: {ex.Message}");
                }
            }
            else if (targetVal == 0 && kon != "14")
            {

                return "Check whether District targets are updated as per AAP for current year";

            }
            else if ((FinalArea > targetVal))
            {

                return "Your Target is Exceeded";

            }
            else
            {

                string msg = "";
                DataRow rec;
                string tabname = tablenamesch(addscheme.ll_state_code, addscheme.ll_district_code, addscheme.year_code);
                ConnectionOpen(kon);
                SqlDataAdapter dk = new SqlDataAdapter("select * from " + tabname, cons);
                ds = new DataSet();
                dk.Fill(ds, "benf");
                cons.Open();
                try
                {
                    rec = ds.Tables["benf"].NewRow();

                    rec["appl_reg_no"] = addscheme.appl_reg_no;
                    rec["year_code"] = addscheme.year_code;
                    rec["dept_code"] = addscheme.dept_code;
                    rec["scheme_code"] = addscheme.scheme_code;
                    rec["component_type_code"] = addscheme.component_type_code;
                    rec["component_code"] = addscheme.component_code;
                    rec["sub_component_code"] = addscheme.sub_component_code;
                    rec["crop_item_code"] = addscheme.crop_item_code;
                    rec["irrigation_source_code"] = addscheme.irrigation_source_code;
                    rec["soiltype_code"] = addscheme.soiltype_code;
                    rec["landtype_code"] = addscheme.landtype_code;
                    rec["survey_no"] = addscheme.survey_no;
                    rec["land_area_own"] = addscheme.land_area_own;
                    rec["land_area"] = addscheme.land_area;
                    rec["ll_state_code"] = addscheme.ll_state_code;
                    rec["ll_district_code"] = addscheme.ll_district_code;
                    rec["ll_mandal_code"] = addscheme.ll_mandal_code;
                    rec["ll_panchayat_code"] = addscheme.ll_panchayat_code;
                    rec["ll_village_code"] = addscheme.ll_village_code;
                    rec["ll_habitation_code"] = addscheme.ll_habitation_code;
                    rec["unit_code"] = addscheme.unit_code;
                    rec["drip_irrigation"] = addscheme.drip_irrigation;
                    rec["applied_apmip"] = addscheme.applied_apmip;
                    //rec["bore_well"] = addscheme.bore_well;
                    rec["vermi_compost"] = addscheme.vermi_compost;
                    rec["pumps"] = addscheme.pumps;
                    rec["date_sch_filing"] = DateAndTime.Now;
                    rec["Agency_ppo"] = addscheme.Agency_ppo;
                    rec["IPAddress"] = Request.HttpContext.Connection.RemoteIpAddress;

                    ds.Tables["benf"].Rows.Add(rec);
                    cmdbldr = new SqlCommandBuilder(dk);
                    dk.Update(ds, "benf");
                    cons.Close();
                    return Ok($"Scheme Added Successfully");
                }
                catch (Exception ex)
                {
                    cons.Close();
                    return StatusCode(500, $"Error Adding Scheme: {ex.Message}");
                }
            }

        }

        //public ActionResult<string> AddScheme(string kon, AddScheme addscheme)
        //{
        //    int years;
        //    int brk = 0;
        //    double lanarea = 0;
        //    double FinalArea = 0;
        //    double targetVal = 0;
        //    double achVal = 0;
        //    double achCountVal = 0;
        //    string target = "";
        //    string[] mandls;


        //    if (Convert.ToUInt32(addscheme.year_code) >= 18)
        //    {
        //        //0.000
        //        if (DateTime.Today.Month >= 4)
        //            years = DateTime.Today.Year;
        //        else
        //            years = DateTime.Today.Year - 1;
        //        // addscheme.year_code = years.ToString().Substring(2, 2);

        //        DataTable hmnd = new DataTable();

        //        hmnd = gethomaster_new(kon, addscheme.ll_district_code, kon);
        //        string adhcode = string.Empty;
        //        string hocode = string.Empty;
        //        for (int k = 0; k <= hmnd.Rows.Count - 1; k++)
        //        {
        //            mandls = hmnd.Rows[k][0].ToString().Split(',');
        //            string frmMandal = addscheme.ll_mandal_code;

        //            for (int i = 0; i <= mandls.Length - 1; i++)
        //            {
        //                if (frmMandal == mandls[i].ToString())
        //                {
        //                    adhcode = hmnd.Rows[k][1].ToString();
        //                    hocode = hmnd.Rows[k][2].ToString();
        //                    brk = 1;
        //                    break;
        //                }
        //            }
        //            if (brk == 1)
        //            {
        //                break;
        //            }
        //        }
        //        //var schmecode = ddl_scheme1.SelectedValue.Trim();                    
        //        var ComponentTypecode = addscheme.component_type_code;
        //        var Componentcode = addscheme.component_code;
        //        var Subcompcode = addscheme.sub_component_code;
        //        var Cropitemcode = addscheme.crop_item_code;

        //        target = gethotargetscomp_ho2(kon, addscheme.ll_district_code, addscheme.year_code, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);
        //        string tname = tabnameforws(addscheme.appl_reg_no);
        //        string ach = gethoachscomp_ho2(kon, addscheme.ll_district_code, addscheme.year_code, tname, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

        //        string compUnit = getunittypefromnpb(kon, addscheme.ll_district_code, addscheme.year_code, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);
        //        string achcount = getcountofNPBAppl(kon, addscheme.ll_district_code, addscheme.year_code, tname, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

        //        if (target == "" || target == null)
        //        {
        //            target = "0";
        //        }
        //        if (target == "0" || target == "0.00")
        //        {

        //            target = gethotargetscomp_adh4(kon, addscheme.ll_district_code, addscheme.year_code, adhcode, hocode, kon, ComponentTypecode, Componentcode, Subcompcode, Cropitemcode);

        //        }
        //        if (target == "" || target == null)
        //        {
        //            target = "0";
        //        }
        //        if (ach == "" || ach == null)
        //        {
        //            ach = "0";
        //        }
        //        if (compUnit == "" || compUnit == null)
        //        {
        //            compUnit = "0";
        //        }
        //        targetVal = Convert.ToDouble(target);



        //        targetVal = targetVal + ((5 * targetVal) / 100);
        //        // targetVal = targetVal + ((25 * targetVal) / 100);

        //        achVal = Convert.ToDouble(ach);
        //        achCountVal = Convert.ToDouble(achcount);

        //        if (addscheme.land_area != "")
        //        {
        //            lanarea = Convert.ToDouble(addscheme.land_area);
        //        }
        //        if (compUnit == "Ha.")
        //        {
        //            FinalArea = achVal + lanarea;
        //        }
        //        else if (compUnit == "No.s")
        //        {
        //            //FinalArea = achCountVal + 1;
        //            FinalArea = achVal + lanarea;
        //        }
        //        else
        //        {
        //            FinalArea = achVal + lanarea;
        //        }
        //    }

        //    if (((addscheme.component_type_code == "56" && addscheme.component_code == "05") && kon == "08"))
        //    {

        //        //if (string.IsNullOrEmpty(addscheme.appl_reg_no) || string.IsNullOrEmpty(addscheme.year_code) ||
        //        //  string.IsNullOrEmpty(addscheme.dept_code) || string.IsNullOrEmpty(addscheme.scheme_code) ||
        //        //  string.IsNullOrEmpty(addscheme.component_type_code) || string.IsNullOrEmpty(addscheme.component_code) ||
        //        //  string.IsNullOrEmpty(addscheme.sub_component_code) || string.IsNullOrEmpty(addscheme.crop_item_code) ||
        //        //  string.IsNullOrEmpty(addscheme.irrigation_source_code) || string.IsNullOrEmpty(addscheme.soiltype_code) ||
        //        //  string.IsNullOrEmpty(addscheme.landtype_code) || string.IsNullOrEmpty(addscheme.survey_no) ||
        //        //  string.IsNullOrEmpty(addscheme.land_area_own) || string.IsNullOrEmpty(addscheme.land_area) ||
        //        //  string.IsNullOrEmpty(addscheme.ll_state_code) || string.IsNullOrEmpty(addscheme.ll_district_code) ||
        //        //  string.IsNullOrEmpty(addscheme.ll_panchayat_code) || string.IsNullOrEmpty(addscheme.ll_village_code) ||
        //        //  string.IsNullOrEmpty(addscheme.unit_code) || string.IsNullOrEmpty(addscheme.drip_irrigation) ||
        //        //  string.IsNullOrEmpty(addscheme.applied_apmip) || string.IsNullOrEmpty(addscheme.vermi_compost) ||
        //        //  string.IsNullOrEmpty(addscheme.pumps)
        //        //  )
        //        //{
        //        //    return BadRequest("Data is Empty");
        //        //}

        //        //if (!Regex.IsMatch(addscheme.appl_reg_no, alphnumeric) || !Regex.IsMatch(addscheme.year_code, numberpattern) ||
        //        //    !Regex.IsMatch(addscheme.dept_code, numberpattern) || !Regex.IsMatch(addscheme.scheme_code, numberpattern) ||
        //        //    !Regex.IsMatch(addscheme.sub_component_code, numberpattern) || !Regex.IsMatch(addscheme.component_code, numberpattern) ||
        //        //    !Regex.IsMatch(addscheme.component_type_code, numberpattern) || !Regex.IsMatch(addscheme.crop_item_code, alphnumeric) ||
        //        //    !Regex.IsMatch(addscheme.irrigation_source_code, numberpattern) || !Regex.IsMatch(addscheme.soiltype_code, numberpattern) ||
        //        //    !Regex.IsMatch(addscheme.landtype_code, numberpattern) || !Regex.IsMatch(addscheme.survey_no, specialcharspattern) ||
        //        //    !Regex.IsMatch(addscheme.land_area_own, specialcharspattern) || !Regex.IsMatch(addscheme.land_area, specialcharspattern) ||
        //        //    !Regex.IsMatch(addscheme.ll_state_code, numberpattern) || !Regex.IsMatch(addscheme.ll_district_code, numberpattern) ||
        //        //    !Regex.IsMatch(addscheme.ll_panchayat_code, numberpattern) || !Regex.IsMatch(addscheme.ll_village_code, numberpattern) ||
        //        //    !Regex.IsMatch(addscheme.unit_code, charactersPattern) || !Regex.IsMatch(addscheme.drip_irrigation, numberpattern) ||
        //        //    !Regex.IsMatch(addscheme.applied_apmip, numberpattern) || !Regex.IsMatch(addscheme.vermi_compost, numberpattern) ||
        //        //    !Regex.IsMatch(kon, numberpattern)
        //        //    )
        //        //{
        //        //    return BadRequest("Data is Invalid");
        //        //}
        //        string msg = "";
        //        DataRow rec;
        //        string tabname = tablenamesch(addscheme.ll_state_code, addscheme.ll_district_code, addscheme.year_code);
        //        ConnectionOpen(kon);
        //        SqlDataAdapter dk = new SqlDataAdapter("select * from " + tabname, cons);
        //        ds = new DataSet();
        //        dk.Fill(ds, "benf");
        //        cons.Open();
        //        try
        //        {
        //            rec = ds.Tables["benf"].NewRow();

        //            rec["appl_reg_no"] = addscheme.appl_reg_no;
        //            rec["year_code"] = addscheme.year_code;
        //            rec["dept_code"] = addscheme.dept_code;
        //            rec["scheme_code"] = addscheme.scheme_code;
        //            rec["component_type_code"] = addscheme.component_type_code;
        //            rec["component_code"] = addscheme.component_code;
        //            rec["sub_component_code"] = addscheme.sub_component_code;
        //            rec["crop_item_code"] = addscheme.crop_item_code;
        //            rec["irrigation_source_code"] = addscheme.irrigation_source_code;
        //            rec["soiltype_code"] = addscheme.soiltype_code;
        //            rec["landtype_code"] = addscheme.landtype_code;
        //            rec["survey_no"] = addscheme.survey_no;
        //            rec["land_area_own"] = addscheme.land_area_own;
        //            rec["land_area"] = addscheme.land_area;
        //            rec["ll_state_code"] = addscheme.ll_state_code;
        //            rec["ll_district_code"] = addscheme.ll_district_code;
        //            rec["ll_mandal_code"] = addscheme.ll_mandal_code;
        //            rec["ll_panchayat_code"] = addscheme.ll_panchayat_code;
        //            rec["ll_village_code"] = addscheme.ll_village_code;
        //            rec["ll_habitation_code"] = addscheme.ll_habitation_code;
        //            rec["unit_code"] = addscheme.unit_code;
        //            rec["drip_irrigation"] = addscheme.drip_irrigation;
        //            rec["applied_apmip"] = addscheme.applied_apmip;
        //            //rec["bore_well"] = addscheme.bore_well;
        //            rec["vermi_compost"] = addscheme.vermi_compost;
        //            rec["pumps"] = addscheme.pumps;
        //            rec["date_sch_filing"]=DateAndTime.Now;
        //            rec["Agency_ppo"] = addscheme.Agency_ppo;
        //            rec["IPAddress"] = Request.HttpContext.Connection.RemoteIpAddress;

        //            ds.Tables["benf"].Rows.Add(rec);
        //            cmdbldr = new SqlCommandBuilder(dk);
        //            dk.Update(ds, "benf");
        //            cons.Close();
        //            return "1";
        //        }
        //        catch
        //        {
        //            cons.Close();
        //            return "0";
        //        }
        //    }
        //    else if (targetVal == 0 && kon != "14")
        //    {

        //        return "Check whether District targets are updated as per AAP for current year";

        //    }
        //    else if ((FinalArea > targetVal))
        //    {

        //        return "Your Target is Exceeded";

        //    }
        //    else
        //    {

        //        string msg = "";
        //        DataRow rec;
        //        string tabname = tablenamesch(addscheme.ll_state_code, addscheme.ll_district_code, addscheme.year_code);
        //        ConnectionOpen(kon);
        //        SqlDataAdapter dk = new SqlDataAdapter("select * from " + tabname, cons);
        //        ds = new DataSet();
        //        dk.Fill(ds, "benf");
        //        cons.Open();
        //        try
        //        {
        //            rec = ds.Tables["benf"].NewRow();

        //            rec["appl_reg_no"] = addscheme.appl_reg_no;
        //            rec["year_code"] = addscheme.year_code;
        //            rec["dept_code"] = addscheme.dept_code;
        //            rec["scheme_code"] = addscheme.scheme_code;
        //            rec["component_type_code"] = addscheme.component_type_code;
        //            rec["component_code"] = addscheme.component_code;
        //            rec["sub_component_code"] = addscheme.sub_component_code;
        //            rec["crop_item_code"] = addscheme.crop_item_code;
        //            rec["irrigation_source_code"] = addscheme.irrigation_source_code;
        //            rec["soiltype_code"] = addscheme.soiltype_code;
        //            rec["landtype_code"] = addscheme.landtype_code;
        //            rec["survey_no"] = addscheme.survey_no;
        //            rec["land_area_own"] = addscheme.land_area_own;
        //            rec["land_area"] = addscheme.land_area;
        //            rec["ll_state_code"] = addscheme.ll_state_code;
        //            rec["ll_district_code"] = addscheme.ll_district_code;
        //            rec["ll_mandal_code"] = addscheme.ll_mandal_code;
        //            rec["ll_panchayat_code"] = addscheme.ll_panchayat_code;
        //            rec["ll_village_code"] = addscheme.ll_village_code;
        //            rec["ll_habitation_code"] = addscheme.ll_habitation_code;
        //            rec["unit_code"] = addscheme.unit_code;
        //            rec["drip_irrigation"] = addscheme.drip_irrigation;
        //            rec["applied_apmip"] = addscheme.applied_apmip;
        //            //rec["bore_well"] = addscheme.bore_well;
        //            rec["vermi_compost"] = addscheme.vermi_compost;
        //            rec["pumps"] = addscheme.pumps;
        //            rec["date_sch_filing"] = DateAndTime.Now;
        //            rec["Agency_ppo"] = addscheme.Agency_ppo;
        //            rec["IPAddress"] = Request.HttpContext.Connection.RemoteIpAddress;

        //            ds.Tables["benf"].Rows.Add(rec);
        //            cmdbldr = new SqlCommandBuilder(dk);
        //            dk.Update(ds, "benf");
        //            cons.Close();
        //            return "1";
        //        }
        //        catch
        //        {
        //            cons.Close();
        //            return "0";
        //        }
        //    }

        //}
        private string check_createPB(string kon, string Statecode, string Districtcode, string Yearcode)
        {
            string tabename, tabexit;
            tabename = tablepbname(Statecode, Districtcode);
            tabexit = checktable(tabename, kon);
            if (tabexit == "0")
            {
                tabexit = createtablepb(Statecode, Districtcode, kon);
                if (tabexit == "success")
                    return tabename;
                else
                    return tabename;

            }
            else
            {
                return tabexit;
            }
        }
        private string createtablepb(string statecd, string distcd, string kon)
        {
            ConnectionOpen(kon);

            string stname;

            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }

            try
            {
                SqlCommand cmd = new SqlCommand("CREATE TABLE [dbo].[" + stname + "_bm_pb" + "]([state_code] [nvarchar](2) NOT NULL,[district_code] [nvarchar](2) NOT NULL,[division_code] [nvarchar](2) NULL,[mandal_code] [nvarchar](2) NOT NULL,[panchayat_code] [nvarchar](2) NULL,[village_code] [nvarchar](3) NULL,[appl_reg_no] [nvarchar](20) NOT NULL,[date_appl] [nvarchar](20) NULL,[project_name] [nvarchar](50) NULL,[product_name] [nvarchar](30) NULL,[appl_type] [nvarchar](1) NULL,[applicant_name] [nvarchar](30) NULL,[applicant_sirname] [nvarchar](15) NULL,[so_wo_do_ho] [nvarchar](1) NULL,[gender] [nvarchar](1) NULL,[swdh_name] [nvarchar](30) NULL,[relation_applicant] [nvarchar](1) NULL,[h_no] [nvarchar](20) NULL,[street_location] [nvarchar](50) NULL,[email_id] [nvarchar](50) NULL,[pin_code] [nvarchar](6) NULL,[mobile_no] [nvarchar](12) NULL,[std_code] [nvarchar](5) NULL,[phone_resi] [nvarchar](8) NULL,[fax_no] [nvarchar](12) NULL,[idproof_code] [nvarchar](2) NULL,[idproof_details] [nvarchar](25) NULL,[applicant_age] [int] NULL,[caste_code] [nvarchar](2) NULL,[category_code] [nvarchar](2) NULL,[qualification_code] [nvarchar](2) NULL,[component_type_code] [nvarchar](2) NOT NULL,[component_code] [nvarchar](2) NOT NULL,[sub_component_code] [nvarchar](2) NOT NULL,[crop_item_code] [nvarchar](2) NOT NULL,[year_code] [nvarchar](2) NOT NULL,[survey_no] [nvarchar](15) NULL,[land_area] [decimal](10, 3) NULL,[land_type] [nvarchar](20) NULL,[ll_state_code] [nvarchar](2) NULL,[ll_district_code] [nvarchar](2) NULL,[ll_mandal_code] [nvarchar](2) NULL,[ll_panchayat_code] [nvarchar](2) NULL,[ll_village_code] [nvarchar](3) NULL,[pan_card_no] [nvarchar](15) NULL,[unit_code] [nvarchar](4) NULL,[Objective] [nvarchar](100) NULL,[Cost_Project] [decimal](10,2) NULL,[Subsidy_Project] [decimal](10,2) NULL,[SWOT] [nvarchar](1) NULL,[appli_status_bc] [nvarchar](1) NULL,[appli_status_ac] [nvarchar](1) NULL,[adh_approval] [nvarchar](1) NULL,[approved_date] [nvarchar](10) NULL,[pre_counsel_date] [nvarchar](20) NULL,[counsel_time] [nvarchar](15) NULL,[counsel_place] [nvarchar](50) NULL,[counsel_docs] [nvarchar](100) NULL,[counsel_status] [nvarchar](1) NULL,[bank_code] [nvarchar](3) NULL,[branch_code] [nvarchar](3) NULL,[branch_ECS_code] [nvarchar](15) NULL,[account_no] [nvarchar](15) NULL,[remarks1] [nvarchar](150) NULL,[remarks2] [nvarchar](150) NULL,[slec_approval] [nvarchar](1) NULL,[slec_app_date] [nvarchar](10) NULL,[slec_remarks] [nvarchar](50) NULL,[dlec_approval] [nvarchar](1) NULL,[dlec_app_date] [nvarchar](10) NULL,[dlec_remarks] [nvarchar](50) NULL,[ad_approval] [nvarchar](1) NULL,[ad_app_date] [nvarchar](10) NULL,[ad_remarks] [nvarchar](50) NULL,[ed_approval] [nvarchar](1) NULL,[ed_app_date] [nvarchar](10) NULL,[ed_remarks] [nvarchar](50) NULL,[nlec_approval] [nvarchar](1) NULL,[nlec_app_date] [nvarchar](10) NULL,[nlec_remarks] [nvarchar](50) NULL,[md_approval] [nvarchar](1) NULL,[md_app_date] [nvarchar](10) NULL,[md_remarks] [nvarchar](50) NULL,[IsDeleted] [bit] NULL DEFAULT ((0)),[UserName] [nvarchar](50) NULL,[IPAddress] [nvarchar](16) NULL,[Date] [nvarchar](20) NULL,[Time] [nvarchar](20) NULL,[Year] [nvarchar](20) NOT NULL,CONSTRAINT [PK_" + stname + "_bm_pb" + "] PRIMARY KEY CLUSTERED([state_code] ASC,[district_code] ASC,[mandal_code] ASC,[appl_reg_no] ASC,[component_type_code] ASC,[component_code] ASC,[sub_component_code] ASC,[crop_item_code] ASC,[year_code] ASC) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]) ON [PRIMARY]", cons);
                cons.Open();
                int i = cmd.ExecuteNonQuery();
                cons.Close();
                return "success";
                //return stname + "_bm_pb";

            }
            catch (Exception)
            {
                return "exit";
                //return stname + "_bm_pb";
            }
        }
        private string tablepbname(string Statecode, string Districtcode)
        {
            string stname, statecd, distcd;

            statecd = Statecode;
            distcd = Districtcode;


            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }


            return stname + "_bm_pb";
        }
        private string checkuserexitpb(AddFarmer_PB strobj, string kon)
        {
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd = new SqlCommand("select count(*) from UIHis_bm_pb  where applicant_name like '" + strobj.applicant_name + "%' and swdh_name like '" + strobj.swdh_name + "%' and state_code='" + strobj.state_code + "' and district_code='" + strobj.district_code + "' and mandal_code='" + strobj.mandal_code + "' and village_code='" + strobj.village_code + "' and caste_code='" + strobj.caste_code + "' and category_code='" + strobj.category_code + "' ", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();
            return no;
        }


        [HttpGet]
        [Route("[action]")]
        public ActionResult<IEnumerable<Dash_count>> Dashcount(string kon)
        {
            ConnectionOpen(kon);
            string no = "0";
            var Dash_count = new List<Dash_count>();
                 SqlCommand cmd = new SqlCommand("Select (Select Count(*) from UIHis_bm2526 bm INNER JOIN location as vil ON bm.district_code= vil.district_code and bm.mandal_code = vil.mandal_code and bm.panchayat_code = vil.panchayat_code and bm.village_code = vil.village_code) as TBen ,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no INNER JOIN location as vil ON bm.district_code= vil.district_code and bm.mandal_code = vil.mandal_code and bm.panchayat_code = vil.panchayat_code and bm.village_code = vil.village_code) as Tsch", cons);
                
           
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Dash_count Dash = new Dash_count();
                Dash.Tben = dr[0].ToString();
                Dash.Tsch = dr[1].ToString();
                Dash_count.Add(Dash);
            }
            cons.Close();
            return Dash_count;
        }

        [HttpGet]
        [Route("[action]")]
        public ActionResult<IEnumerable<Dash_count>> Dashcounts(string scheme ,string kon)
        {
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmd;
            var Dash_count = new List<Dash_count>();
            if(scheme=="0")
            {
                 cmd = new SqlCommand("Select (Select Count( distinct appl_reg_no) from UIHis_bm2526 bm INNER JOIN location as vil ON bm.district_code= vil.district_code and bm.mandal_code = vil.mandal_code and bm.panchayat_code = vil.panchayat_code and bm.village_code = vil.village_code) as TBen ,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no INNER JOIN location as vil ON bm.district_code= vil.district_code and bm.mandal_code = vil.mandal_code and bm.panchayat_code = vil.panchayat_code and bm.village_code = vil.village_code) as Tsch", cons);
            }
            else
            {
                // SqlCommand cmd = new SqlCommand("Select (Select Count(*) from UIHis_bm2526) as TBen ,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no) as Tsch,(Select Count( distinct  bm.appl_reg_no) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='07') as MBen,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='07') as MSch,(Select Count( distinct  bm.appl_reg_no) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='31') as IBen,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='31') as ISch,(Select Count( distinct  bm.appl_reg_no) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='32') as SBen,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='32') as SSch,(Select Count( distinct  bm.appl_reg_no) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='33') as SSBen,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='33') as SSSch,(Select Count( distinct  bm.appl_reg_no) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='36') as RBen,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no where sch.scheme_code='36') as RSch", cons);
                 cmd = new SqlCommand("Select (Select Count( distinct bm.appl_reg_no) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no INNER JOIN location as vil ON bm.district_code= vil.district_code and bm.mandal_code = vil.mandal_code and bm.panchayat_code = vil.panchayat_code and bm.village_code = vil.village_code where sch.scheme_code='" + scheme+"') as RBen ,(Select Count(*) from UIHis_bm2526 bm inner Join UIHis_Sch2526 sch on bm.appl_reg_no=sch.appl_reg_no INNER JOIN location as vil ON bm.district_code= vil.district_code and bm.mandal_code = vil.mandal_code and bm.panchayat_code = vil.panchayat_code and bm.village_code = vil.village_code where sch.scheme_code='" + scheme+"') as RSch", cons);
            }
                
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Dash_count Dash = new Dash_count();
             
                Dash.Rben = dr[0].ToString();
                Dash.Rsch = dr[1].ToString();
                Dash_count.Add(Dash);
            }
            cons.Close();
            return Dash_count;
        }


        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> AddBeneficiary_PB(AddFarmer_PB strobj, string kon)
        {
            if (string.IsNullOrEmpty(strobj.state_code) || string.IsNullOrEmpty(strobj.district_code) ||
                string.IsNullOrEmpty(strobj.mandal_code) || string.IsNullOrEmpty(strobj.panchayat_code) ||
                string.IsNullOrEmpty(strobj.village_code) || string.IsNullOrEmpty(strobj.so_wo_do_ho) ||

                string.IsNullOrEmpty(strobj.account_no) || string.IsNullOrEmpty(strobj.bank_code) ||
                string.IsNullOrEmpty(strobj.applicant_name) || string.IsNullOrEmpty(strobj.swdh_name) ||
                string.IsNullOrEmpty(strobj.category_code) || string.IsNullOrEmpty(strobj.caste_code) ||
                string.IsNullOrEmpty(strobj.year_code) ||
                string.IsNullOrEmpty(strobj.appl_type) || string.IsNullOrEmpty(strobj.gender) ||
                string.IsNullOrEmpty(strobj.h_no) || string.IsNullOrEmpty(strobj.street_location) ||
                string.IsNullOrEmpty(strobj.email_id) || string.IsNullOrEmpty(strobj.pin_code) ||
                string.IsNullOrEmpty(strobj.mobile_no) || string.IsNullOrEmpty(strobj.std_code) ||
                string.IsNullOrEmpty(strobj.phone_resi) || string.IsNullOrEmpty(strobj.applicant_age) ||
                string.IsNullOrEmpty(strobj.qualification_code) ||
                string.IsNullOrEmpty(strobj.pan_card_no) || string.IsNullOrEmpty(strobj.kissan_card_no) ||
                string.IsNullOrEmpty(strobj.ration_no) || string.IsNullOrEmpty(strobj.ellection_no) ||
                string.IsNullOrEmpty(strobj.aadhaar_no) || string.IsNullOrEmpty(strobj.income) ||
                string.IsNullOrEmpty(strobj.dept_code) || string.IsNullOrEmpty(strobj.branch_code) ||
                string.IsNullOrEmpty(strobj.branch_ECS_code)
                )
            {
                return BadRequest();
            }
            if (!Regex.IsMatch(strobj.branch_ECS_code, alphnumeric) || !Regex.IsMatch(strobj.applicant_name, alphnumeric) || !Regex.IsMatch(strobj.pan_card_no, alphnumeric) ||
                !Regex.IsMatch(strobj.ellection_no, alphnumeric) || !Regex.IsMatch(strobj.kissan_card_no, alphnumeric) || !Regex.IsMatch(strobj.ration_no, alphnumeric) ||
                !Regex.IsMatch(strobj.swdh_name, alphnumeric) || !Regex.IsMatch(strobj.state_code, numberpattern) || !Regex.IsMatch(strobj.gender, charactersPattern) ||
                !Regex.IsMatch(strobj.district_code, numberpattern) || !Regex.IsMatch(strobj.mandal_code, numberpattern) ||
                !Regex.IsMatch(strobj.panchayat_code, numberpattern) || !Regex.IsMatch(strobj.village_code, numberpattern) || !Regex.IsMatch(strobj.street_location, specialcharspattern) ||

                !Regex.IsMatch(strobj.h_no, specialcharspattern) || !Regex.IsMatch(strobj.so_wo_do_ho, numberpattern) ||
                !Regex.IsMatch(strobj.aadhaar_no, numberpattern) || !Regex.IsMatch(strobj.email_id, specialcharspattern) ||
                !Regex.IsMatch(strobj.account_no, numberpattern) || !Regex.IsMatch(strobj.dept_code, numberpattern) ||
                !Regex.IsMatch(strobj.category_code, numberpattern) || !Regex.IsMatch(strobj.branch_code, numberpattern) ||
                !Regex.IsMatch(strobj.year_code, numberpattern) || !Regex.IsMatch(strobj.income, numberpattern) ||
                !Regex.IsMatch(strobj.appl_type, numberpattern) || !Regex.IsMatch(strobj.std_code, numberpattern) ||
                !Regex.IsMatch(strobj.mobile_no, numberpattern) || !Regex.IsMatch(strobj.pin_code, numberpattern) ||
                !Regex.IsMatch(strobj.phone_resi, numberpattern) || !Regex.IsMatch(strobj.caste_code, numberpattern) ||
                !Regex.IsMatch(strobj.qualification_code, numberpattern) || !Regex.IsMatch(strobj.bank_code, numberpattern)

                )
            {
                return BadRequest();
            }

            ConnectionOpen(kon);
            string benCode = "";
            string Applicationregno = "";
            string user = checkuserexitpb(strobj, kon);

            if (user == "0")
            {

                // rec = ds.Tables["benficiarynpb"].NewRow();
                string regNo = "P" + strobj.year_code + Convert.ToString(strobj.state_code) + Convert.ToString(strobj.district_code) + Convert.ToString(strobj.mandal_code);
                benCode = getRegNo(regNo, "UIHis_bm_pb", kon);

                if (benCode != "")
                {
                    string bid = benCode.Substring(9, 4);
                    int benNo = Convert.ToInt32(bid);
                    benNo = benNo + 1;
                    bid = String.Format("{0:0000}", benNo);
                    Applicationregno = regNo + bid;
                }
                else
                {
                    Applicationregno = regNo + "0001";
                }
                if (strobj.so_wo_do_ho == null)
                {
                    strobj.so_wo_do_ho = "1";
                }
                if (strobj.agency_code == null)
                {
                    strobj.agency_code = " ";
                    strobj.agency_regno = "";
                    strobj.loc_location = "";
                    strobj.loc_name = "";
                    strobj.loc_relation = "";
                    strobj.userName = "";
                    strobj.iPAddress = "";
                }
                string insert = "";
                try
                {
                    insert = "insert into UIHis_bm_pb(appl_reg_no,state_code,district_code,mandal_code,panchayat_code,village_code,habitation_code,date_appl,appl_type,applicant_name,gender,swdh_name" +
                        ",so_wo_do_ho,h_no,street_location,email_id,pin_code,mobile_no,std_code,phone_resi,applicant_age,caste_code,category_code,qualification_code,agency_code,agency_regno" +
                        ",Loc_name,Loc_relation,Loc_location,year_code,pan_card_no,Kissan_card_no,Ration_no,Ellection_no,Aadhaar_no,income,dept_code,bank_code,branch_code,branch_ECS_code,account_no,UserName,IPAddress,Date,Time)values(" +
                        "@appl_reg_no,@state_code,@district_code,@mandal_code,@panchayat_code,@village_code,@habitation_code,convert(date,@date_appl,103),@appl_type,@applicant_name,@gender,@swdh_name" +
                        ",@so_wo_do_ho,@h_no,@street_location,@email_id,@pin_code,@mobile_no,@std_code,@phone_resi,@applicant_age,@caste_code,@category_code,@qualification_code,@agency_code,@agency_regno" +
                        ",@Loc_name,@Loc_relation,@Loc_location,@year_code,@pan_card_no,@Kissan_card_no,@Ration_no,@Ellection_no,@Aadhaar_no,@income,@dept_code,@bank_code,@branch_code,@branch_ECS_code,@account_no,@UserName,@IPAddress,getDate(),CONVERT(TIME,GETDATE()))";

                    using (SqlCommand strcmd = new SqlCommand(insert, cons))
                    {
                        strcmd.Parameters.AddWithValue("@appl_reg_no", Applicationregno);
                        strcmd.Parameters.AddWithValue("@state_code", strobj.state_code);
                        strcmd.Parameters.AddWithValue("@district_code", strobj.district_code);
                        strcmd.Parameters.AddWithValue("@mandal_code", strobj.mandal_code);
                        strcmd.Parameters.AddWithValue("@panchayat_code", strobj.panchayat_code);
                        strcmd.Parameters.AddWithValue("@village_code", strobj.village_code);
                        strcmd.Parameters.AddWithValue("@habitation_code", strobj.habitation_code);
                        strcmd.Parameters.AddWithValue("@date_appl", DateTime.Now);
                        strcmd.Parameters.AddWithValue("@appl_type", strobj.appl_type);
                        strcmd.Parameters.AddWithValue("@applicant_name", strobj.applicant_name);
                        //strcmd.Parameters.AddWithValue("@applicant_sirname", strobj.applicant_sirname);
                        strcmd.Parameters.AddWithValue("@gender", strobj.gender);
                        strcmd.Parameters.AddWithValue("@swdh_name", strobj.swdh_name);
                        // strcmd.Parameters.AddWithValue(insert += "so_wo_do_ho,h_no,street_location,email_id,pin_code,mobile_no,std_code,phone_resi,fax_no,applicant_age,caste_code,category_code,qualification_code,agency_code,agency_regno");
                        strcmd.Parameters.AddWithValue("@so_wo_do_ho", strobj.so_wo_do_ho);
                        strcmd.Parameters.AddWithValue("@h_no", strobj.h_no);
                        strcmd.Parameters.AddWithValue("@street_location", strobj.street_location);
                        strcmd.Parameters.AddWithValue("@email_id", strobj.email_id);
                        strcmd.Parameters.AddWithValue("@pin_code", strobj.pin_code);
                        strcmd.Parameters.AddWithValue("@mobile_no", strobj.mobile_no);
                        strcmd.Parameters.AddWithValue("@std_code", strobj.std_code);
                        strcmd.Parameters.AddWithValue("@phone_resi", strobj.phone_resi);
                        // strcmd.Parameters.AddWithValue("@fax_no", strobj.fax_no);
                        strcmd.Parameters.AddWithValue("@applicant_age", strobj.applicant_age);
                        strcmd.Parameters.AddWithValue("@caste_code", strobj.caste_code);
                        strcmd.Parameters.AddWithValue("@category_code", strobj.category_code);
                        strcmd.Parameters.AddWithValue("@qualification_code", strobj.qualification_code);
                        strcmd.Parameters.AddWithValue("@agency_code", strobj.agency_code);
                        strcmd.Parameters.AddWithValue("@agency_regno", strobj.agency_regno);
                        //   strcmd.Parameters.AddWithValue(nsert += "Loc_name,Loc_relation,Loc_location,year_code,pan_card_no,Kissan_card_no,Ration_no,Ellection_no,Aadhaar_no,Profession,income,unit_code,dept_code,scheme_code,bank_code,branch_code,branch_ECS_code,account_no,UserName,IPAddress,Date,Time");
                        strcmd.Parameters.AddWithValue("@Loc_name", strobj.loc_name);
                        strcmd.Parameters.AddWithValue("@Loc_relation", strobj.loc_relation);
                        strcmd.Parameters.AddWithValue("@Loc_location", strobj.loc_location);
                        strcmd.Parameters.AddWithValue("@year_code", strobj.year_code);
                        strcmd.Parameters.AddWithValue("@pan_card_no", strobj.pan_card_no);
                        strcmd.Parameters.AddWithValue("@Kissan_card_no", strobj.kissan_card_no);
                        strcmd.Parameters.AddWithValue("@Ration_no", strobj.ration_no);
                        strcmd.Parameters.AddWithValue("@Ellection_no", strobj.ellection_no);
                        strcmd.Parameters.AddWithValue("@Aadhaar_no", strobj.aadhaar_no);
                        //strcmd.Parameters.AddWithValue("@Profession", strobj.profession);
                        strcmd.Parameters.AddWithValue("@income", strobj.income);
                        //strcmd.Parameters.AddWithValue("@unit_code", strobj.unit_code);
                        strcmd.Parameters.AddWithValue("@dept_code", strobj.dept_code);
                        //strcmd.Parameters.AddWithValue("@scheme_code", strobj.scheme_code);
                        strcmd.Parameters.AddWithValue("@bank_code", strobj.bank_code);
                        strcmd.Parameters.AddWithValue("@branch_code", strobj.branch_code);
                        strcmd.Parameters.AddWithValue("@branch_ECS_code", strobj.branch_ECS_code);
                        strcmd.Parameters.AddWithValue("@account_no", strobj.account_no);
                        strcmd.Parameters.AddWithValue("@UserName", strobj.userName);
                        strcmd.Parameters.AddWithValue("@IPAddress", strobj.iPAddress);

                        cons.Open();
                        strcmd.ExecuteNonQuery();
                        cons.Close();
                        return Applicationregno;
                    }
                }
                catch { }
                finally
                {
                    cons.Close();
                }
                return "0";
            }
            else
            {
                return "0";
                cons.Close();
            }
        }

        
       

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<pbComponent> GetPbComponents(string kon, string dept_code, string scheme_code, string year_code)
        {
            ConnectionOpen(kon);
            List<pbComponent> pbComponents = new List<pbComponent>();
            SqlCommand cmd = new SqlCommand("select pbcomponent_code,pbcomponent_name from pbcomponent_master where dept_code='" + dept_code + "' and scheme_code='" + scheme_code + "' and year_code='" + year_code + "'", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                pbComponent pb = new pbComponent();
                pb.pbcomponent_code = dr["pbcomponent_code"].ToString();
                pb.pbcomponent_name = dr["pbcomponent_name"].ToString();
                pbComponents.Add(pb);
            }
            return pbComponents;
        }

        
        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<IEnumerable<PBTermsandConditions>>> GetPBTermsandConditions(string kon)
        {
            if (string.IsNullOrEmpty(kon) || !Regex.IsMatch(kon, numberpattern))
            {
                return BadRequest("Invalid Input");
            }

            ConnectionOpen(kon);
            var pBTermsandConditions = new List<PBTermsandConditions>();
            try
            {
                SqlCommand cmd = new SqlCommand("select terms_conditions, terms_conditions_ll,remarks,uid from pbterm_conditions", cons);
                cons.Open();
                SqlDataReader dataReader = cmd.ExecuteReader();
                while (dataReader.Read())
                {
                    PBTermsandConditions pBTermsandConditions1 = new PBTermsandConditions();
                    pBTermsandConditions1.terms_conditions = dataReader["terms_conditions"].ToString();
                    pBTermsandConditions1.terms_conditions_ll = dataReader["terms_conditions_ll"].ToString();
                    pBTermsandConditions1.remarks = dataReader["remarks"].ToString();
                    pBTermsandConditions1.uid = dataReader["uid"].ToString();
                    pBTermsandConditions.Add(pBTermsandConditions1);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                cons.Close();
            }

            return Ok(pBTermsandConditions);
        }

        
        [HttpPut]
        [Route("[action]")]
        public async Task<ActionResult<string>> UpdatePbTermsaandCondition(string kon, PBTermsandConditions pBTermsand)
        {
            if (string.IsNullOrWhiteSpace(kon) || string.IsNullOrWhiteSpace(pBTermsand.terms_conditions))
            {
                return BadRequest("Invalid Input");
            }
            if (!Regex.IsMatch(kon, numberpattern) || !Regex.IsMatch(pBTermsand.uid, numberpattern) ||
                !Regex.IsMatch(pBTermsand.terms_conditions, "^[0-9a-zA-Z()-.,@/ ]*$") ||
                (!Regex.IsMatch(pBTermsand.terms_conditions_ll, "^[0-9a-zA-Z()-.,@/ ]*$") && !string.IsNullOrWhiteSpace(pBTermsand.terms_conditions_ll)) ||
                (!Regex.IsMatch(pBTermsand.remarks, "^[0-9a-zA-Z()-.,@/ ]*$") && !string.IsNullOrWhiteSpace(pBTermsand.remarks)))
            {
                return BadRequest("Invalid Input");
            }

            ConnectionOpen(kon);
            string msg = "";
            SqlCommand cmd = new SqlCommand("Update pbterm_conditions set terms_conditions='" + pBTermsand.terms_conditions + "',terms_conditions_ll=N'" + pBTermsand.terms_conditions_ll + "',remarks='" + pBTermsand.remarks + "' WHERE UID='" + pBTermsand.uid + "'", cons);
            cons.Open();
            int i = cmd.ExecuteNonQuery();
            cons.Close();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            return Ok(msg);
        }

        
        [HttpDelete]
        [Route("[action]")]
        public async Task<ActionResult> DeletePbTermsandCondition(string uid, string kon)
        {
            if (!Regex.IsMatch(uid, numberpattern) || !Regex.IsMatch(kon, numberpattern))
            {
                return BadRequest("Invalid Input");
            }
            ConnectionOpen(kon);
            string msg = "";
            SqlCommand cmd = new SqlCommand("delete pbterm_conditions where uid='" + uid + "", cons);
            cons.Open();
            int i = cmd.ExecuteNonQuery();
            cons.Close();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            return Ok(msg);
        }

        
        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> PostPbTermsandcondition(string kon, PBTermsandConditions pBTermsand)
        {
            if (string.IsNullOrWhiteSpace(kon) || string.IsNullOrWhiteSpace(pBTermsand.terms_conditions))
            {
                return BadRequest("Invalid Input");
            }
            if (!Regex.IsMatch(kon, numberpattern) || !Regex.IsMatch(pBTermsand.uid, numberpattern) ||
                !Regex.IsMatch(pBTermsand.terms_conditions, "^[0-9a-zA-Z()-.,@/ ]*$") ||
                (!Regex.IsMatch(pBTermsand.terms_conditions_ll, "^[0-9a-zA-Z()-.,@/ ]*$") && !string.IsNullOrWhiteSpace(pBTermsand.terms_conditions_ll)) ||
                (!Regex.IsMatch(pBTermsand.remarks, "^[0-9a-zA-Z()-.,@/ ]*$") && !string.IsNullOrWhiteSpace(pBTermsand.remarks)) ||
                (!Regex.IsMatch(pBTermsand.username, "^[0-9a-zA-Z()-.,@/ ]*$") && !string.IsNullOrWhiteSpace(pBTermsand.username)) ||
                (!Regex.IsMatch(pBTermsand.IPAddress, IPAddress) && !string.IsNullOrWhiteSpace(pBTermsand.IPAddress)))
            {
                return BadRequest("Invalid Input");
            }
            ConnectionOpen(kon);
            string msg = "";
            SqlCommand cmd = new SqlCommand("insert into pbterm_conditions(terms_conditions,terms_conditions_ll,remarks,UserName,IPAddress,last_upd) VALUES(@terms_conditions,@terms_conditions_ll,@remarks,@UserName,@IPAddress,Getdate())", cons);
            cmd.Parameters.AddWithValue("@terms_conditions", pBTermsand.terms_conditions);
            cmd.Parameters.AddWithValue("@terms_conditions_ll", pBTermsand.terms_conditions_ll);
            cmd.Parameters.AddWithValue("@remarks", pBTermsand.remarks);
            cmd.Parameters.AddWithValue("@UserName", pBTermsand.username);
            cmd.Parameters.AddWithValue("@IPAddress", pBTermsand.IPAddress);
            cons.Open();
            int i = cmd.ExecuteNonQuery();

            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            cons.Close();
            return Ok(msg);
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<PBSchemeEntry_Master> getpbschememaster(string kon, string strwhere)
        {
            ConnectionOpen(kon);
            List<PBSchemeEntry_Master> lstpbschemeentry = new List<PBSchemeEntry_Master>();
            string subwheer = "";
            if (strwhere != "")
            {
                subwheer = strwhere.Substring(0, strwhere.Length - 4);
            }
            SqlCommand cmd = new SqlCommand("select pbc.pbcomponent_code,pbc.pbcomponent_name,pbc.component_type_code,cos.component_type_name,pbc.component_code,cos.component_name,pbc.sub_component_code,cos.sub_component_name,pbc.crop_item_code,cos.crop_item_name,pbc.url from pbcomponenturl_master as pbc INNER JOIN Components as cos ON pbc.component_type_code = cos.component_type_code AND pbc.component_code = cos.component_code AND pbc.sub_component_code = cos.sub_component_code AND pbc.crop_item_code = cos.crop_item_code where " + subwheer + "", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                PBSchemeEntry_Master pBSchemeEntry_Master = new PBSchemeEntry_Master();
                //pBSchemeEntry_Master.pbcomponent_code = dr["pbcomponent_code"].ToString();
                pBSchemeEntry_Master.pbscheme_name = dr["pbcomponent_name"].ToString();
                //pBSchemeEntry_Master.component_type_code = dr["component_type_code"].ToString();
                pBSchemeEntry_Master.component_type_code = dr["component_type_name"].ToString();
                // pBSchemeEntry_Master.component_code = dr["component_code"].ToString();
                pBSchemeEntry_Master.component_code = dr["component_name"].ToString();
                //  pBSchemeEntry_Master.sub_component_code = dr["sub_component_code"].ToString();
                pBSchemeEntry_Master.sub_component_code = dr["sub_component_name"].ToString();
                //  pBSchemeEntry_Master.crop_item_code = dr["crop_item_code"].ToString();
                pBSchemeEntry_Master.crop_item_code = dr["crop_item_name"].ToString();
                pBSchemeEntry_Master.dept_code = dr["url"].ToString();
                lstpbschemeentry.Add(pBSchemeEntry_Master);
            }
            return lstpbschemeentry;
        }

        
        [HttpPost]
        [Route("[action]")]
        public string postPBschemeentryMaster(string kon, PBSchemeEntry_Master pBSchemeEntry_Master)
        {
            ConnectionOpen(kon);
            string msg = "";
            int vcd = 0;
            string vcode = "00";
            vcd = Convert.ToInt32(getmaxpbcomp(kon));
            if (vcd > 10)
            {
                vcode = (vcd + 1).ToString();
            }
            else
            {
                vcode = (vcd + 1).ToString();
            }
            if (pBSchemeEntry_Master.pbscheme_name != "")
            {
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                SqlDataAdapter adapter = new SqlDataAdapter("select  pbcomponent_code from pbcomponent_master where component_type_code='" + pBSchemeEntry_Master.component_type_code + "' and component_code='" + pBSchemeEntry_Master.component_code + "' and sub_component_code='" + pBSchemeEntry_Master.sub_component_code + "' and crop_item_code='" + pBSchemeEntry_Master.crop_item_code + "'  and dept_code='" + pBSchemeEntry_Master.dept_code + "' and scheme_code='" + pBSchemeEntry_Master.scheme_code + "'", cons);
                cons.Open();
                adapter.Fill(ds, "crops");
                dt = ds.Tables["crops"];
                if (dt.Rows.Count > 0)
                {
                    msg = "0";
                    return msg;
                }
                cons.Close();
            }
            SqlCommand cmd = new SqlCommand("insert into pbcomponent_master (dept_code,scheme_code,component_type_code,component_code,sub_component_code,crop_item_code,pbcomponent_code,pbcomponent_name,pageurl) Values (@dept,@scheme,@ctype,@comp,@scomp,@citem,@pbcode,@pbname,@pburl)", cons);
            cons.Open();

            cmd.Parameters.AddWithValue("@dept", pBSchemeEntry_Master.dept_code);
            cmd.Parameters.AddWithValue("@scheme", pBSchemeEntry_Master.scheme_code);
            cmd.Parameters.AddWithValue("@ctype", pBSchemeEntry_Master.component_type_code);
            cmd.Parameters.AddWithValue("@comp", pBSchemeEntry_Master.component_code);
            cmd.Parameters.AddWithValue("@scomp", pBSchemeEntry_Master.sub_component_code);
            cmd.Parameters.AddWithValue("@citem", pBSchemeEntry_Master.crop_item_code);
            cmd.Parameters.AddWithValue("@pbcode", vcode);
            cmd.Parameters.AddWithValue("@pbname", pBSchemeEntry_Master.pbscheme_name);
            cmd.Parameters.AddWithValue("@pburl", "~/ProjectBasedApplicationForm/PBcom_all_schemes.aspx");

            int i = cmd.ExecuteNonQuery();
            cons.Close();
            if (i == 1)
            {
                DataSet ds1 = new DataSet();
                DataTable dt1 = new DataTable();
                SqlDataAdapter adapter1 = new SqlDataAdapter("select  pbcomponent_code from pbcomponenturl_master where component_type_code='" + pBSchemeEntry_Master.component_type_code + "' and component_code='" + pBSchemeEntry_Master.component_code + "' and sub_component_code='" + pBSchemeEntry_Master.sub_component_code + "' and crop_item_code='" + pBSchemeEntry_Master.crop_item_code + "'  and dept_code='" + pBSchemeEntry_Master.dept_code + "' and scheme_code='" + pBSchemeEntry_Master.scheme_code + "'", cons);
                cons.Open();
                adapter1.Fill(ds1, "crops");
                dt1 = ds1.Tables["crops"];
                if (dt1.Rows.Count > 0)
                {
                    msg = "0";
                    return msg;
                }
                cons.Close();

                string myQuery = "insert into pbcomponenturl_master (dept_code,scheme_code,component_type_code,component_code,sub_component_code,crop_item_code,pbcomponent_code,pbcomponent_name,url,year_code) Values (@dept,@scheme,@ctype,@comp,@scomp,@citem,@pbcode,@pbname,@pburl,@year)";
                SqlCommand command = new SqlCommand(myQuery, cons);
                cons.Open();
                command.Parameters.AddWithValue("@dept", pBSchemeEntry_Master.dept_code);
                command.Parameters.AddWithValue("@scheme", pBSchemeEntry_Master.scheme_code);
                command.Parameters.AddWithValue("@ctype", pBSchemeEntry_Master.component_type_code);
                command.Parameters.AddWithValue("@comp", pBSchemeEntry_Master.component_code);
                command.Parameters.AddWithValue("@scomp", pBSchemeEntry_Master.sub_component_code);
                command.Parameters.AddWithValue("@citem", pBSchemeEntry_Master.crop_item_code);
                command.Parameters.AddWithValue("@pbcode", vcode);
                command.Parameters.AddWithValue("@pbname", pBSchemeEntry_Master.pbscheme_name);
                command.Parameters.AddWithValue("@pburl", "~/ProjectBasedApplicationForm/PBcom_all_schemes.aspx");
                command.Parameters.AddWithValue("@year", pBSchemeEntry_Master.year_code);
                int j = command.ExecuteNonQuery();
                if (j == 1)
                {
                    msg = "1";
                }
                cons.Close();
            }
            return msg;
        }
        private string getmaxpbcomp(string kon)
        {
            //SqlConnection cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["uihstates"].ToString());
            ConnectionOpen(kon);
            string maxpbcode = string.Empty, sqlStr = String.Empty;
            sqlStr = "Select max(cast(pbcomponent_code as integer)) as maxval from pbcomponenturl_master";
            cons.Open();
            SqlCommand cmd = new SqlCommand(sqlStr, cons);
            SqlDataReader drAppli_reg = cmd.ExecuteReader();
            while (drAppli_reg.Read())
            {
                maxpbcode = drAppli_reg[0].ToString().Trim();
            }
            cons.Close();
            return maxpbcode;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Workstages_uihispb> getPBWorkstages_uihispb(string kon)
        {
            ConnectionOpen(kon);
            List<Workstages_uihispb> lstWorkstages_uihispb = new List<Workstages_uihispb>();
            SqlCommand cmd = new SqlCommand("select * from Workstages_uihispb", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Workstages_uihispb uihispb = new Workstages_uihispb();
                uihispb.Workstage_permits = dr["Workstage_permits"].ToString();
                uihispb.Workstage_name = dr["Workstage_name"].ToString();
                uihispb.Workstage_code = dr["Workstage_code"].ToString();
                uihispb.Workstage_cash = dr["Workstage_cash"].ToString();
                lstWorkstages_uihispb.Add(uihispb);
            }
            cons.Close();
            return lstWorkstages_uihispb;
        }

        
        [HttpDelete]
        [Route("[action]")]
        public void deleteesticomp(string kon, string Esticompcode)
        {
            ConnectionOpen(kon);
            String sqlstr = "delete Workstages_uihispb where Workstage_code='" + Esticompcode + "'";
            cons.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cons);
            cmd.ExecuteNonQuery();
            cons.Close();
        }

        
        [HttpPut]
        [Route("[action]")]
        public string updateWSpb(string kon, Workstages_uihispb uihispb)
        {
            ConnectionOpen(kon);
            string msg = "";
            String sqlstr = "Update Workstages_uihispb set Workstage_name='" + uihispb.Workstage_name + "',Workstage_desc='" + uihispb.Workstage_desc + "',Workstage_cash='" + uihispb.Workstage_cash + "',Workstage_permits='" + uihispb.Workstage_permits + "' where Workstage_code='" + uihispb.Workstage_code + "'";
            cons.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cons);
            int i = cmd.ExecuteNonQuery();
            cons.Close();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            return msg;
        }

        
        [HttpPost]
        [Route("[action]")]
        public string postWspb(string kon, Workstages_uihispb uihispb)
        {
            ConnectionOpen(kon);
            string reg = "";
            string WorkstageCode = "";
            string sqlstr = "select max(Workstage_code) as MAXNUM from Workstages_uihispb";
            cons.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cons);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                reg = dr[0].ToString().Trim();
            }
            cons.Close();
            if (reg != "")
            {
                int vcd = Convert.ToInt32(reg);
                vcd = vcd + 1;

                if (vcd < 10)
                {
                    reg = "0" + Convert.ToString(vcd);
                }
                else
                    reg = Convert.ToString(vcd);

                WorkstageCode = reg;
            }
            else
            {
                WorkstageCode = "01";
            }
            string msg = "";
            string query = "insert into Workstages_uihisPB (Workstage_code,Workstage_name,Workstage_permits,Workstage_cash)values(@Workstage_code,@Workstage_name,@Workstage_permits,@Workstage_cash) ";
            SqlCommand command = new SqlCommand(query, cons);
            command.Parameters.AddWithValue("@Workstage_code", reg);
            command.Parameters.AddWithValue("@Workstage_name", uihispb.Workstage_name);
            command.Parameters.AddWithValue("@Workstage_permits", uihispb.Workstage_permits);
            command.Parameters.AddWithValue("@Workstage_cash", uihispb.Workstage_cash);
            cons.Open();
            int i = command.ExecuteNonQuery();
            cons.Close();
            if (i == 1)
            {
                msg = "1";
            }
            else
            {
                msg = "0";
            }
            return msg;
        }

        
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<DeletePBbeneficiaryData> getDeletePBbeneficiaryData(string kon, string whrstr)
        {
            ConnectionOpen(kon);
            List<DeletePBbeneficiaryData> lstDeletePBbeneficiaryData = new List<DeletePBbeneficiaryData>();
            SqlCommand cmd = new SqlCommand("select Distinct ben.appl_reg_no,ben.applicant_name,ben.swdh_name,ben.gender,ben.applicant_age,dist.district_name,mad.mandal_name,cast.caste_name from UIHis_bm_pb as ben INNER JOIN district_master as dist ON ben.district_code=dist.district_code INNER JOIN mandal_master as mad ON ben.district_code=mad.district_code and ben.mandal_code=mad.mandal_code INNER JOIN caste_master as cast ON ben.caste_code=cast.caste_code  where " + whrstr + " ", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                DeletePBbeneficiaryData deletePBbeneficiaryData = new DeletePBbeneficiaryData();
                deletePBbeneficiaryData.applicant_name = dr["applicant_name"].ToString();
                deletePBbeneficiaryData.swdh_name = dr["swdh_name"].ToString();
                deletePBbeneficiaryData.appl_reg_no = dr["appl_reg_no"].ToString();
                deletePBbeneficiaryData.applicant_age = dr["applicant_age"].ToString();
                deletePBbeneficiaryData.district_name = dr["district_name"].ToString();
                deletePBbeneficiaryData.mandal_name = dr["mandal_name"].ToString();
                deletePBbeneficiaryData.caste_name = dr["caste_name"].ToString();
                lstDeletePBbeneficiaryData.Add(deletePBbeneficiaryData);
            }

            return lstDeletePBbeneficiaryData;
        }

        
        [HttpDelete]
        [Route("[action]")]
        public int deleteapp(string appno, string kon)
        {
            ConnectionOpen(kon);
            DataTable userdt = new DataTable();
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter("Select a.appl_reg_no from UIHis_bm_pb as a full outer join pb_schemefilingdetails as b on a.appl_reg_no=b.appl_reg_no where a.appl_reg_no='" + appno + "' and b.adh_approval IS NULL", cons);
            da.Fill(ds, "ddhappr");
            userdt = ds.Tables["ddhappr"];
            //userdt = CheckBenDDHAppr(appno,kon);
            if (userdt.Rows.Count > 0)
            {
                try
                {

                    string result = "", odresult = "";

                    odresult = docbenpbdata(appno, kon);
                    if (odresult == "success")
                    {
                        result = odbenpbdata(appno, kon);

                        if (odresult == "success")
                        {
                            result = updatebenpbdata(appno, kon);
                            if (result == "success")
                            {
                                deleteschuploaddocs(appno, kon);
                                deletebendoc(appno, kon);
                                deletebenod(appno, kon);
                                deletebenScheme(appno, kon);
                                deletepbben(appno, kon);

                                //lblmsg.Text = "Beneficiary Data Deleted Successfully";

                                //GridView1.Visible = false;

                                return 1;
                            }
                            else
                            {
                                // lblmsg.Text = "Beneficiary Data Not  Deleted";
                                //GridView1.Visible = false;
                                return 0;
                            }

                        }
                        else
                        {
                            // lblmsg.Text = "Beneficiary Data Not Deleted";

                            //GridView1.Visible = false;
                            return 0;
                        }
                    }

                    else
                    {
                        //lblmsg.Text = "Beneficiary Data Not Deleted";

                        //GridView1.Visible = false;
                        return 0;
                    }
                }
                catch (Exception ex)
                {
                    //lblmsg.Text = "Beneficiary Data Not Deleted";

                    //lblmsg.Text = ex.Message;
                    return 0;
                }
            }
            else
            {
                // lblmsg.Visible = true;
                //ASPNET_MsgBox("This Application is Approved by DDH,you can not delete this application");
                // lblmsg.Text = "This Application is Approved by DDH,you can not delete this application";
                return 0;

            }
        }

        private string docbenpbdata(string regno, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                String sqlstr = "INSERT INTO pb_uploaddocshis(appl_reg_no,img_type,doc_type,photo,image_number) SELECT appl_reg_no,img_type,doc_type,photo,image_number FROM pb_uploaddocs WHERE appl_reg_no='" + regno + "'";

                cons.Open();
                SqlCommand cmd = new SqlCommand(sqlstr, cons);
                cmd.ExecuteNonQuery();
                cons.Close();

                return "success";
            }
            catch (Exception)
            {
                cons.Close();
                return "exit";
            }


        }

        private string odbenpbdata(string regno, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                String sqlstr = "INSERT INTO UIHis_od_pbhis(appl_reg_no,year_code,Project_cd,Back_Promoters,Location_Project,Fin_Project_name,Funding_Agency,Fin_Est_Cost,Fin_Subsidy," +
                    "Fin_Total,Freq_M_Ope,Mark_Season,Mark_Regu,Mark_Name,Mark_Add,Mark_road,Const_Type,Cons_Date_Reg,Cons_AuthoPaidup,Cons_Promoter_const,Cons_Attach_proof," +
                    "Manag_name,Manag_Address,COP_Building,COP_PlantAndMachinery,COP_Contigencies,COP_MislenaousFixedAssets,COP_WorkingCaptialMargin,COP_PreOperativeExp,COP_other," +
                    "COP_total,COP_PromoterShare,COP_BankTermLoan,COP_Subsidy,COP_QuasiEquity,COP_WorkingCaptialMargin1,COP_UnsecuredLoan,COP_other1,COP_Total1,DCP_CostofPlant" +
                    ",DCP_CostofMachineryEquip,BC_BuildingCost,BC_OtherDetails,BC_Area_Operation,BC_RawMaterials,BC_NameofCluster,BC_DistrictName,BC_MajorCrops," +
                    "BL_NoofCollectionCenters,BL_DetailsofCollectCenters,BL_Crops,BL_FarmersCollectionCenter,Fact_collect_center,No_far_benifited,Forward_linkages," +
                    "IFA_Amount,IFA_Name_Insu_Cmp,IFA_Address,IFA_Policy_no,IFA_Certif_Pollu_Dept,IFA_Certif_nonavaiting_subsidy,IFA_Social_Benfit_refer,IFA_Details_Sustainability," +
                    "IFA_Prest_Pos_Land,SBank_Name,SBank_Add,SBank_TechRep,SBank_Sletter,SBank_DPR,PAA_Finacial_yr,PAA_Total_arrivals,PAA_Max_daily_arrivals,PAA_Finacial_yr1," +
                    "PAA_Total_arrivals1,PAA_TotalValue1,AA_SnoFinacial_yr,AA_SnoAnticp_arrivals,AA_SnoValue,AA_SnoMax_daily_arrivals,AA_SnoFinacial_yr1,AA_SnoAnticp_arrivals1" +
                    ",AA_SnoValue1 ,AA_SnoMax_daily_arrivals1 ,PP_Name_Facility,PP_NoAreaCapacity,PP_CostUnit,PP_TotalCost,PP_Name_Facility1,PP_NoAreaCapacity1,PP_CostUnit1," +
                    "PP_TotalCost1,ISF_Name_Facility,ISF_NoAreaandCapacity,ISF_CostUnit,ISF_TotalCost,ISF_Name_Facility1,ISF_NoAreaandCapacity1,ISF_CostUnit1,ISF_TotalCost1,ID_Fac," +
                    "ID_Area,ID_Fac1,ID_Area1,ID_CAssistance,Justfication_forcreating_facility,ListofPlants,Comp_Cost_Quotation,Area_Ope_uihis,Cert_N_Subsidy,List_Dist,List_Taluka," +
                    "List_Village,Reasons_NonPerfomance,Maesuring_FreshGrant,Capacity_Production_Arecuritment,Measures_Protocols,Crops_Varit_Protocols,List_Fact_Actual_Lab,Stok_Reg" +
                    ",QPR_MD,Funds_Received,Source_Mplants,Crops_DFU,Crops_PHC,Bio_Dieases,Bio_Pests,Pathogens_Predators,Source_IntialMaterial,Economy_Proj,Cost_Pathogen," +
                    "Farmers_Accebility,Sub_Not_Rec,Cert_notrec_Source,Social_Benfits,Commit_Org,Det_Sust,Org_P_Rec,Org_Submit,Fin_analysis,SWOT,Imple_Schedule,Subsidy_sot," +
                    "Last_Fin_Year,Last_OB,Last_Income_year,Last_Total,Last_Exp,Last_Closing_Bal,PAA_Comodity,PAA_Metric,PAA_Produce_Far,PAA_Produce_Mer,PAA_Comodity1,PAA_Metric1" +
                    ",PAA_Produce_Far1,PAA_Produce_Mer1,PMD_Comodity,PMD_Metric,PMD_Produce_Far,PMD_Produce_Mer,PMD_Comodity1,PMD_Metric1,PMD_Produce_Far1,PMD_Produce_Mer1,Cont_Prom," +
                    "Cont_State,Cont_Center,Cont_Total,Cont_Add,Cont_Sour_Name,Cont_Sour_Add,Cont_Amt,Rate_Market,Sig_Inc,Sig_Head,Sig_Cont_Fina_Adviser,component_type_code," +
                    "component_code,sub_component_code,crop_item_code,mobile_no,location_address,backward_linkages,COP_Land,cop_land_rept,build_con_cost_duly_cert," +
                    "build_con_cost_duly_cert_rept,SBank_TechRep_rept,SBank_Sletter_rept,SBank_DPR_rept,Insur_fixed_asset_rept,Financial_Analysis_rept,Certi_Pollu_Cont_Depar_rept," +
                    "Certi_regard_Nonavailing_rept,pre_posi_land,rate_mark_prop_any,ID_CAssistance1,appli_print)SELECT appl_reg_no,year_code,Project_cd,Back_Promoters,Location_Project" +
                    ",Fin_Project_name,Funding_Agency,Fin_Est_Cost,Fin_Subsidy,Fin_Total,Freq_M_Ope,Mark_Season,Mark_Regu,Mark_Name,Mark_Add,Mark_road,Const_Type,Cons_Date_Reg" +
                    ",Cons_AuthoPaidup,Cons_Promoter_const,Cons_Attach_proof,Manag_name,Manag_Address,COP_Building,COP_PlantAndMachinery,COP_Contigencies,COP_MislenaousFixedAssets," +
                    "COP_WorkingCaptialMargin,COP_PreOperativeExp,COP_other,COP_total,COP_PromoterShare,COP_BankTermLoan,COP_Subsidy,COP_QuasiEquity,COP_WorkingCaptialMargin1," +
                    "COP_UnsecuredLoan,COP_other1,COP_Total1,DCP_CostofPlant,DCP_CostofMachineryEquip,BC_BuildingCost,BC_OtherDetails,BC_Area_Operation,BC_RawMaterials," +
                    "BC_NameofCluster,BC_DistrictName,BC_MajorCrops,BL_NoofCollectionCenters,BL_DetailsofCollectCenters,BL_Crops,BL_FarmersCollectionCenter,Fact_collect_center,No_far_benifited,Forward_linkages,IFA_Amount,IFA_Name_Insu_Cmp,IFA_Address,IFA_Policy_no,IFA_Certif_Pollu_Dept,IFA_Certif_nonavaiting_subsidy,IFA_Social_Benfit_refer,IFA_Details_Sustainability,IFA_Prest_Pos_Land,SBank_Name,SBank_Add,SBank_TechRep,SBank_Sletter,SBank_DPR,PAA_Finacial_yr,PAA_Total_arrivals,PAA_Max_daily_arrivals,PAA_Finacial_yr1,PAA_Total_arrivals1,PAA_TotalValue1,AA_SnoFinacial_yr,AA_SnoAnticp_arrivals,AA_SnoValue,AA_SnoMax_daily_arrivals,AA_SnoFinacial_yr1,AA_SnoAnticp_arrivals1,AA_SnoValue1 ,AA_SnoMax_daily_arrivals1 ,PP_Name_Facility,PP_NoAreaCapacity,PP_CostUnit,PP_TotalCost,PP_Name_Facility1,PP_NoAreaCapacity1,PP_CostUnit1,PP_TotalCost1,ISF_Name_Facility,ISF_NoAreaandCapacity,ISF_CostUnit,ISF_TotalCost,ISF_Name_Facility1,ISF_NoAreaandCapacity1,ISF_CostUnit1,ISF_TotalCost1,ID_Fac,ID_Area,ID_Fac1,ID_Area1,ID_CAssistance,Justfication_forcreating_facility,ListofPlants,Comp_Cost_Quotation,Area_Ope_uihis,Cert_N_Subsidy,List_Dist,List_Taluka,List_Village,Reasons_NonPerfomance,Maesuring_FreshGrant,Capacity_Production_Arecuritment,Measures_Protocols,Crops_Varit_Protocols,List_Fact_Actual_Lab,Stok_Reg,QPR_MD,Funds_Received,Source_Mplants,Crops_DFU,Crops_PHC,Bio_Dieases,Bio_Pests,Pathogens_Predators,Source_IntialMaterial,Economy_Proj,Cost_Pathogen,Farmers_Accebility,Sub_Not_Rec,Cert_notrec_Source,Social_Benfits,Commit_Org,Det_Sust,Org_P_Rec,Org_Submit,Fin_analysis,SWOT,Imple_Schedule,Subsidy_sot,Last_Fin_Year,Last_OB,Last_Income_year,Last_Total,Last_Exp,Last_Closing_Bal,PAA_Comodity,PAA_Metric,PAA_Produce_Far,PAA_Produce_Mer,PAA_Comodity1,PAA_Metric1,PAA_Produce_Far1,PAA_Produce_Mer1,PMD_Comodity,PMD_Metric,PMD_Produce_Far,PMD_Produce_Mer,PMD_Comodity1,PMD_Metric1,PMD_Produce_Far1,PMD_Produce_Mer1,Cont_Prom,Cont_State,Cont_Center,Cont_Total,Cont_Add,Cont_Sour_Name,Cont_Sour_Add,Cont_Amt,Rate_Market,Sig_Inc,Sig_Head,Sig_Cont_Fina_Adviser,component_type_code,component_code,sub_component_code,crop_item_code,mobile_no,location_address,backward_linkages,COP_Land,cop_land_rept,build_con_cost_duly_cert,build_con_cost_duly_cert_rept,SBank_TechRep_rept,SBank_Sletter_rept,SBank_DPR_rept,Insur_fixed_asset_rept,Financial_Analysis_rept,Certi_Pollu_Cont_Depar_rept,Certi_regard_Nonavailing_rept,pre_posi_land,rate_mark_prop_any,ID_CAssistance1,appli_print FROM UIHis_od_pb WHERE appl_reg_no='" + regno + "'";

                cons.Open();
                SqlCommand cmd = new SqlCommand(sqlstr, cons);
                cmd.ExecuteNonQuery();
                cons.Close();

                return "success";
            }
            catch (Exception)
            {
                cons.Close();
                return "exit";
            }


        }

        private string updatebenpbdata(string regno, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                String sqlstr = "INSERT INTO UIHis_bm_pbhis(state_code,district_code,division_code,mandal_code,panchayat_code,village_code,habitation_code,appl_reg_no,date_appl,project_name,product_name,appl_type,applicant_name,applicant_sirname,so_wo_do_ho,gender,swdh_name,relation_applicant,h_no,street_location,email_id,pin_code,mobile_no,std_code,phone_resi,fax_no,Ration_no,Ellection_no,Aadhaar_no,Profession,income,idproof_code,idproof_details,applicant_age,caste_code,category_code,qualification_code,component_type_code,component_code,sub_component_code,ll_panchayat_code,ll_village_code,ll_habitation_code,pan_card_no,unit_code,Objective,Cost_Project,Subsidy_Project,elgable_subsidy_amt,SWOT,appli_status_bc,appli_status_ac,adh_approval,approved_date,pre_counsel_date,counsel_time,counsel_place,counsel_docs,counsel_status,bank_code,branch_code,branch_ECS_code,account_no,remarks1,remarks2,slec_approval,slec_app_date,slec_remarks,dlec_approval,dlec_app_date ,dlec_remarks,ad_approval,ad_app_date,ad_remarks,ed_approval,ed_app_date,ed_remarks,nlec_approval,nlec_app_date,nlec_remarks,md_approval,md_app_date,md_remarks,agency_code,Loc_name,Loc_relation,Loc_location,Kissan_card_no,IsDeleted,UserName,IPAddress,Date,Time,Year,Location_Project,pb_componetcode,Shop_Act,VAt,Tin_no,Fsa_License,Pcb_License,DBT,Cib,SSi_reg_no,Road_no,eligableamt_status,capcity_proj,tevr_approval,tevr_app_date,tevr_remarks,adh_work_approve,work_status,work_status_dt,year_code) SELECT state_code,district_code,division_code,mandal_code,panchayat_code,village_code,habitation_code,appl_reg_no,date_appl,project_name,product_name,appl_type,applicant_name,applicant_sirname,so_wo_do_ho,gender,swdh_name,relation_applicant,h_no,street_location,email_id,pin_code,mobile_no,std_code,phone_resi,fax_no,Ration_no,Ellection_no,Aadhaar_no,Profession,income,idproof_code,idproof_details,applicant_age,caste_code,category_code,qualification_code,component_type_code,component_code,sub_component_code,ll_panchayat_code,ll_village_code,ll_habitation_code,pan_card_no,unit_code,Objective,Cost_Project,Subsidy_Project,elgable_subsidy_amt,SWOT,appli_status_bc,appli_status_ac,adh_approval,approved_date,pre_counsel_date,counsel_time,counsel_place,counsel_docs,counsel_status,bank_code,branch_code,branch_ECS_code,account_no,remarks1,remarks2,slec_approval,slec_app_date,slec_remarks,dlec_approval,dlec_app_date ,dlec_remarks,ad_approval,ad_app_date,ad_remarks,ed_approval,ed_app_date,ed_remarks,nlec_approval,nlec_app_date,nlec_remarks,md_approval,md_app_date,md_remarks,agency_code,Loc_name,Loc_relation,Loc_location,Kissan_card_no,IsDeleted,UserName,IPAddress,Date,Time,Year,Location_Project,pb_componetcode,Shop_Act,VAt,Tin_no,Fsa_License,Pcb_License,DBT,Cib,SSi_reg_no,Road_no,eligableamt_status,capcity_proj,tevr_approval,tevr_app_date,tevr_remarks,adh_work_approve,work_status,work_status_dt,year_code  FROM UIHis_bm_pb where appl_reg_no='" + regno + "'";
                cons.Open();
                SqlCommand cmd = new SqlCommand(sqlstr, cons);
                cmd.ExecuteNonQuery();
                cons.Close();

                return "success";
            }
            catch (Exception)
            {
                cons.Close();
                return "exit";
            }


        }

        private void deleteschuploaddocs(string no, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                String sqlstr = "delete from pb_uploadschemedocuments where appl_reg_no='" + no + "'";
                cons.Open();
                SqlCommand cmd = new SqlCommand(sqlstr, cons);
                cmd.ExecuteNonQuery();
                cons.Close();
            }
            catch
            {

            }
        }
        private void deletebendoc(string no, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                String sqlstr = "delete from pb_uploaddocs where appl_reg_no='" + no + "'";
                cons.Open();
                SqlCommand cmd = new SqlCommand(sqlstr, cons);
                cmd.ExecuteNonQuery();
                cons.Close();
            }
            catch
            {

            }
        }
        private void deletebenod(string no, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                String sqlstr = "delete from UIHis_od_pb where appl_reg_no='" + no + "'";
                cons.Open();
                SqlCommand cmd = new SqlCommand(sqlstr, cons);
                cmd.ExecuteNonQuery();
                cons.Close();
            }
            catch
            {

            }
        }
        private void deletebenScheme(string no, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                String sqlstr = "delete from pb_schemefilingdetails where appl_reg_no='" + no + "'";
                cons.Open();
                SqlCommand cmd = new SqlCommand(sqlstr, cons);
                cmd.ExecuteNonQuery();
                cons.Close();
            }
            catch
            {

            }
        }
        private void deletepbben(string no, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                String sqlstr = "delete from UIHis_bm_pb where appl_reg_no='" + no + "'";
                cons.Open();
                SqlCommand cmd = new SqlCommand(sqlstr, cons);
                cmd.ExecuteNonQuery();
                cons.Close();
            }
            catch
            {

            }
        }
        private string createtablenpb_photo(string statecd, string distcd, string yearcd, string kon)
        {
            ConnectionOpen(kon);

            string stname;

            //year1 = yearcd.Substring(2, 2);
            //year2 = yearcd.Substring(7, 2);
            //year = year1 + year2;
            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }
            try
            {
                SqlCommand cmd = new SqlCommand("CREATE TABLE [dbo].[" + stname + "_bm" + yearcd + "_npb_photos]([appl_reg_no] [nvarchar](20) NOT NULL primary key,	[photo_id] [varchar](20) NULL,	[photo] [image] NULL,[photo_type] [varchar](20) NULL) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]", cons);
                cons.Open();
                int i = cmd.ExecuteNonQuery();
                cons.Close();
                cmd = new SqlCommand("CREATE TABLE [dbo].[" + stname + "_StageInspec" + yearcd + "_photos]([appl_reg_no] [nvarchar](20) NOT NULL,	[component_type_code] [nvarchar](2) NOT NULL,	[component_code] [nvarchar](2) NOT NULL,	[sub_component_code] [nvarchar](2) NOT NULL,	[crop_item_code] [nvarchar](3) NOT NULL,[stage_code] [nvarchar](3) NOT NULL,[survey_no] [nvarchar](15) NOT NULL,[stage_photo_id] [nvarchar](25) NULL,[stage_photo_name] [nvarchar](25) NULL,[Stage_photo] [image] NULL,constraint pk_StageInspec" + distcd + yearcd + " Primary key (appl_reg_no,component_type_code,component_code,sub_component_code,crop_item_code))", cons);
                cons.Open();

                cmd.ExecuteNonQuery();
                cons.Close();
                return "success";
            }
            catch (Exception)
            {
                return "exist";
                //return stname + "_bm" + year ;
            }
        }
        private string check_createphoto(string regno)
        {
            string yearcd, statecd, distcd, tabename, tabexit;

            yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            statecd = regno.Substring(3, 2);
            distcd = regno.Substring(5, 2);

            int yr1 = Convert.ToInt32(yearcd);
            string yr2 = (yr1 + 1).ToString();
            string year = yr1.ToString() + yr2;

            tabename = tablenamephoto(regno);
            tabexit = checktablephoto(tabename, statecd);
            if (tabexit == "0")
            {
                tabexit = createtablenpb_photo(statecd, distcd, year, statecd);
                if (tabexit == "success")
                    return tabename;
                else
                    return tabename;

            }
            else
            {
                return tabexit;
            }
        }
        private string checktablephoto(string tabname, string kon)
        {
            ConnectionOpen(kon);
            string no = "0";
            SqlCommand cmdben = new SqlCommand(" SELECT * FROM sys.tables WHERE name = '" + tabname + "' AND schema_id = SCHEMA_ID('dbo')", cons);
            cons.Open();
            SqlDataReader dr = cmdben.ExecuteReader();
            while (dr.Read())
            {
                no = dr[0].ToString();
            }
            cons.Close();
            return no;
        }
        private string tablenamesphoto(string regno)
        {

            string stname, year, yearcd, statecd, distcd;

            yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            statecd = regno.Substring(3, 2);
            distcd = regno.Substring(5, 2);

            int yr1 = Convert.ToInt32(yearcd);
            int yr2 = yr1 + 1;

            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }

            year = Convert.ToString(yr1) + Convert.ToString(yr2);

            return stname + "_bm" + year + "_npb_photos";
        }
        private string tablenamephoto(string regno)
        {
            string stname, year;
            string yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            string statecd = regno.Substring(3, 2);
            string distcd = regno.Substring(5, 2);

            int yr1 = Convert.ToInt32(yearcd);
            int yr2 = yr1 + 1;


            if (statecd == "02")
            {
                stname = "UIHis";
            }
            else
            {
                stname = "UIHis";
            }
            year = Convert.ToString(yr1) + Convert.ToString(yr2);

            return stname + "_bm" + year + "_npb_photos";
        }
        private bool IsSingleExtension(string fileName)
        {
            var extensionCount = fileName.Split('.').Length - 1;
            return extensionCount == 1;
        }
        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> UplaodProfilPicture(string regno, string kon, IFormFile picture)
        {
            if (picture != null && picture.Length > 0)
            {
                if (picture.Length > 2000 * 1024) // Check if the file size is more than 200 MB
                {
                    // File size is too large, return a warning
                    return BadRequest("The profile picture exceeds the maximum allowed size.");
                }
                var allowedExtensions = new[] { ".jpg", ".png", ".pdf" };
                var allowedContentTypes = new List<string> { "image/png", "application/pdf", "image/jpeg" };
                var fileExtension = Path.GetExtension(picture.FileName).ToLower();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    return BadRequest("Only JPG, PNG, and PDF files are allowed");
                }
                if (!IsSingleExtension(picture.FileName))
                {
                    return BadRequest("Detecting malicious file");
                }
                if (!allowedContentTypes.Contains(picture.ContentType))
                {
                    return BadRequest("Only content types 'image/png', 'application/pdf', and 'image/jpeg' are allowed.");
                }
                //using (var memoryStream = new MemoryStream())
                //{
                //    await picture.CopyToAsync(memoryStream);
                //    var imageBytes = memoryStream.ToArray();
                //    // Convert the image bytes to base64 string
                //    var base64String = Convert.ToBase64String(imageBytes);
                //    // Save the base64 string to the database
                //    //var person = new Person();
                //    //person.Image = base64String;
                //    Stream fs = picture. ;
                //    binaryreader br = new binaryreader(fs);
                //    byte[] bytes = br.readbytes((int32)fs.length);


                //}
                if (picture != null)
                {
                    if (IsImageValid(picture))
                    {
                        try
                        {


                            var flagphotostaus = "I";
                            var content = picture.ContentType;
                            Stream imgStream = picture.OpenReadStream();
                            int imgLength = (int)imgStream.Length;
                            byte[] imgBinaryData = new byte[imgLength];
                            int bytesRead = imgStream.Read(imgBinaryData, 0, (int)imgLength);

                            bool result = updateImage_insert(regno, imgBinaryData, content, flagphotostaus, kon);
                            //int bdata = imgStream.Read(imgBinaryData, 0, imgLength);

                            // Implement the logic to save the image to the database or file system.
                            // You may need to handle the image data as per your requirements.
                            // For simplicity, I'll assume saving to a file.
                            if (result == true)
                            {
                                return Ok("Profile picture uploaded successfully");
                            }


                        }
                        catch (Exception ex)
                        {
                            return StatusCode(500, "Error uploading profile picture: " + ex.Message);
                        }
                    }
                    else
                    {
                        return BadRequest("Invalid image format or size");
                    }
                }

                return BadRequest("No image selected for upload");


            }
            // No file was provided, return an error
            return BadRequest("No profile picture file was uploaded.");
        }
        private bool IsImageValid(IFormFile file)
        {
            if (file.Length <= 2000 * 1024)
            {
                var allowedMimeTypes = new string[] { "image/jpeg", "application/pdf", "image/png", "image/bmp", "image/pjpeg" };
                return allowedMimeTypes.Contains(file.ContentType);
            }
            return false;
        }

        
        [HttpPost]
        [Route("[action]")]
        public bool updateImage_insert(string regno, byte[] imgBinaryData, string content, string flagphotostaus, string kon)
        {
            bool ok;
            if (content != "")
            {
                ConnectionOpen(kon);
                string result = check_createphoto(regno);
                string tabnames = tablenamesphoto(regno);
                string myQuery = "", myQuery1 = "";
                if (flagphotostaus == "I")
                {
                    myQuery = "insert into [" + tabnames + "] (appl_reg_no,photo_id,photo_type,photo)values(@Regno,@imgID,@imgType,@imgContent)";
                    myQuery1 = "insert into [FileUploadPhoto] (appl_reg_no,file_id,file_type,file_c,year_code,Value)values(@Regno,@imgID,@imgType,@imgContent,@year,@value)";
                }
                else
                {
                    myQuery = "UPDATE [" + tabnames + "] set photo_id=@imgID,photo=@imgContent,photo_type=@imgType where  appl_reg_no=@Regno";
                }
                try
                {
                    using (SqlCommand myCommand = new SqlCommand(myQuery, cons))
                    {

                        string ImageId = regno + "_photo";

                        myCommand.Parameters.AddWithValue("@Regno", regno);
                        myCommand.Parameters.AddWithValue("@imgID", ImageId);
                        myCommand.Parameters.AddWithValue("@imgContent", imgBinaryData);
                        myCommand.Parameters.AddWithValue("@imgType", content);



                        cons.Open();
                        myCommand.ExecuteNonQuery();
                        cons.Close();

                        ok = true;
                    }
                    try
                    {
                        if (kon == "08")
                        {
                            using (SqlCommand myCommand1 = new SqlCommand(myQuery1, cons))
                            {

                                string ImageId = regno + "_photo";

                                myCommand1.Parameters.AddWithValue("@Regno", regno);
                                myCommand1.Parameters.AddWithValue("@imgID", ImageId);
                                myCommand1.Parameters.AddWithValue("@imgContent", imgBinaryData);
                                myCommand1.Parameters.AddWithValue("@imgType", content);
                                myCommand1.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());
                                myCommand1.Parameters.AddWithValue("@value", "");


                                cons.Open();
                                myCommand1.ExecuteNonQuery();
                                cons.Close();

                                ok = true;
                            }
                        }
                    }
                    catch (Exception ex) { }
                }
                catch
                {
                    ok = false;
                }

            }
            else
            {
                ok = false;
            }
            return ok;
        }

        [HttpGet]
        [Route("[action]")]
        private async Task<string[]> getapimfmb(string mbby)
        {
            string ResponseString = "";
            String[] f = new String[11];
            try
            {

               //var request = (HttpWebRequest)WebRequest.Create("http://103.127.140.148:8443/api/EKharid/GetFarmerDetailMBBY?value=" + mbby);
               // request.Accept = "application/json"; //"application/xml";
               // request.Method = "GET";

               // response = (HttpWebResponse)request.GetResponse();


                using HttpClient client = new HttpClient();
                ResponseString = await client.GetStringAsync("http://103.127.140.148:8443/api/EKharid/GetFarmerDetailMBBY?value=" + mbby);


                dynamic k;

                dynamic data = JObject.Parse(ResponseString);
                k = data.Payload.Table;
                f[0] = k[0].NameEng;
                f[1] = k[0].FarmerID;
                f[2] = k[0].PPPID;
                f[3] = k[0].NameHindi;
                f[4] = k[0].MemberId;
                f[5] = k[0].Mobile;
                f[6] = k[0].IFSC;
                f[7] = k[0].Account;
                f[8] = k[0].DistrictName;
                f[9] = k[0].Block;
                f[10] = k[0].Village;

                //  ppp.Text = ResponseString;

                return f;
            }
            catch (WebException ex)
            {

                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    //  ppp.Text = ResponseString;
                    f[0] = ResponseString;
                    return f;
                }
                else
                {
                    ResponseString = "Some error occured: " + ex.Status.ToString();

                    // ppp.Text = ResponseString;
                    f[0] = ResponseString;
                    return f;
                }

            }
        }
       
        [HttpGet]
        [Route("[action]")]
        protected async Task<string[,]> getapimfmb(string mbby, string season)
        {
            string ResponseString = "";
           
            try
            {


                //var request = (HttpWebRequest)WebRequest.Create("http://103.127.140.148:8443/api/EKharid/GetFarmerLandCropDetailMBBY?FarmerId=" + mbby + "&seasonId=" + season);
                //request.Accept = "application/json"; //"application/xml";
                //request.Method = "GET";

                //response = (HttpWebResponse)request.GetResponse();

               

                //ResponseString = new StreamReader(response.GetResponseStream()).ReadToEnd();


                using HttpClient client = new HttpClient();
                ResponseString = await client.GetStringAsync("http://103.127.140.148:8443/api/EKharid/GetFarmerLandCropDetailMBBY?FarmerId=" + mbby + "&seasonId=" + season);


                int cnt = ResponseString.Split('}').Length - 1;
                dynamic k;
                

                dynamic data = JObject.Parse(ResponseString);
                String[,] f = new String[cnt, 27];
                try
                {
                    k = data.Payload.Table;

                    JObject jObj = (JObject)JsonConvert.DeserializeObject(ResponseString);
                    // cnt = jObj.Count;
                    f = new String[cnt, 27];

                    //cnt = k.count;
                    for (int i = 0; i < cnt; i++)
                    {
                        string t = k[i].MemberId;

                        f[i, 2] = k[i].LandCropID;
                        f[i, 3] = k[i].FarmerID;
                        f[i, 4] = k[i].Dis_code;
                        f[i, 5] = k[i].Teh_code;
                        f[i, 6] = k[i].Vil_code;
                        f[i, 7] = k[i].CropName;

                        f[i, 8] = k[i].Category;
                        f[i, 9] = k[i].Khasra;
                        f[i, 10] = k[i].Khewat;
                        f[i, 11] = k[i].Khatoni;
                        f[i, 12] = k[i].Kanal;
                        f[i, 13] = k[i].Marla;
                        f[i, 14] = k[i].SownKanal;
                        f[i, 15] = k[i].SownMarla;

                        f[i, 16] = k[i].SownTime;
                        f[i, 17] = k[i].SownYear;
                        f[i, 18] = k[i].SownCommodityID;
                        f[i, 19] = k[i].VerifiedCommodityID;
                        f[i, 20] = k[i].VerifiedKanal;
                        f[i, 21] = k[i].VerifiedMarla;
                        f[i, 22] = k[i].VerifiedAreaInAcre;
                        f[i, 23] = k[i].RevenueAreaInAcre;

                        f[i, 24] = k[i].SownAreaInAcre;
                        f[i, 25] = k[i].VerifiedDate;
                        f[i, 26] = k[i].EntryDate;
                    }
                }
                catch { }

                return f;
            }
            catch (WebException ex)
            {
                String[,] f = new String[0, 0];
                f[0, 0] = ex.Status.ToString();
                return f;
            }
        }

        [HttpGet]
        [Route("action")]

        protected async Task<string[]> getapiseason()
        {
            string ResponseString = "";
            String[] f = new String[9];
            try
            {

                //var request = (HttpWebRequest)WebRequest.Create("http://103.127.140.148:8443/api/ekharid/getActiveSeasonMBBY");
                //request.Accept = "application/json"; //"application/xml";
                //request.Method = "GET";

                //response = (HttpWebResponse)request.GetResponse();

                //ResponseString = new StreamReader(response.GetResponseStream()).ReadToEnd();



                using HttpClient client = new HttpClient();
                ResponseString = await client.GetStringAsync("http://103.127.140.148:8443/api/ekharid/getActiveSeasonMBBY");

                dynamic k;

                dynamic data = JObject.Parse(ResponseString);
                k = data.Payload.Table;
                f[0] = k[0].SessionID;
                f[1] = k[0].SessionNameEnglish;


                //  ppp.Text = ResponseString;

                return f;
            }
            catch (WebException ex)
            {

                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    //  ppp.Text = ResponseString;
                    f[0] = ResponseString;
                    return f;
                }
                else
                {
                    ResponseString = "Some error occured: " + ex.Status.ToString();

                    // ppp.Text = ResponseString;
                    f[0] = ResponseString;
                    return f;
                }

            }
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<Agency> GetAgencies_comp(string ctype, string comp, string scomp, string kon)
        {
            ConnectionOpen(kon);
            List<Agency> lstagencies = new List<Agency>();
            SqlCommand cmd = new SqlCommand("SELECT distinct agreg_code,nameof_company,component_type_code,component_code,sub_component_code from Agency_registration where component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + scomp + "' and is_enabled='True'", cons);
            //cmd.Parameters.AddWithValue("@dept_code", dept_code);
            //cmd.Parameters.AddWithValue("@scheme_code", scheme_code);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                Agency agency = new Agency();
                agency.agreg_code = dr["agreg_code"].ToString();
                agency.nameof_company = dr["nameof_company"].ToString();
                lstagencies.Add(agency);
            }
            return lstagencies;
        }

        [HttpGet("Hos_Scheme_Scandocs_others_Upload_PL")]
        public IActionResult Hos_Scheme_Scandocs_others_PL(string BenRegNo, string kon)
        {
            try
            {
                string ApplicantName = "";
                List<DynamicControl> controls = null;

                year = samp.getyears(kon);

                //string yearcd = cxt.GetYearCodeByRegno(BenRegNo);
                string yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;
                DataRow[] YearRows = year.Select($"year_code = '{yearcd}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();


               string tabname = cxt.tablename_by_regno(BenRegNo);
                string tabnamesch = cxt.tableSchname_by_regno(BenRegNo);

                DataTable bdt = bdata.getbenidatasch(BenRegNo, tabname, tabnamesch, kon);

                DataTable dt1 = bdata.getackdatacomp(BenRegNo, tabnamesch, yearcd, kon);


                if (bdt.Rows.Count > 0)
                {
                    ApplicantName = bdt.Rows[0]["applicant_name"].ToString();
                    try
                    {
                        string compCd = dt1.Rows[0]["comp"].ToString();
                        controls = cxt.CreateDynamicControlsf(BenRegNo, yearcd, compCd, kon);
                    }
                    catch
                    {

                    }
                }
                else { bdt = bdata.getbenidatasch(BenRegNo, tabname, kon); }

                if (dt1 != null)
                {
                    return Ok(new
                    {
                        applicantname = ApplicantName,
                        Controls = controls,
                        data = StaticFunctions.ConvertDataTableToList(dt1),
                        finYear = finYear
                    });
                }

                return BadRequest(new { Message = "Try again Later" });

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }


        [HttpGet("Hos_Scheme_Scandocs_others_Upload_PLch")]
        public IActionResult Hos_Scheme_Scandocs_others_PLch(string BenRegNo, string kon,string comp)
        {
            try
            {
                string ApplicantName = "";
                List<DynamicControl> controls = null;

                year = samp.getyears(kon);

                //  string yearcd = cxt.GetYearCodeByRegno(BenRegNo);
                string yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;

                DataRow[] YearRows = year.Select($"year_code = '{yearcd}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();


                string tabname = cxt.tablename_by_regno(BenRegNo);
                string tabnamesch = cxt.tableSchname_by_regno(BenRegNo);

                DataTable bdt = bdata.getbenidatasch(BenRegNo, tabname, tabnamesch, kon);

                DataTable dt1 = bdata.getackdatacomp(BenRegNo, tabnamesch, yearcd, kon);


                if (bdt.Rows.Count > 0)
                {
                    ApplicantName = bdt.Rows[0]["applicant_name"].ToString();
                    try
                    {
                        string compCd = comp;
                        controls = cxt.CreateDynamicControlsf(BenRegNo, yearcd, compCd, kon);
                    }
                    catch
                    {

                    }
                }
                else { bdt = bdata.getbenidatasch(BenRegNo, tabname, kon); }

                if (dt1 != null)
                {
                    return Ok(new
                    {
                        applicantname = ApplicantName,
                        Controls = controls,
                        data = StaticFunctions.ConvertDataTableToList(dt1),
                        finYear = finYear
                    });
                }

                return BadRequest(new { Message = "Try again Later" });

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }
        [HttpGet("updateImage_insert_allblock")]
        public IActionResult updateImage_insert_allblock(string regno, string kon, string dcomp,string yearcd)
        {

                ConnectionOpen(kon);
                string tabnamesch = cxt.tableSchname_by_regno(regno);

                string Query = "UPDATE [" + tabnamesch + "] set counsel_status_blk=NULL,objection_check=NULL,counsel_status_dis=NULL, Pre_F_App='Y',Pre_Date=getdate() where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "' and  appl_reg_no=@Regno and year_code=@year";

                try
                {
                    using (SqlCommand myCommand = new SqlCommand(Query, cons))
                    {

                        myCommand.Parameters.AddWithValue("@Regno", regno);
                        myCommand.Parameters.AddWithValue("@year", yearcd);


                    cons.Open();
                        myCommand.ExecuteNonQuery();
                    cons.Close();


                    }
                }
                catch (Exception ex)
                {
                cons.Close();
                }
            return Ok(new
            {
                applicantname = regno
             
            });

        }



        [HttpPost("Hos_Scheme_Scandocs_others_Upload_uploadAllDocuments")]
        public async Task<IActionResult> Hos_Scheme_Scandocs_others_Upload_uploadAllDocuments([FromForm] List<IFormFile> files, [FromForm] List<string> fileIds, [FromForm] string regno, [FromForm] string statecd, [FromForm] string dcomp, [FromForm] string kon)
        
        {
            const long MaxFileSize1 = 2000000; // 2 MB
            const long MaxFileSize2 = 500000;  // 500 KB

            // Validate that the number of files matches the number of IDs
            if (files.Count != fileIds.Count)
            {
                return BadRequest(new { Message = "The number of files and IDs must match." });
            }

            string message = "";
            string yearcd = cxt.GetYearCodeByRegno(regno);

            for (int i = 0; i < files.Count; i++)
            {
                var file = files[i];
                var fileId = fileIds[i]; // Get the corresponding file ID

                if (file.Length > 0)
                {
                    // Check file size based on certain criteria
                    long maxSize = fileId == "" ? MaxFileSize1 : MaxFileSize2;

                    if (file.Length <= maxSize)
                    {
                        using var memoryStream = new MemoryStream();
                        await file.CopyToAsync(memoryStream);
                        byte[] imgBinaryData = memoryStream.ToArray();

                        string imgContentType = file.ContentType;

                        bool result = cxt.updateImage_insert_all(statecd, regno, imgBinaryData, imgContentType, kon, fileId, yearcd, dcomp, "");

                        if (!result)
                        {
                            
                             result = cxt.updateImage_insert_all_f(statecd, regno, imgBinaryData, imgContentType, kon, fileId, yearcd, dcomp, "");

                            message += $"{file.FileName}: Upload failed.\n";
                        }
                    }
                    else
                    {
                        message += $"{file.FileName}: Upload images should be less than or equal to {(maxSize / 1000)} KB.\n";
                    }
                }
            }

            if (string.IsNullOrEmpty(message))
            {
                return Ok(new { Message = "Files uploaded successfully." });
            }
            else
            {
                return BadRequest(new { Message = message });
            }
        }

        [HttpGet("GetDocBytes")]
        public IActionResult GetDocbytes(string benRegNo, string selectedYear, string fileName, string dcomp, string kon)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(fileName))
                    return BadRequest(new { Message = "Please Select File" });

               string tabname = fileName.Trim();


                DataTable dts = samp.GetFiles_all_sch(benRegNo, tabname, dcomp.Substring(0, 2), dcomp.Substring(2, 2), dcomp.Substring(4, 2), dcomp.Substring(6, 2), kon, selectedYear);
                if (dts == null)
                {
                    dts = samp.GetFiles_all(benRegNo, tabname, kon, selectedYear);
                }
                try
                {
                    if (dts.Rows.Count == 0)
                    {
                        dts = samp.GetFiles_all(benRegNo, tabname, kon, selectedYear);
                    }
                }
                catch { }


                if (dts != null)
                {

                    if (dts.Rows.Count != 0)
                    {
                        string strExtenstion = dts.Rows[0]["file_type"].ToString();
                        byte[] fileBytes = dts.Rows[0]["file_c"] as byte[];

                        if (fileBytes != null)
                        {
                            // Determine the Content Type
                            string contentType = strExtenstion;

                            var memoryStream = new MemoryStream(fileBytes);

                            // Return a FileStreamResult to stream the file
                            return new FileStreamResult(memoryStream, contentType)
                            {
                                FileDownloadName = "downloaded_file" + strExtenstion
                            };
                        }

                    }
                }
                return BadRequest(new { Message = "Something Went Wrong" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal error occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_Scheme_Scandocs_others_Upload_getschdetails")]
        public IActionResult Hos_Scheme_Scandocs_others_getschdetails(string BenRegNo, string dcomp, string kon)
        {
            try
            {
                //   string yearcd = cxt.GetYearCodeByRegno(BenRegNo);
                string yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;
                List<DynamicControl> controls = cxt.CreateDynamicControlsForUploadDocs(BenRegNo, yearcd, dcomp, kon);


                if (controls != null && controls.Count > 0)
                {
                    return Ok(new { Controls = controls });
                }

                return BadRequest(new { Message = "Try again Later" });

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("AddBenLanddetailsWithPhoto")]
        public ActionResult<string> AddBenLanddetailsWithPhoto(string kon, [FromForm] BenLandDetailsDto model)
        {
            ConnectionOpen(kon);
            cons.Open();

            byte[]? photoBytes = null;
            if (model.Nomiee_image != null && model.Nomiee_image.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    model.Nomiee_image.CopyTo(ms);
                    photoBytes = ms.ToArray();
                }
            }

            SqlDataAdapter npda = new SqlDataAdapter("SELECT * FROM Ben_Landdetails", cons);
            ds = new DataSet();
            npda.Fill(ds, "benlanddet");

            var rec = ds.Tables["benlanddet"].NewRow();

            rec["appl_reg_no"] = model.appl_reg_no;
            rec["Name"] = model.Name;
            rec["ll_state_code"] = model.ll_state_code;
            rec["ll_district_code"] = model.ll_district_code;
            rec["ll_mandal_code"] = model.ll_mandal_code;
            rec["ll_panchayat_code"] = model.ll_panchayat_code;
            rec["ll_village_code"] = model.ll_village_code;
            rec["survey_no"] = model.survey_no;
            rec["land_extent"] = model.land_extent;
            rec["khata_no"] = model.khata_no;
            rec["CoApplicant"] = model.CoApplicant;
            rec["CoApplicant1"] = model.CoApplicant1;
            rec["CoApplicant2"] = model.CoApplicant2;
            rec["Nomiee_Account"] = model.Nomiee_Account;
            rec["Nomiee_Bank"] = model.Nomiee_Bank;
            rec["Nomiee_Branch"] = model.Nomiee_Branch;
            rec["Nomiee_Ifsc"] = model.Nomiee_Ifsc;
            rec["nomiee_image"] = photoBytes ?? (object)DBNull.Value;

            ds.Tables["benlanddet"].Rows.Add(rec);

            SqlCommandBuilder cmdbldr = new SqlCommandBuilder(npda);
            npda.Update(ds, "benlanddet");

            cons.Close();

            return Ok($"{model.appl_reg_no} Details Linked with this Beneficiary");
        }

        [HttpPost]
        [Route("[action]")]

        public IActionResult InsertAgency(string kon, AgencyMaster agency)
        {
            ConnectionOpen(kon);
            cons.Open();

            // STEP 1: Generate new agency_code like AG001, AG002, etc.
            string agencyCode = GenerateNewAgencyCode(kon);

            string query = @"INSERT INTO agency_master
      (state_code, agency_code, agency_name, street_loc, contact_person, cp_desig, mobile_no, phone_no, std_code,
       email_id, IsDeleted, IpAddress, Date, Time)
       VALUES
      (@StateCode, @AgencyCode, @AgencyName, @StreetLoc, @ContactPerson, @CpDesig, @MobileNo, @PhoneNo, @StdCode,
       @EmailId, @IsDeleted, @IpAddress, @Date, @Time)";

            using (SqlCommand cmd = new SqlCommand(query, cons))
            {
                cmd.Parameters.AddWithValue("@StateCode", agency.StateCode);
                cmd.Parameters.AddWithValue("@AgencyCode", agencyCode);
                cmd.Parameters.AddWithValue("@AgencyName", agency.AgencyName);
                cmd.Parameters.AddWithValue("@StreetLoc", agency.StreetLoc);
                cmd.Parameters.AddWithValue("@ContactPerson", agency.ContactPerson);
                cmd.Parameters.AddWithValue("@CpDesig", agency.CpDesig);
                cmd.Parameters.AddWithValue("@MobileNo", agency.MobileNo);
                cmd.Parameters.AddWithValue("@PhoneNo", agency.PhoneNo);
                cmd.Parameters.AddWithValue("@StdCode", agency.StdCode);
                cmd.Parameters.AddWithValue("@EmailId", agency.EmailId);
                cmd.Parameters.AddWithValue("@IsDeleted", "false");
                // cmd.Parameters.AddWithValue("@UserName", agency.UserName);
                cmd.Parameters.AddWithValue("@IpAddress", agency.Ipaddress);
                cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToShortDateString());
                cmd.Parameters.AddWithValue("@Time", DateTime.Now.ToShortTimeString());

                try
                {
                    cmd.ExecuteNonQuery();
                    return Ok($"Agency Registered successfully.Agency Registration Code: {agencyCode}");
                }
                catch (Exception ex)
                {
                    return StatusCode(500, $"Error inserting agency: {ex.Message}");
                }
            }
        }

        private string GenerateNewAgencyCode(string kon)
        {
            string newCode = "01"; // default starting value
            string query = "SELECT TOP 1 agency_code FROM agency_master WHERE state_code = @StateCode ORDER BY agency_code DESC";

            using (SqlCommand cmd = new SqlCommand(query, cons))
            {
                cmd.Parameters.AddWithValue("@StateCode", kon);
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    string lastCode = result.ToString();

                    // Handle both formats - if existing codes have "AG" prefix or are just numbers
                    string numberPart = lastCode.StartsWith("AG") ? lastCode.Substring(2) : lastCode;

                    if (int.TryParse(numberPart, out int num))
                    {
                        num++;
                        newCode = num.ToString("D2"); // D2 ensures 2 digits with leading zero
                    }
                }
            }

            return newCode;
        }


        [HttpGet]
        [Route("[action]")]
        public IEnumerable<AgencyType> GetAgencyTypes(string kon)
        {
            ConnectionOpen(kon);
            List<AgencyType> lstagencyTypes = new List<AgencyType>();
            SqlCommand cmd = new SqlCommand("select * From tbl_agency_type_master", cons);
            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                AgencyType agencyTypes = new AgencyType();
                agencyTypes.agency_type_code = dr["agency_type_code"].ToString();
                agencyTypes.agency_type_name = dr["agency_type_name"].ToString();
                lstagencyTypes.Add(agencyTypes);
            }
            return lstagencyTypes;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<pbComponent> GetPBComponentProjectType(string dept_code, string scheme_code, string Yearcode, string kon)
        {
            List<pbComponent> componentList = new List<pbComponent>();

            // Open connection using your custom method
            ConnectionOpen(kon);

            string query = "SELECT pbcomponent_code, pbcomponent_name " +
                           "FROM pbcomponent_master " +
                           "WHERE dept_code = @DeptCode AND scheme_code = @SchemeCode AND year_code = @YearCode";

            using (SqlCommand cmd = new SqlCommand(query, cons))
            {
                cmd.Parameters.AddWithValue("@DeptCode", dept_code);
                cmd.Parameters.AddWithValue("@SchemeCode", scheme_code);
                cmd.Parameters.AddWithValue("@YearCode", Yearcode);

                if (cons.State != ConnectionState.Open)
                    cons.Open();

                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        componentList.Add(new pbComponent
                        {
                            pbcomponent_code = dr["pbcomponent_code"].ToString(),
                            pbcomponent_name = dr["pbcomponent_name"].ToString()
                        });
                    }
                }

                cons.Close();
            }

            return componentList;
        }
        [HttpGet]
        [Route("[action]")]
        public IEnumerable<AddScheme_PB> GetPB_schemedetails(string kon, string appl_reg_no, string year_code)
        {
            ConnectionOpen(kon);
            List<AddScheme_PB> result = new List<AddScheme_PB>();

            string query = @"
        SELECT
            sch.appl_reg_no, sch.project_name, sch.scheme_code, sch.component_type_code,
            sch.component_code, sch.sub_component_code, sch.crop_item_code, sch.pb_componetcode,
            sch.product_name, sch.survey_no, sch.land_area, sch.land_type, sch.Objective,
            sch.Cost_Project, sch.Subsidy_Project, sch.SWOT, sch.ll_state_code, sch.ll_district_code,
            sch.ll_mandal_code, sch.ll_panchayat_code, sch.ll_village_code, sch.year_code,
            sch.Location_Project, sch.department_code, sch.khatha_no,
            c.component_type_name, c.component_name, c.sub_component_name, c.crop_item_name
        FROM pb_schemefilingdetails AS sch
        INNER JOIN crop_Subsidy AS c
            ON sch.component_type_code = c.component_type_code
            AND sch.component_code = c.component_code
            AND sch.sub_component_code = c.sub_component_code
            AND sch.crop_item_code = c.crop_item_code
            AND sch.year_code = c.year_code
        WHERE sch.appl_reg_no = @appl_reg_no AND sch.year_code = @year_code";

            SqlCommand cmd = new SqlCommand(query, cons);
            cmd.Parameters.AddWithValue("@appl_reg_no", appl_reg_no);
            cmd.Parameters.AddWithValue("@year_code", year_code);

            cons.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                var scheme = new AddScheme_PB
                {
                    appl_reg_no = dr["appl_reg_no"]?.ToString(),
                    project_name = dr["project_name"]?.ToString(),
                    scheme_code = dr["scheme_code"]?.ToString(),
                    component_type_code = dr["component_type_code"]?.ToString(),
                    component_code = dr["component_code"]?.ToString(),
                    sub_component_code = dr["sub_component_code"]?.ToString(),
                    crop_item_code = dr["crop_item_code"]?.ToString(),
                    pb_componetcode = dr["pb_componetcode"]?.ToString(),
                    product_name = dr["product_name"]?.ToString(),
                    survey_no = dr["survey_no"]?.ToString(),
                    land_area = dr["land_area"]?.ToString(),
                    land_type = dr["land_type"]?.ToString(),
                    Objective = dr["Objective"]?.ToString(),
                    Cost_Project = dr["Cost_Project"]?.ToString(),
                    Subsidy_Project = dr["Subsidy_Project"]?.ToString(),
                    SWOT = dr["SWOT"]?.ToString(),
                    ll_state_code = dr["ll_state_code"]?.ToString(),
                    ll_district_code = dr["ll_district_code"]?.ToString(),
                    ll_mandal_code = dr["ll_mandal_code"]?.ToString(),
                    ll_panchayat_code = dr["ll_panchayat_code"]?.ToString(),
                    ll_village_code = dr["ll_village_code"]?.ToString(),
                    year_code = dr["year_code"]?.ToString(),
                    Location_Project = dr["Location_Project"]?.ToString(),
                    department_code = dr["department_code"]?.ToString(),
                    khatha_no = dr["khatha_no"]?.ToString(),

                    // Joined names from crop_Subsidy
                    component_type_name = dr["component_type_name"]?.ToString(),
                    component_name = dr["component_name"]?.ToString(),
                    sub_component_name = dr["sub_component_name"]?.ToString(),
                    crop_item_name = dr["crop_item_name"]?.ToString()
                };

                result.Add(scheme);
            }

            cons.Close();
            return result;
        }

        [HttpPost]
        [Route("[action]")]
        public ActionResult<string> AddPB_schemedetails(AddScheme_PB obj, string kon)
        {
            if (string.IsNullOrEmpty(obj.appl_reg_no) || string.IsNullOrEmpty(obj.project_name) ||
              string.IsNullOrEmpty(obj.product_name) || string.IsNullOrEmpty(obj.scheme_code) ||
              string.IsNullOrEmpty(obj.component_type_code) || string.IsNullOrEmpty(obj.component_code) ||
              string.IsNullOrEmpty(obj.sub_component_code) || string.IsNullOrEmpty(obj.crop_item_code) ||
              string.IsNullOrEmpty(obj.Objective) || string.IsNullOrEmpty(obj.Cost_Project) ||
              string.IsNullOrEmpty(obj.Subsidy_Project) || string.IsNullOrEmpty(obj.survey_no) ||
              string.IsNullOrEmpty(obj.SWOT) || string.IsNullOrEmpty(obj.land_area) ||
              string.IsNullOrEmpty(obj.ll_state_code) || string.IsNullOrEmpty(obj.ll_district_code) ||
              string.IsNullOrEmpty(obj.ll_panchayat_code) || string.IsNullOrEmpty(obj.ll_village_code) ||
              string.IsNullOrEmpty(obj.year_code) || string.IsNullOrEmpty(obj.pb_componetcode) ||
              string.IsNullOrEmpty(obj.department_code) ||
              string.IsNullOrEmpty(kon)
              )
            {
                return BadRequest("Data is Empty");
            }

            if (!Regex.IsMatch(obj.appl_reg_no, alphnumeric) || !Regex.IsMatch(obj.year_code, numberpattern) ||
                !Regex.IsMatch(obj.department_code, numberpattern) || !Regex.IsMatch(obj.scheme_code, numberpattern) ||
                !Regex.IsMatch(obj.sub_component_code, numberpattern) || !Regex.IsMatch(obj.component_code, numberpattern) ||
                !Regex.IsMatch(obj.component_type_code, numberpattern) || !Regex.IsMatch(obj.crop_item_code, alphnumeric) ||
                !Regex.IsMatch(obj.pb_componetcode, numberpattern) ||
                !Regex.IsMatch(obj.Cost_Project, numberpattern) || !Regex.IsMatch(obj.survey_no, specialcharspattern) ||
                !Regex.IsMatch(obj.product_name, specialcharspattern) || !Regex.IsMatch(obj.land_area, specialcharspattern) ||
                !Regex.IsMatch(obj.ll_state_code, numberpattern) || !Regex.IsMatch(obj.ll_district_code, numberpattern) ||
                !Regex.IsMatch(obj.ll_panchayat_code, numberpattern) || !Regex.IsMatch(obj.ll_village_code, numberpattern) ||
                !Regex.IsMatch(obj.Objective, charactersPattern) || !Regex.IsMatch(obj.SWOT, numberpattern) ||
                !Regex.IsMatch(obj.Subsidy_Project, numberpattern) || !Regex.IsMatch(obj.project_name, specialcharspattern) ||
                !Regex.IsMatch(kon, numberpattern)
                )
            {
                return BadRequest("Data is Invalid");
            }
            try
            {
                ConnectionOpen(kon);
                string update = "", insert = "";
                int retval = 0;
                insert = "insert into pb_schemefilingdetails (appl_reg_no ,project_name,scheme_code,component_type_code,component_code,sub_component_code," +
                    "crop_item_code,pb_componetcode ,bankloan_status ,product_name ,survey_no,land_area , land_type  " +
                    ",Objective   ,Cost_Project ,Subsidy_Project  ,SWOT  ,ll_state_code ,ll_district_code ,ll_mandal_code  ,ll_panchayat_code ,ll_village_code ,year_code ,Location_Project" +
                    " ,Date  ,Time,department_code,khatha_no,loan_bank_code,loan_branch_code,loan_branch_ecs_code,loan_account_no) values (@appl_reg_no ,@project_name,@scheme_code,@component_type_code,@component_code,@sub_component_code" +
                    ",@crop_item_code,@pb_componetcode,@bankloan_status ,@product_name ,@survey_no,@land_area , @land_type" +
                    " ,@Objective   ,@Cost_Project ,@Subsidy_Project  ,@SWOT  ,@ll_state_code ,@ll_district_code ,@ll_mandal_code  ,@ll_panchayat_code ,@ll_village_code ,@year_code ,@Location_Project  " +
                    ",convert(date,Getdate(),103)  ,CONVERT(VARCHAR(8),GETDATE(),108),@department_code,@khatha_no, @loan_bank_code, @loan_branch_code, @loan_branch_ecs_code, @loan_account_no)";
                using (SqlCommand sqlpara = new SqlCommand(insert, cons))
                {
                    DateTime date = DateTime.Now;
                    sqlpara.Parameters.AddWithValue("@appl_reg_no", obj.appl_reg_no);
                    sqlpara.Parameters.AddWithValue("@project_name", obj.project_name);
                    sqlpara.Parameters.AddWithValue("@component_type_code", obj.component_type_code);
                    sqlpara.Parameters.AddWithValue("@component_code", obj.component_code);
                    sqlpara.Parameters.AddWithValue("@sub_component_code", obj.sub_component_code);
                    sqlpara.Parameters.AddWithValue("@crop_item_code", obj.crop_item_code);
                    sqlpara.Parameters.AddWithValue("@bankloan_status", obj.bankloan_status);
                    sqlpara.Parameters.AddWithValue("@product_name", obj.product_name);
                    sqlpara.Parameters.AddWithValue("@survey_no", obj.survey_no);
                    sqlpara.Parameters.AddWithValue("@land_area", obj.land_area);
                    sqlpara.Parameters.AddWithValue("@land_type", obj.land_type);
                    sqlpara.Parameters.AddWithValue("@Objective", obj.Objective);
                    sqlpara.Parameters.AddWithValue("@Cost_Project", obj.Cost_Project);
                    sqlpara.Parameters.AddWithValue("@Subsidy_Project", obj.Subsidy_Project);
                    sqlpara.Parameters.AddWithValue("@SWOT", obj.SWOT);
                    sqlpara.Parameters.AddWithValue("@ll_state_code", obj.ll_state_code);
                    sqlpara.Parameters.AddWithValue("@ll_district_code", obj.ll_district_code);
                    sqlpara.Parameters.AddWithValue("@ll_mandal_code", obj.ll_mandal_code);
                    sqlpara.Parameters.AddWithValue("@ll_panchayat_code", obj.ll_panchayat_code);
                    sqlpara.Parameters.AddWithValue("@ll_village_code", obj.ll_mandal_code);
                    //sqlpara.Parameters.AddWithValue("@UserName", obj.UserName);
                    //sqlpara.Parameters.AddWithValue("@IPAddress", obj.IPAddress);
                    sqlpara.Parameters.AddWithValue("@year_code", obj.year_code);
                    sqlpara.Parameters.AddWithValue("@Location_Project", obj.Location_Project);
                    sqlpara.Parameters.AddWithValue("@pb_componetcode", obj.pb_componetcode);
                    sqlpara.Parameters.AddWithValue("@scheme_code", obj.scheme_code);
                    sqlpara.Parameters.AddWithValue("@department_code", obj.department_code);
                    sqlpara.Parameters.AddWithValue("@khatha_no", obj.khatha_no);
                    sqlpara.Parameters.AddWithValue("@loan_bank_code", obj.loan_bank_code);
                    sqlpara.Parameters.AddWithValue("@loan_branch_code", obj.loan_branch_code);
                    sqlpara.Parameters.AddWithValue("@loan_branch_ecs_code", obj.loan_branch_ecs_code);
                    sqlpara.Parameters.AddWithValue("@loan_account_no", obj.loan_account_no);

                    cons.Open();
                    int result = sqlpara.ExecuteNonQuery();
                    cons.Close();

                    if (result > 0)
                    {
                        return Ok("✅ Scheme Details Submitted Successfully.");
                    }
                    else
                    {
                        return StatusCode(500, "❌ Failed to insert scheme details.");
                    }
                }
            }
            catch (Exception ex)
            {
                cons.Close();
                return StatusCode(500, $"❌ Internal Error: {ex.Message}");
            }
        }


        [HttpPost]
        [Route("[action]")]
        public async Task<IActionResult> UploadObjective([FromForm] FileUploadModel model, IFormFile file)
        {
            return await SaveFileToTable(model, file, "UIHis_PBSch_ProjObj_Upload", model.kon);
        }
        [HttpPost]
        [Route("[action]")]

        public async Task<IActionResult> UploadBankLoanApproval([FromForm] FileUploadModel model, IFormFile file)
        {
            return await SaveFileToTable(model, file, "UIHis_PBSch_LoanForm_Upload", model.kon);
        }

        [HttpPost]
        [Route("[action]")]

        public async Task<IActionResult> UploadApplicationForm([FromForm] FileUploadModel model, IFormFile file)
        {
            return await SaveFileToTable(model, file, "UIHis_PbSch_ApplForm_Upload", model.kon);
        }


        private async Task<IActionResult> SaveFileToTable(FileUploadModel model, IFormFile file, string tableName, string kon)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            try
            {
                ConnectionOpen(kon); // Ensure this sets up 'cons' with the correct string

                using (var ms = new MemoryStream())
                {
                    await file.CopyToAsync(ms);
                    byte[] fileBytes = ms.ToArray();

                    using (SqlCommand cmd = new SqlCommand($@"
        INSERT INTO {tableName}
        (appl_reg_no, component_type_code, component_code, sub_component_code,
         crop_item_code, file_id, file_c, file_type, year_code, [date], [Value], date_u)
        VALUES
        (@appl_reg_no, @component_type_code, @component_code, @sub_component_code,
         @crop_item_code, @file_id, @file_c, @file_type, @year_code, @date, @Value, @date_u)", cons))
                    {
                        cmd.Parameters.AddWithValue("@appl_reg_no", model.appl_reg_no);
                        cmd.Parameters.AddWithValue("@component_type_code", model.component_type_code);
                        cmd.Parameters.AddWithValue("@component_code", model.component_code);
                        cmd.Parameters.AddWithValue("@sub_component_code", model.sub_component_code);
                        cmd.Parameters.AddWithValue("@crop_item_code", model.crop_item_code);
                        cmd.Parameters.AddWithValue("@file_id", model.file_id ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@file_c", fileBytes);
                        cmd.Parameters.AddWithValue("@file_type", file.ContentType ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@year_code", model.year_code ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@date", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Value", model.Value ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@date_u", DateTime.Now);


                        cons.Open();                    // ✅ OPEN THE CONNECTION HERE
                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                return Ok("✅ File inserted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "❌ Error: " + ex.Message);
            }
            finally
            {
                cons.Close();
            }
        }



        [HttpPost]
        [Route("[action]")]
        public IActionResult UpdateImageInsert([FromBody] PhotoUploadModel model)
        {
            if (string.IsNullOrEmpty(model.Content) || string.IsNullOrEmpty(model.ImgBinaryData))
                return BadRequest("Image data or content is missing.");

            try
            {
                ConnectionOpen(model.Kon);

                byte[] binaryData = Convert.FromBase64String(model.ImgBinaryData);

                string myQuery = "INSERT INTO [FileUploadPhoto] (appl_reg_no, file_id, file_type, file_c, year_code, Value) " +
                                 "VALUES (@Regno, @imgID, @imgType, @imgContent, @year, @value)";

                using (SqlCommand myCommand = new SqlCommand(myQuery, cons))
                {
                    string ImageId = model.Regno + "_photo";
                    string yearCode = !string.IsNullOrEmpty(model.Regno) && model.Regno.Length > 2
                        ? (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString()
                        : DateTime.Now.ToString("yy");

                    myCommand.Parameters.AddWithValue("@Regno", model.Regno);
                    myCommand.Parameters.AddWithValue("@imgID", ImageId);
                    myCommand.Parameters.AddWithValue("@imgType", model.Content);
                    myCommand.Parameters.AddWithValue("@imgContent", binaryData);
                    myCommand.Parameters.AddWithValue("@year", yearCode);
                    myCommand.Parameters.AddWithValue("@value", model.Flagphotostaus ?? "");

                    cons.Open();
                    int rowsAffected = myCommand.ExecuteNonQuery();
                    cons.Close();

                    return Ok(rowsAffected > 0);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Photo upload failed: {ex.Message}");
            }
        }


        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1> GetExistingApplications(string kon, string applicantName, string swdhName)
        {
            var existingApplications = new List<FarmerRegistration1>();

            ConnectionOpen(kon);
            cons.Open();
            string query = "";

           // if (swdhName!= "")
           // {
           //     //if (ddlconc.SelectedValue == "0")
           //     //{
           //     //    query += "SCH.swdh_name like '%" + txtbenfathername.Text + "%' and ";
           //     //}
           //     //else
           //     //{
           //         query += "SCH.swdh_name = '" + swdhName + "' and ";
           //     //}
           // }
           //if (applicantName != "")
           // {
           //     //if (ddlconc.SelectedValue == "0")
           //     //{
           //     //    query += "SCH.applicant_name like '%" + txt_name.Text + "%' and ";
           //     //}
           //     //else
           //     //{
           //         query += "SCH.applicant_name = '" + applicantName + "' and ";
           //     //}

           // }

            using (SqlCommand cmd = new SqlCommand($"SELECT * FROM UIHis_bm2526 WHERE applicant_name = @applicant_name AND swdh_name = @swdh_name", cons))
            {
                cmd.Parameters.AddWithValue("@applicant_name", applicantName);
                cmd.Parameters.AddWithValue("@swdh_name", swdhName);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        FarmerRegistration1 farmer = new FarmerRegistration1();
                        farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                        farmer.applicant_name = reader["applicant_name"].ToString();
                        farmer.swdh_name = reader["swdh_name"].ToString();
                        farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                        farmer.ll_state_code = reader["ll_state_code"].ToString();
                        farmer.ll_district_code = reader["ll_district_code"].ToString();
                        farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                        farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                        farmer.ll_village_code = reader["ll_village_code"].ToString();

                        existingApplications.Add(farmer);

                    }

                }
            }
            return existingApplications;
        }


        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportData(string kon, [FromBody] FarmerFormModel form)
        {
            var results = "";

           string query = "",qjoin="";
            
           string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District!="")
            {
                query += "ben.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block!="")
            {
                query += "ben.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category!= "")
            {
                query += "ben.category_code='" +form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "ben.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "ben.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "ben.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "ben.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "ben.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "ben.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "ben.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }

          
            if (form.DistrictOfficer != "")
            {
                query += "SCH.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;
              
                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "SCH.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }

         
            if (form.SubScheme != "" )
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "' or scheme_code in ('01','07'))) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "" )
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "ben.bank_code='" + form.Bank + "' and ";

            }

  



            string year = form.Year + (Convert.ToInt32(form.Year)+1).ToString();
          DataTable  dt = blog.getbennpbdatacywsfaAll(kon, form.District, query,qjoin, year, kon);

            string json = JsonConvert.SerializeObject(dt);

            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

           // return Ok(results);

        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<AddDistrictmaster> GetDistrictmasters(string kon, string statecd)
        {

            var inputs = new Dictionary<string, string>();
            inputs.Add("kon", kon);
            inputs.Add("statecd", statecd);



            //var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    // Return a bad request response or handle the validation error accordingly
            //    return (IEnumerable<AddDistrictmaster>)BadRequest("Invalid registration inputs");
            //}


            ConnectionOpen(kon);

            List<AddDistrictmaster> lstdistricts = new List<AddDistrictmaster>();


            {
                SqlCommand command = new SqlCommand("Select * From district_master where state_code= '" + statecd + "'", cons);

                SqlDataAdapter da = new SqlDataAdapter();
                DataSet ds = new DataSet();

                cons.Open();
                SqlDataReader rdr = command.ExecuteReader();

                while (rdr.Read())
                {

                    AddDistrictmaster district = new AddDistrictmaster();
                    district.state_code = rdr["state_code"].ToString();
                    district.district_code = rdr["district_code"].ToString();
                    district.district_name = rdr["district_name"].ToString();
                    district.district_name_ll = rdr["district_name_ll"].ToString();


                    lstdistricts.Add(district);
                }
                cons.Close();
            }

            return lstdistricts;
        }



        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportDataSenority(string kon, [FromBody] FarmerFormModel form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District != "")
            {
                query += "bm.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "bm.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "bm.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "bm.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "bm.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "bm.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "bm.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "bm.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "bm.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "bm.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }

            //if (chkdrip.Checked == true)
            //{
            //    query += "SCH.drip_irrigation='1' and  ";
            //    queryS += "drip irrigation- Yes";
            //}

            if (form.DistrictOfficer != "")
            {
                query += "bm.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "bm.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }

            //if (form.Scheme != "")
            //{
            //    if (form.Scheme == "1")
            //    {
            //        query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07','05','08','09','10')) and ";
            //    }
            //    if (form.Scheme == "2")
            //    {
            //        query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('31')) and ";
            //    }
            //    if (form.Scheme == "3")
            //    {
            //        query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('32')) and ";
            //    }
            //    if (form.Scheme == "4")
            //    {
            //        query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('33')) and ";
            //    }

            //}

            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "' or scheme_code in ('01','07'))) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "ben.bank_code='" + form.Bank + "' and ";

            }

            try
            {
                query = query.Substring(0, query.Length - 4);
            }
            catch
            {
            }

            string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();

      
                DataTable dt = blog.getbennpbdatacywsfaAllSenority(kon, form.District, query, qjoin, year, kon);

            string json = JsonConvert.SerializeObject(dt);

            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }


        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyears(string kon, string aadhaar, string mfmb, string dcomp)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            string matchstring = "";

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);


                    if (yr1 == 24 || yr1 == 25)
                    {

                        //string resend = "Select land_eligibility from subsidy_master_ap10 where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "'and year_code='" + (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString() + "'";
                        //DataTable resenddt = file.getdataany(resend, kon);

                        using (SqlCommand cmd = new SqlCommand(
        $"SELECT distinct bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,sch.year_code,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp,ws.land_area_sanctioned,sch.land_area_own,sch.land_area,s.scheme_name,land_eligibility,sch.survey_no,sch.unit_code FROM UIHis_bm" + years + @" as bm Inner Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Inner Join Scheme_master as s on s.scheme_code=sch.scheme_code Inner Join Subsidy_master_ap10 as sb on sb.component_type_code=sch.component_type_code and sb.component_code=sch.component_code and sb.sub_component_code=sch.sub_component_code and sb.crop_item_code=sch.crop_item_code and sb.year_code=@year Inner Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code=@year
     WHERE (bm.aadhaar_no LIKE @aadhaar_no 
     or bm.uniqueid2 LIKE @uniqueid2) order by bm.appl_reg_no,sch.year_code", cons))
                        {
                            try
                            {

                                cmd.Parameters.AddWithValue("@aadhaar_no", "%" + aadhaar + "%");
                                cmd.Parameters.AddWithValue("@uniqueid2", "%" + mfmb + "%");

                                cmd.Parameters.AddWithValue("@ctype", dcomp.Substring(0, 2));
                                cmd.Parameters.AddWithValue("@comp", dcomp.Substring(2, 2));
                                cmd.Parameters.AddWithValue("@scomp", dcomp.Substring(4, 2));
                                cmd.Parameters.AddWithValue("@citem", dcomp.Substring(6, 2));
                                cmd.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());


                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                       
                                        try
                                        {
                                            FarmerRegistration1_comp farmer = new FarmerRegistration1_comp();
                                            farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                                            farmer.applicant_name = reader["applicant_name"].ToString();
                                            farmer.swdh_name = reader["swdh_name"].ToString();
                                            farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                                            farmer.ll_state_code = reader["ll_state_code"].ToString();
                                            farmer.ll_district_code = reader["ll_district_code"].ToString();
                                            farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                                            farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                                            farmer.ll_village_code = reader["ll_village_code"].ToString();
                                            farmer.year_code = reader["year_code"].ToString();
                                            farmer.comp = reader["comp"].ToString();
                                            farmer.land_area_own = reader["land_area_own"].ToString();
                                            farmer.land_area_applied = reader["land_area"].ToString();
                                            farmer.land_area_sanctioned = reader["land_area_sanctioned"].ToString();
                                            farmer.scheme = reader["scheme_name"].ToString();
                                            farmer.eligible = reader["land_eligibility"].ToString();
                                            farmer.survey_no = reader["survey_no"].ToString();
                                            farmer.unit_code = reader["unit_code"].ToString();
                                            farmer.compeligible = matchstring;

                                            farmer.landeligible = Convert.ToDecimal(reader["land_eligibility"].ToString()) - Convert.ToDecimal(reader["land_area_sanctioned"]);
                                            existingApplications.Add(farmer);
                                        }
                                        catch { }

                                    }

                                }
                            }
                            catch { }
                        }
                    }
                    else
                    {

                    }

                }
            }
            return existingApplications;
        }





        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyears1(string kon, string aadhaar, string mfmb, string dcomp,string cname)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            string matchstring = "";

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);


                    if (yr1 == 24 || yr1 == 25)
                    {

                        //string resend = "Select land_eligibility from subsidy_master_ap10 where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "'and year_code='" + (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString() + "'";
                        //DataTable resenddt = file.getdataany(resend, kon);

                        using (SqlCommand cmd = new SqlCommand(
        $"SELECT distinct bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,sch.year_code,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp,ws.land_area_sanctioned,sch.land_area_own,sch.land_area,s.scheme_name,land_eligibility,sch.survey_no,sch.unit_code,(IsNULL(farmer_share,0)+IsNULL(agency_share,0)+IsNULL(farmer_share2,0)+IsNULL(agency_share2,0)+IsNULL(farmer_share3,0)+IsNULL(agency_share3,0) ) as subsidy FROM UIHis_bm" + years + @" as bm Inner Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Left Outer Join UIHis_Stageinspec" + years + @" as stg on  stg.appl_reg_no=bm.appl_reg_no and stg.component_type_code=sch.component_type_code and stg.component_code=sch.component_code and stg.sub_component_code=sch.sub_component_code and stg.crop_item_code=sch.crop_item_code and (stg.edpaymentpaid='Y' or stg.edpaymentpaid2='Y' or stg.edpaymentpaid3='Y' ) Left outer Join Scheme_master as s on s.scheme_code=sch.scheme_code Left Outer Join Subsidy_master_ap10 as sb on sb.component_type_code=sch.component_type_code and sb.component_code=sch.component_code and sb.sub_component_code=sch.sub_component_code and sb.crop_item_code=sch.crop_item_code and sb.year_code=@year Left Outer Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code 
     WHERE (bm.aadhaar_no LIKE @aadhaar_no 
     or bm.uniqueid2 LIKE @uniqueid2) order by bm.appl_reg_no,sch.year_code", cons))
                        {
                            try
                            {

                                cmd.Parameters.AddWithValue("@aadhaar_no", "%" + aadhaar + "%");
                                cmd.Parameters.AddWithValue("@uniqueid2", "%" + mfmb + "%");

                                cmd.Parameters.AddWithValue("@ctype", dcomp.Substring(0, 2));
                                cmd.Parameters.AddWithValue("@comp", dcomp.Substring(2, 2));
                                cmd.Parameters.AddWithValue("@scomp", dcomp.Substring(4, 2));
                                cmd.Parameters.AddWithValue("@citem", dcomp.Substring(6, 2));
                                cmd.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());


                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                        string str1 = cname;

                                        string str2 = reader["crop_item_name"].ToString(); 

                                       

                                        // Build BST with words from str2

                                        string[] words2 = str2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        BST bst = new BST();

                                        foreach (var word in words2)

                                            bst.Insert(word);

                                        // Count matching words from str1 in the BST

                                        string[] words1 = str1.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        int matches = 0;

                                        foreach (var word in words1)

                                            if (bst.Contains(word))

                                                matches++;

                                        Console.WriteLine($"Matched words: {matches} out of {words1.Length}");

                                        if (matches > words1.Length / 2)
                                        {
                                            if (reader["land_area_sanctioned"].ToString() != "")
                                            {
                                                matchstring += "Scheme/Component-Benefitied" + " in Year " + reader["year_code"].ToString()+":" + str2 + ":" + reader["scheme_name"].ToString() + "---";
                                            }
                                            Console.WriteLine("Most words from str1 are present in str2.");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Most words from str1 are NOT present in str2.");
                                        }
                                        try
                                        {
                                            FarmerRegistration1_comp farmer = new FarmerRegistration1_comp();
                                            farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                                            farmer.applicant_name = reader["applicant_name"].ToString();
                                            farmer.swdh_name = reader["swdh_name"].ToString();
                                            farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                                            farmer.ll_state_code = reader["ll_state_code"].ToString();
                                            farmer.ll_district_code = reader["ll_district_code"].ToString();
                                            farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                                            farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                                            farmer.ll_village_code = reader["ll_village_code"].ToString();
                                            farmer.year_code = reader["year_code"].ToString();
                                            farmer.comp = reader["comp"].ToString();
                                            farmer.land_area_own = reader["land_area_own"].ToString();
                                            farmer.land_area_applied = reader["land_area"].ToString();
                                            farmer.land_area_sanctioned = reader["land_area_sanctioned"].ToString();
                                            farmer.scheme = reader["scheme_name"].ToString();
                                            farmer.eligible = reader["land_eligibility"].ToString();
                                            farmer.survey_no = reader["survey_no"].ToString();
                                            farmer.unit_code = reader["unit_code"].ToString();
                                            farmer.compeligible = matchstring;
                                            farmer.Subsidy = Convert.ToDecimal(reader["subsidy"]);

                                            farmer.landeligible = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
    Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]); ;
                                            existingApplications.Add(farmer);
                                        }
                                        catch { }

                                    }

                                }
                            }
                            catch { }
                        }
                    }
                    else
                    {

                    }

                }
            }
            return existingApplications;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyearsmatch(string kon, string aadhaar, string mfmb, string dcomp, string cname,string mobile)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            string matchstring = "";

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);


                    if (yr1 == 24 || yr1 == 25)
                    {

                        //string resend = "Select land_eligibility from subsidy_master_ap10 where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "'and year_code='" + (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString() + "'";
                        //DataTable resenddt = file.getdataany(resend, kon);

                        using (SqlCommand cmd = new SqlCommand(
        $"SELECT distinct bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,sch.year_code,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp,ws.land_area_sanctioned,sch.land_area_own,sch.land_area,s.scheme_name,land_eligibility,sch.survey_no,sch.unit_code,(IsNULL(farmer_share,0)+IsNULL(agency_share,0)+IsNULL(farmer_share2,0)+IsNULL(agency_share2,0)+IsNULL(farmer_share3,0)+IsNULL(agency_share3,0) ) as subsidy FROM UIHis_bm" + years + @" as bm Inner Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Left Outer Join UIHis_Stageinspec" + years + @" as stg on  stg.appl_reg_no=bm.appl_reg_no and stg.component_type_code=sch.component_type_code and stg.component_code=sch.component_code and stg.sub_component_code=sch.sub_component_code and stg.crop_item_code=sch.crop_item_code and (stg.edpaymentpaid='Y' or stg.edpaymentpaid2='Y' or stg.edpaymentpaid3='Y' ) Left outer Join Scheme_master as s on s.scheme_code=sch.scheme_code Left Outer Join Subsidy_master_ap10 as sb on sb.component_type_code=sch.component_type_code and sb.component_code=sch.component_code and sb.sub_component_code=sch.sub_component_code and sb.crop_item_code=sch.crop_item_code and sb.year_code=@year Left Outer Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code 
     WHERE (bm.aadhaar_no LIKE @aadhaar_no 
     or bm.uniqueid2 LIKE @uniqueid2 or bm.mobile_no LIKE @mobile) order by bm.appl_reg_no,sch.year_code", cons))
                        {
                            try
                            {

                                cmd.Parameters.AddWithValue("@aadhaar_no", "%" + aadhaar + "%");
                                cmd.Parameters.AddWithValue("@uniqueid2", "%" + mfmb + "%");

                                cmd.Parameters.AddWithValue("@ctype", dcomp.Substring(0, 2));
                                cmd.Parameters.AddWithValue("@comp", dcomp.Substring(2, 2));
                                cmd.Parameters.AddWithValue("@scomp", dcomp.Substring(4, 2));
                                cmd.Parameters.AddWithValue("@citem", dcomp.Substring(6, 2));
                                cmd.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());
                                cmd.Parameters.AddWithValue("@mobile", "%" + mobile + "%");

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                        string str1 = cname;

                                        string str2 = reader["crop_item_name"].ToString();



                                        // Build BST with words from str2

                                        string[] words2 = str2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        BST bst = new BST();

                                        foreach (var word in words2)

                                            bst.Insert(word);

                                        // Count matching words from str1 in the BST

                                        string[] words1 = str1.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        int matches = 0;

                                        foreach (var word in words1)

                                            if (bst.Contains(word))

                                                matches++;

                                        Console.WriteLine($"Matched words: {matches} out of {words1.Length}");

                                        if (matches > words1.Length / 2)
                                        {
                                            if (Convert.ToDecimal(reader["subsidy"].ToString()) > 0)
                                            {
                                                matchstring += "Cannot Apply For This Scheme/Component-Benefitied" + " in Year " + reader["year_code"].ToString() + ":" + str2 + ":" + reader["scheme_name"].ToString() + "---";

                                                try
                                                {
                                                    FarmerRegistration1_comp farmer = new FarmerRegistration1_comp();
                                                    farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                                                    farmer.applicant_name = reader["applicant_name"].ToString();
                                                    farmer.swdh_name = reader["swdh_name"].ToString();
                                                    farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                                                    farmer.ll_state_code = reader["ll_state_code"].ToString();
                                                    farmer.ll_district_code = reader["ll_district_code"].ToString();
                                                    farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                                                    farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                                                    farmer.ll_village_code = reader["ll_village_code"].ToString();
                                                    farmer.year_code = reader["year_code"].ToString();
                                                    farmer.comp = reader["comp"].ToString();
                                                    farmer.land_area_own = reader["land_area_own"].ToString();
                                                    farmer.land_area_applied = reader["land_area"].ToString();
                                                    farmer.land_area_sanctioned = reader["land_area_sanctioned"].ToString();
                                                    farmer.scheme = reader["scheme_name"].ToString();
                                                    farmer.eligible = reader["land_eligibility"].ToString();
                                                    farmer.survey_no = reader["survey_no"].ToString();
                                                    farmer.unit_code = reader["unit_code"].ToString();
                                                    farmer.compeligible = matchstring;
                                                    farmer.Subsidy = Convert.ToDecimal(reader["subsidy"]);

                                                    farmer.landeligible = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
            Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]); ;
                                                    existingApplications.Add(farmer);
                                                }
                                                catch 
                                                { 

                                                }


                                            }
                                            Console.WriteLine("Most words from str1 are present in str2.");


                                        }
                                        else
                                        {
                                            Console.WriteLine("Most words from str1 are NOT present in str2.");
                                        }
        

                                    }

                                }
                            }
                            catch { }
                        }
                    }
                    else
                    {

                    }

                }
            }
            return existingApplications;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyearsmatch0(string kon, string aadhaar, string mfmb, string dcomp, string cname, string mobile)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            string matchstring = "";

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);


                    if (yr1 == 24 || yr1 == 25)
                    {

                        //string resend = "Select land_eligibility from subsidy_master_ap10 where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "'and year_code='" + (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString() + "'";
                        //DataTable resenddt = file.getdataany(resend, kon);

                        using (SqlCommand cmd = new SqlCommand(
        $"SELECT distinct bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,sch.year_code,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp, ws.land_area_sanctioned,sch.land_area_own,sch.land_area,s.scheme_name,land_eligibility,sch.survey_no,sch.unit_code,(IsNULL(farmer_share,0)+IsNULL(agency_share,0)+IsNULL(farmer_share2,0)+IsNULL(agency_share2,0)+IsNULL(farmer_share3,0)+IsNULL(agency_share3,0) ) as subsidy FROM UIHis_bm" + years + @" as bm Inner Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Left Outer Join UIHis_Stageinspec" + years + @" as stg on  stg.appl_reg_no=bm.appl_reg_no and stg.component_type_code=sch.component_type_code and stg.component_code=sch.component_code and stg.sub_component_code=sch.sub_component_code and stg.crop_item_code=sch.crop_item_code and (stg.edpaymentpaid='Y' or stg.edpaymentpaid2='Y' or stg.edpaymentpaid3='Y' ) Left outer Join Scheme_master as s on s.scheme_code=sch.scheme_code Left Outer Join Subsidy_master_ap10 as sb on sb.component_type_code=sch.component_type_code and sb.component_code=sch.component_code and sb.sub_component_code=sch.sub_component_code and sb.crop_item_code=sch.crop_item_code and sb.year_code=@year Left Outer Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code 
     WHERE (bm.aadhaar_no LIKE @aadhaar_no 
     or bm.uniqueid2 LIKE @uniqueid2 or bm.mobile_no LIKE @mobile) order by bm.appl_reg_no,sch.year_code", cons))
                        {
                            try
                            {

                                cmd.Parameters.AddWithValue("@aadhaar_no", "%" + aadhaar + "%");
                                cmd.Parameters.AddWithValue("@uniqueid2", "%" + mfmb + "%");

                                cmd.Parameters.AddWithValue("@ctype", dcomp.Substring(0, 2));
                                cmd.Parameters.AddWithValue("@comp", dcomp.Substring(2, 2));
                                cmd.Parameters.AddWithValue("@scomp", dcomp.Substring(4, 2));
                                cmd.Parameters.AddWithValue("@citem", dcomp.Substring(6, 2));
                                cmd.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());
                                cmd.Parameters.AddWithValue("@mobile", "%" + mobile + "%");

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                        string str1 = cname;

                                        string str2 = reader["crop_item_name"].ToString();



                                        // Build BST with words from str2

                                        string[] words2 = str2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        BST bst = new BST();

                                        foreach (var word in words2)

                                            bst.Insert(word);

                                        // Count matching words from str1 in the BST

                                        string[] words1 = str1.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        int matches = 0;

                                        foreach (var word in words1)

                                            if (bst.Contains(word))

                                                matches++;

                                        Console.WriteLine($"Matched words: {matches} out of {words1.Length}");
                                        
                                        decimal elg = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
                                                   Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]);

                                        if (matches > words1.Length / 2)
                                        {
                                            //|| (Convert.ToDecimal(reader["subsidy"].ToString()) == 0 && elg <= 0)
                                            if (reader["land_area_sanctioned"].ToString() != "" && ((Convert.ToDecimal(reader["subsidy"].ToString()) > 0) ))
                                            {
                                                
                                                matchstring += "Cannot Apply For This Scheme/Component-Benefitied" + " in Year " + reader["year_code"].ToString() + ":" + str2 + ":" + reader["scheme_name"].ToString() + "---";

                                                try
                                                {
                                                    FarmerRegistration1_comp farmer = new FarmerRegistration1_comp();
                                                    farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                                                    farmer.applicant_name = reader["applicant_name"].ToString();
                                                    farmer.swdh_name = reader["swdh_name"].ToString();
                                                    farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                                                    farmer.ll_state_code = reader["ll_state_code"].ToString();
                                                    farmer.ll_district_code = reader["ll_district_code"].ToString();
                                                    farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                                                    farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                                                    farmer.ll_village_code = reader["ll_village_code"].ToString();
                                                    farmer.year_code = reader["year_code"].ToString();
                                                    farmer.comp = reader["comp"].ToString();
                                                    farmer.land_area_own = reader["land_area_own"].ToString();
                                                    farmer.land_area_applied = reader["land_area"].ToString();
                                                    farmer.land_area_sanctioned = reader["land_area_sanctioned"].ToString();
                                                    farmer.scheme = reader["scheme_name"].ToString();
                                                    farmer.eligible = reader["land_eligibility"].ToString();
                                                    farmer.survey_no = reader["survey_no"].ToString();
                                                    farmer.unit_code = reader["unit_code"].ToString();
                                                    farmer.compeligible = matchstring;
                                                    farmer.Subsidy = Convert.ToDecimal(reader["subsidy"]);

                                                    farmer.landeligible = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
            Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]); ;
                                                    existingApplications.Add(farmer);
                                                }
                                                catch { }


                                            }
                                            Console.WriteLine("Most words from str1 are present in str2.");


                                        }
                                        else
                                        {
                                            Console.WriteLine("Most words from str1 are NOT present in str2.");
                                        }


                                    }

                                }
                            }
                            catch { }
                        }
                    }
                    else
                    {

                    }

                }
            }
            return existingApplications;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyearsmatch1(string kon, string aadhaar, string mfmb, string dcomp, string cname, string mobile)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            string matchstring = "";

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);


                    if (yr1 == 24 || yr1 == 25)
                    {

                        //string resend = "Select land_eligibility from subsidy_master_ap10 where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "'and year_code='" + (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString() + "'";
                        //DataTable resenddt = file.getdataany(resend, kon);

                        using (SqlCommand cmd = new SqlCommand(
        $"SELECT distinct bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,sch.year_code,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp,ISNULL(ws.land_area_sanctioned,0) as land_area_sanctioned,sch.land_area_own,sch.land_area,s.scheme_name,land_eligibility,sch.survey_no,sch.unit_code,(IsNULL(farmer_share,0)+IsNULL(agency_share,0)+IsNULL(farmer_share2,0)+IsNULL(agency_share2,0)+IsNULL(farmer_share3,0)+IsNULL(agency_share3,0) ) as subsidy FROM UIHis_bm" + years + @" as bm Left outer Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Left Outer Join UIHis_Stageinspec" + years + @" as stg on  stg.appl_reg_no=bm.appl_reg_no and stg.component_type_code=sch.component_type_code and stg.component_code=sch.component_code and stg.sub_component_code=sch.sub_component_code and stg.crop_item_code=sch.crop_item_code and (stg.edpaymentpaid='Y' or stg.edpaymentpaid2='Y' or stg.edpaymentpaid3='Y' ) Left outer Join Scheme_master as s on s.scheme_code=sch.scheme_code Left Outer Join Subsidy_master_ap10 as sb on sb.component_type_code=sch.component_type_code and sb.component_code=sch.component_code and sb.sub_component_code=sch.sub_component_code and sb.crop_item_code=sch.crop_item_code and sb.year_code=@year Left Outer Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code 
     WHERE (bm.aadhaar_no LIKE @aadhaar_no 
     or bm.uniqueid2 LIKE @uniqueid2 or bm.mobile_no LIKE @mobile) order by bm.appl_reg_no,sch.year_code", cons))
                        {
                            try
                            {

                                cmd.Parameters.AddWithValue("@aadhaar_no", "%" + aadhaar + "%");
                                cmd.Parameters.AddWithValue("@uniqueid2", "%" + mfmb + "%");

                                cmd.Parameters.AddWithValue("@ctype", dcomp.Substring(0, 2));
                                cmd.Parameters.AddWithValue("@comp", dcomp.Substring(2, 2));
                                cmd.Parameters.AddWithValue("@scomp", dcomp.Substring(4, 2));
                                cmd.Parameters.AddWithValue("@citem", dcomp.Substring(6, 2));
                                cmd.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());
                                cmd.Parameters.AddWithValue("@mobile", "%" + mobile + "%");

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                        string str1 = cname;

                                        string str2 = reader["sub_component_name"].ToString();



                                        // Build BST with words from str2

                                        string[] words2 = str2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        BST bst = new BST();

                                        foreach (var word in words2)

                                            bst.Insert(word);

                                        // Count matching words from str1 in the BST

                                        string[] words1 = str1.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        int matches = 0;

                                        foreach (var word in words1)

                                            if (bst.Contains(word))

                                                matches++;

                                        Console.WriteLine($"Matched words: {matches} out of {words1.Length}");

                                        decimal elg= Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
                                        Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]);

                                        if (matches > words1.Length / 2)
                                        {
                                            //reader["land_area_sanctioned"].ToString() != "0" &&
                                            if ( Convert.ToDecimal(reader["subsidy"].ToString()) > 0 )
                                            {
                                                matchstring += "Cannot Apply For This Scheme/Component-Benefitied" + " in Year " + reader["year_code"].ToString() + ":" + str2 + ":" + reader["scheme_name"].ToString() + "---";

                                                try
                                                {
                                                    FarmerRegistration1_comp farmer = new FarmerRegistration1_comp();
                                                    farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                                                    farmer.applicant_name = reader["applicant_name"].ToString();
                                                    farmer.swdh_name = reader["swdh_name"].ToString();
                                                    farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                                                    farmer.ll_state_code = reader["ll_state_code"].ToString();
                                                    farmer.ll_district_code = reader["ll_district_code"].ToString();
                                                    farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                                                    farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                                                    farmer.ll_village_code = reader["ll_village_code"].ToString();
                                                    farmer.year_code = reader["year_code"].ToString();
                                                    farmer.comp = reader["comp"].ToString();
                                                    farmer.land_area_own = reader["land_area_own"].ToString();
                                                    farmer.land_area_applied = reader["land_area"].ToString();
                                                    farmer.land_area_sanctioned = reader["land_area_sanctioned"].ToString();
                                                    farmer.scheme = reader["scheme_name"].ToString();
                                                    farmer.eligible = reader["land_eligibility"].ToString();
                                                    farmer.survey_no = reader["survey_no"].ToString();
                                                    farmer.unit_code = reader["unit_code"].ToString();
                                                    farmer.compeligible = matchstring;
                                                    farmer.Subsidy = Convert.ToDecimal(reader["subsidy"]);

                                                    farmer.landeligible = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
            Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]); ;
                                                    existingApplications.Add(farmer);
                                                }
                                                catch { }


                                            }
                                            Console.WriteLine("Most words from str1 are present in str2.");


                                        }
                                        else
                                        {
                                            Console.WriteLine("Most words from str1 are NOT present in str2.");
                                        }


                                    }

                                }
                            }
                            catch { }
                        }
                    }
                    else
                    {

                    }

                }
            }
            return existingApplications;
        }




        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyearsmatch1sch(string kon, string aadhaar, string mfmb, string dcomp, string cname, string mobile)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            string matchstring = "";

            year = samp.getyears(kon);  

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);


                    if (yr1 == 24 || yr1 == 25)
                    {

                        //string resend = "Select land_eligibility from subsidy_master_ap10 where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "'and year_code='" + (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString() + "'";
                        //DataTable resenddt = file.getdataany(resend, kon);

                        using (SqlCommand cmd = new SqlCommand(
        $"SELECT distinct bm.appl_reg_no,    bm.applicant_name,    bm.swdh_name,    bm.so_wo_do_ho,    bm.ll_state_code,    bm.ll_district_code,    bm.ll_mandal_code,    bm.ll_panchayat_code,    bm.ll_village_code,    MAX(sch.year_code) AS year_code,    MAX(c.component_type_name) AS component_type_name,    MAX(c.component_name) AS component_name,    MAX(c.sub_component_name) AS sub_component_name,    MAX(c.component_type_name + '/' + c.component_name + '/' + c.sub_component_name + '/' + c.crop_item_name) AS comp,    SUM(ISNULL(ws.land_area_sanctioned,0)) AS land_area_sanctioned,   MAX(sch.land_area_own) AS land_area_own,    MAX(sch.land_area) AS land_area,    MAX(s.scheme_name) AS scheme_name,    MAX(land_eligibility) AS land_eligibility,    MAX(sch.survey_no) AS survey_no,    MAX(sch.unit_code) AS unit_code,    SUM(        ISNULL(farmer_share,0) +        ISNULL(agency_share,0) +        ISNULL(farmer_share2,0) +        ISNULL(agency_share2,0) +        ISNULL(farmer_share3,0) +        ISNULL(agency_share3,0)    ) AS subsidy FROM UIHis_bm" + years + @" as bm Inner JOIN UIHis_sch" + years + @" as sch        ON sch.appl_reg_no = bm.appl_reg_no Inner JOIN UIHis_ws" + years + @" as ws        ON ws.appl_reg_no = bm.appl_reg_no      AND ws.component_type_code = sch.component_type_code      AND ws.component_code = sch.component_code      AND ws.sub_component_code = sch.sub_component_code      AND ws.crop_item_code = sch.crop_item_code Inner JOIN UIHis_stageinspec" + years + @" as stg        ON stg.appl_reg_no = bm.appl_reg_no      AND stg.component_type_code = sch.component_type_code      AND stg.component_code = sch.component_code      AND stg.sub_component_code = sch.sub_component_code      AND stg.crop_item_code = sch.crop_item_code      AND (stg.edpaymentpaid='Y' OR stg.edpaymentpaid2='Y' OR stg.edpaymentpaid3='Y') LEFT JOIN Scheme_master s        ON s.scheme_code = sch.scheme_code and s.dept_code='01' LEFT JOIN Subsidy_master_ap10 sb        ON sb.component_type_code = sch.component_type_code      AND sb.component_code = sch.component_code      AND sb.sub_component_code = sch.sub_component_code      AND sb.crop_item_code = sch.crop_item_code AND sb.year_code = @year LEFT JOIN components c        ON c.component_type_code = sch.component_type_code      AND c.component_code = sch.component_code      AND c.sub_component_code = sch.sub_component_code      AND c.crop_item_code = sch.crop_item_code and c.year_code=@year     WHERE (bm.aadhaar_no LIKE @aadhaar_no     or bm.uniqueid2 LIKE @uniqueid2 or bm.mobile_no LIKE @mobile) and c.component_type_code+c.component_code+c.sub_component_code='" + dcomp.Substring(0,6)+ "' GROUP BY     bm.appl_reg_no,    bm.applicant_name,    bm.swdh_name,    bm.so_wo_do_ho,    bm.ll_state_code,    bm.ll_district_code,    bm.ll_mandal_code,    bm.ll_panchayat_code,    bm.ll_village_code", cons))
                        {
                            try
                            {

                                cmd.Parameters.AddWithValue("@aadhaar_no", "%" + aadhaar + "%");
                                cmd.Parameters.AddWithValue("@uniqueid2", "%" + mfmb + "%");

                                cmd.Parameters.AddWithValue("@ctype", dcomp.Substring(0, 2));
                                cmd.Parameters.AddWithValue("@comp", dcomp.Substring(2, 2));
                                cmd.Parameters.AddWithValue("@scomp", dcomp.Substring(4, 2));
                                cmd.Parameters.AddWithValue("@citem", dcomp.Substring(6, 2));
                                cmd.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());
                                cmd.Parameters.AddWithValue("@mobile", "%" + mobile + "%");

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                        string str1 = cname;

                                        string str2 = reader["sub_component_name"].ToString();



                                        // Build BST with words from str2

                                        string[] words2 = str2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        BST bst = new BST();

                                        foreach (var word in words2)

                                            bst.Insert(word);

                                        // Count matching words from str1 in the BST

                                        string[] words1 = str1.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        int matches = 0;

                                        foreach (var word in words1)

                                            if (bst.Contains(word))

                                                matches++;

                                        Console.WriteLine($"Matched words: {matches} out of {words1.Length}");

                                        decimal elg = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
                                        Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]);

                                        if (matches > words1.Length / 2)
                                        {
                                            //reader["land_area_sanctioned"].ToString() != "0" &&
                                            if (Convert.ToDecimal(reader["subsidy"].ToString()) > 0 && elg <= 0)
                                            {
                                                matchstring += "Cannot Apply For This Scheme/Component-Benefitied" + " in Year " + reader["year_code"].ToString() + ":" + str2 + ":" + reader["scheme_name"].ToString() + "---";

                                                try
                                                {
                                                    FarmerRegistration1_comp farmer = new FarmerRegistration1_comp();
                                                    farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                                                    farmer.applicant_name = reader["applicant_name"].ToString();
                                                    farmer.swdh_name = reader["swdh_name"].ToString();
                                                    farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                                                    farmer.ll_state_code = reader["ll_state_code"].ToString();
                                                    farmer.ll_district_code = reader["ll_district_code"].ToString();
                                                    farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                                                    farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                                                    farmer.ll_village_code = reader["ll_village_code"].ToString();
                                                    farmer.year_code = reader["year_code"].ToString();
                                                    farmer.comp = reader["comp"].ToString();
                                                    farmer.land_area_own = reader["land_area_own"].ToString();
                                                    farmer.land_area_applied = reader["land_area"].ToString();
                                                    farmer.land_area_sanctioned = reader["land_area_sanctioned"].ToString();
                                                    farmer.scheme = reader["scheme_name"].ToString();
                                                    farmer.eligible = reader["land_eligibility"].ToString();
                                                    farmer.survey_no = reader["survey_no"].ToString();
                                                    farmer.unit_code = reader["unit_code"].ToString();
                                                    farmer.compeligible = matchstring;
                                                    farmer.Subsidy = Convert.ToDecimal(reader["subsidy"]);

                                                    farmer.landeligible = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
            Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]); ;
                                                    existingApplications.Add(farmer);
                                                }
                                                catch { }


                                            }
                                            Console.WriteLine("Most words from str1 are present in str2.");


                                        }
                                        else
                                        {
                                            Console.WriteLine("Most words from str1 are NOT present in str2.");
                                        }


                                    }

                                }
                            }
                            catch { }
                        }
                    }
                    else
                    {

                    }

                }
            }
            return existingApplications;
        }


        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyearsmatch2(string kon, string aadhaar, string mfmb, string dcomp, string cname, string mobile)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            string matchstring = "";

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);


                    if (yr1 == 24 || yr1 == 25)
                    {

                        //string resend = "Select land_eligibility from subsidy_master_ap10 where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "'and year_code='" + (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString() + "'";
                        //DataTable resenddt = file.getdataany(resend, kon);

                        using (SqlCommand cmd = new SqlCommand(
        $"SELECT distinct bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,sch.year_code,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp,ISNULL(ws.land_area_sanctioned,0) as land_area_sanctioned,sch.land_area_own,sch.land_area,s.scheme_name,land_eligibility,sch.survey_no,sch.unit_code,(IsNULL(farmer_share,0)+IsNULL(agency_share,0)+IsNULL(farmer_share2,0)+IsNULL(agency_share2,0)+IsNULL(farmer_share3,0)+IsNULL(agency_share3,0) ) as subsidy FROM UIHis_bm" + years + @" as bm Left outer Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Left Outer Join UIHis_Stageinspec" + years + @" as stg on  stg.appl_reg_no=bm.appl_reg_no and stg.component_type_code=sch.component_type_code and stg.component_code=sch.component_code and stg.sub_component_code=sch.sub_component_code and stg.crop_item_code=sch.crop_item_code and (stg.edpaymentpaid='Y' or stg.edpaymentpaid2='Y' or stg.edpaymentpaid3='Y' ) Left outer Join Scheme_master as s on s.scheme_code=sch.scheme_code Left Outer Join Subsidy_master_ap10 as sb on sb.component_type_code=sch.component_type_code and sb.component_code=sch.component_code and sb.sub_component_code=sch.sub_component_code and sb.crop_item_code=sch.crop_item_code and sb.year_code=@year Left Outer Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code 
     WHERE (bm.aadhaar_no LIKE @aadhaar_no 
     or bm.uniqueid2 LIKE @uniqueid2 or bm.mobile_no LIKE @mobile) order by bm.appl_reg_no,sch.year_code", cons))
                        {
                            try
                            {

                                cmd.Parameters.AddWithValue("@aadhaar_no", "%" + aadhaar + "%");
                                cmd.Parameters.AddWithValue("@uniqueid2", "%" + mfmb + "%");

                                cmd.Parameters.AddWithValue("@ctype", dcomp.Substring(0, 2));
                                cmd.Parameters.AddWithValue("@comp", dcomp.Substring(2, 2));
                                cmd.Parameters.AddWithValue("@scomp", dcomp.Substring(4, 2));
                                cmd.Parameters.AddWithValue("@citem", dcomp.Substring(6, 2));
                                cmd.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());
                                cmd.Parameters.AddWithValue("@mobile", "%" + mobile + "%");

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                        string str1 = cname;

                                        string str2 = reader["sub_component_name"].ToString();



                                        // Build BST with words from str2

                                        string[] words2 = str2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        BST bst = new BST();

                                        foreach (var word in words2)

                                            bst.Insert(word);

                                        // Count matching words from str1 in the BST

                                        string[] words1 = str1.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                                        int matches = 0;

                                        foreach (var word in words1)

                                            if (bst.Contains(word))

                                                matches++;

                                        Console.WriteLine($"Matched words: {matches} out of {words1.Length}");

                                        decimal elg = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
            Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]);

                                        if (matches > words1.Length / 2)
                                        {
                                            //|| (Convert.ToDecimal(reader["subsidy"].ToString()) == 0 && elg <= 0)
                                            //reader["land_area_sanctioned"].ToString() != "" && 
                                            if (((Convert.ToDecimal(reader["subsidy"].ToString()) > 0) ))
                                            {
                                                matchstring += "Cannot Apply For This Scheme/Component-Benefitied" + " in Year " + reader["year_code"].ToString() + ":" + str2 + ":" + reader["scheme_name"].ToString() + "---";

                                                try
                                                {
                                                    FarmerRegistration1_comp farmer = new FarmerRegistration1_comp();
                                                    farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                                                    farmer.applicant_name = reader["applicant_name"].ToString();
                                                    farmer.swdh_name = reader["swdh_name"].ToString();
                                                    farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                                                    farmer.ll_state_code = reader["ll_state_code"].ToString();
                                                    farmer.ll_district_code = reader["ll_district_code"].ToString();
                                                    farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                                                    farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                                                    farmer.ll_village_code = reader["ll_village_code"].ToString();
                                                    farmer.year_code = reader["year_code"].ToString();
                                                    farmer.comp = reader["comp"].ToString();
                                                    farmer.land_area_own = reader["land_area_own"].ToString();
                                                    farmer.land_area_applied = reader["land_area"].ToString();
                                                    farmer.land_area_sanctioned = reader["land_area_sanctioned"].ToString();
                                                    farmer.scheme = reader["scheme_name"].ToString();
                                                    farmer.eligible = reader["land_eligibility"].ToString();
                                                    farmer.survey_no = reader["survey_no"].ToString();
                                                    farmer.unit_code = reader["unit_code"].ToString();
                                                    farmer.compeligible = matchstring;
                                                    farmer.Subsidy = Convert.ToDecimal(reader["subsidy"]);

                                                    farmer.landeligible = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
            Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]); ;
                                                    existingApplications.Add(farmer);
                                                }
                                                catch { }


                                            }
                                            Console.WriteLine("Most words from str1 are present in str2.");


                                        }
                                        else
                                        {
                                            Console.WriteLine("Most words from str1 are NOT present in str2.");
                                        }


                                    }

                                }
                            }
                            catch { }
                        }
                    }
                    else
                    {

                    }

                }
            }
            return existingApplications;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyearsf(string kon, string aadhaar, string mfmb, string mobile)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            string matchstring = "";

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);


                    if (yr1 == 24 || yr1 == 25)
                    {

                        //string resend = "Select land_eligibility from subsidy_master_ap10 where component_type_code='" + dcomp.Substring(0, 2) + "' and component_code='" + dcomp.Substring(2, 2) + "' and sub_component_code='" + dcomp.Substring(4, 2) + "' and crop_item_code='" + dcomp.Substring(6, 2) + "'and year_code='" + (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString() + "'";
                        //DataTable resenddt = file.getdataany(resend, kon);

                        using (SqlCommand cmd = new SqlCommand(
        $"SELECT distinct bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,bm.year_code as year_code,c.component_type_name,c.component_name,c.sub_component_name,c.crop_item_name,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp,ISNULL(ws.land_area_sanctioned,0) as land_area_sanctioned,ISNULL(bm.land_area_own,0) as land_area_own,ISNULL(sch.land_area,0) as land_area,s.scheme_name,land_eligibility,sch.survey_no,sch.unit_code,(IsNULL(farmer_share,0)+IsNULL(agency_share,0)+IsNULL(farmer_share2,0)+IsNULL(agency_share2,0)+IsNULL(farmer_share3,0)+IsNULL(agency_share3,0) ) as subsidy FROM UIHis_bm" + years + @" as bm Left Outer Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Left Outer Join UIHis_Stageinspec" + years + @" as stg on  stg.appl_reg_no=bm.appl_reg_no and stg.component_type_code=sch.component_type_code and stg.component_code=sch.component_code and stg.sub_component_code=sch.sub_component_code and stg.crop_item_code=sch.crop_item_code and (stg.edpaymentpaid='Y' or stg.edpaymentpaid2='Y' or stg.edpaymentpaid3='Y' ) Left outer Join Scheme_master as s on s.scheme_code=sch.scheme_code Left Outer Join Subsidy_master_ap10 as sb on sb.component_type_code=sch.component_type_code and sb.component_code=sch.component_code and sb.sub_component_code=sch.sub_component_code and sb.crop_item_code=sch.crop_item_code and sb.year_code=@year Left Outer Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code 
     WHERE ( bm.mobile_no LIKE @mobile) order by bm.appl_reg_no,year_code", cons))
                        {
                            try
                            {

                                cmd.Parameters.AddWithValue("@aadhaar_no", "%" + aadhaar + "%");
                                cmd.Parameters.AddWithValue("@uniqueid2", "%" + mfmb + "%");
                                cmd.Parameters.AddWithValue("@year", (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString());
                                cmd.Parameters.AddWithValue("@mobile", "%" + mobile + "%");


                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {

                                    while (reader.Read())
                                    {
                                        try
                                        {
                                            FarmerRegistration1_comp farmer = new FarmerRegistration1_comp();
                                            farmer.appl_reg_no = reader["appl_reg_no"].ToString();
                                            farmer.applicant_name = reader["applicant_name"].ToString();
                                            farmer.swdh_name = reader["swdh_name"].ToString();
                                            farmer.so_wo_do_ho = reader["so_wo_do_ho"].ToString();
                                            farmer.ll_state_code = reader["ll_state_code"].ToString();
                                            farmer.ll_district_code = reader["ll_district_code"].ToString();
                                            farmer.ll_mandal_code = reader["ll_mandal_code"].ToString();
                                            farmer.ll_panchayat_code = reader["ll_panchayat_code"].ToString();
                                            farmer.ll_village_code = reader["ll_village_code"].ToString();
                                            farmer.year_code = reader["year_code"].ToString();
                                            farmer.comp = reader["comp"].ToString();
                                            farmer.land_area_own = reader["land_area_own"].ToString();
                                            farmer.land_area_applied = reader["land_area"].ToString();
                                            farmer.land_area_sanctioned = reader["land_area_sanctioned"].ToString();
                                            farmer.scheme = reader["scheme_name"].ToString();
                                            farmer.eligible = reader["land_eligibility"].ToString();
                                            farmer.survey_no = reader["survey_no"].ToString();
                                            farmer.unit_code = reader["unit_code"].ToString();
                                            farmer.compeligible = matchstring;
                                            farmer.Subsidy = Convert.ToDecimal(reader["subsidy"]);

                                            farmer.landeligible = Convert.ToDecimal(reader["land_eligibility"] == DBNull.Value ? 0 : reader["land_eligibility"]) -
    Convert.ToDecimal(reader["land_area_sanctioned"] == DBNull.Value ? 0 : reader["land_area_sanctioned"]); ;
                                            existingApplications.Add(farmer);
                                        }
                                        catch { }

                                    }

                                }
                            }
                            catch { }
                        }
                    }
                    else
                    {

                    }

                }
            }
            
            return existingApplications;
        }



        class BSTNode

        {

            public string Word;

            public BSTNode Left, Right;

            public BSTNode(string word)

            {

                Word = word;

                Left = Right = null;

            }

        }

        class BST

        {

            public BSTNode Root;

            public void Insert(string word)

            {

                Root = InsertRec(Root, word);

            }

            private BSTNode InsertRec(BSTNode node, string word)

            {

                if (node == null)

                    return new BSTNode(word);

                int cmp = string.Compare(word, node.Word, StringComparison.OrdinalIgnoreCase);

                if (cmp < 0)

                    node.Left = InsertRec(node.Left, word);

                else if (cmp > 0)

                    node.Right = InsertRec(node.Right, word);

                // Ignore duplicates

                return node;

            }

            public bool Contains(string word)

            {

                return ContainsRec(Root, word);

            }

            private bool ContainsRec(BSTNode node, string word)

            {

                if (node == null)

                    return false;

                int cmp = string.Compare(word, node.Word, StringComparison.OrdinalIgnoreCase);

                if (cmp == 0)

                    return true;

                if (cmp < 0)

                    return ContainsRec(node.Left, word);

                else

                    return ContainsRec(node.Right, word);

            }

        }

        //class Program

        //{

        //    static void Main()

        //    {

        //        string str1 = "the quick brown fox jumps";

        //        string str2 = "fox jumps over the lazy dog quick";

        //        // Build BST with words from str2

        //        string[] words2 = str2.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        //        BST bst = new BST();

        //        foreach (var word in words2)

        //            bst.Insert(word);

        //        // Count matching words from str1 in the BST

        //        string[] words1 = str1.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        //        int matches = 0;

        //        foreach (var word in words1)

        //            if (bst.Contains(word))

        //                matches++;

        //        Console.WriteLine($"Matched words: {matches} out of {words1.Length}");

        //        if (matches > words1.Length / 2)

        //            Console.WriteLine("Most words from str1 are present in str2.");

        //        else

        //            Console.WriteLine("Most words from str1 are NOT present in str2.");

        //    }

        //}


        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportDataTr(string kon,string y, [FromBody] FarmerFormModel form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District != "")
            {
                query += "bm.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "bm.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "bm.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "bm.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "bm.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "bm.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "bm.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "bm.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "bm.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "bm.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }

            //if (chkdrip.Checked == true)
            //{
            //    query += "SCH.drip_irrigation='1' and  ";
            //    queryS += "drip irrigation- Yes";
            //}

            if (form.DistrictOfficer != "")
            {
                query += "SCH.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "SCH.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }

            //if (form.Scheme != "")
            //{
            //    if (form.Scheme == "1")
            //    {
            //        query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07','05','08','09','10')) and ";
            //    }
            //    if (form.Scheme == "2")
            //    {
            //        query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('31')) and ";
            //    }
            //    if (form.Scheme == "3")
            //    {
            //        query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('32')) and ";
            //    }
            //    if (form.Scheme == "4")
            //    {
            //        query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('33')) and ";
            //    }

            //}

            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "')) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "bm.bank_code='" + form.Bank + "' and ";

            }


            DataTable dt = new DataTable();
            List<string> requiredColumns = new List<string> { "district_name", "appl_reg_no", "year_code", "scheme_name_new2526", "component_name_new2526", "sub_component_name_new2526", "crop_item_name_new2526", "Transfered_Uploaded_documents", "uploaded_documents2425", "pstatus" };
            if (y == "22")
            {
                string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
                dt = blog.getbennpbdatacywsfaAllTr22(kon, form.District, query, qjoin, year, kon);
                requiredColumns = new List<string> { "district_name", "appl_reg_no", "year_code", "scheme_name_new2526", "component_name_new2526", "sub_component_name_new2526", "crop_item_name_new2526", "Transfered_Uploaded_documents", "uploaded_documents2223", "pstatus" };
            }
            if (y == "23")
            {
                string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
                 dt = blog.getbennpbdatacywsfaAllTr(kon, form.District, query, qjoin, year, kon);
                requiredColumns = new List<string> { "district_name", "appl_reg_no", "year_code", "scheme_name_new2526", "component_name_new2526", "sub_component_name_new2526", "crop_item_name_new2526", "Transfered_Uploaded_documents", "uploaded_documents2324", "pstatus" };
            }
            else if (y == "24")
            {
                string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
                dt = blog.getbennpbdatacywsfaAllTr24(kon, form.District, query, qjoin, year, kon);
            }

            


            //New Datatable
            DataTable sourceTable = dt;

            // Create a new DataTable with only required columns
            DataTable targetTable = new DataTable();

            foreach (var columnName in requiredColumns)
            {
                if (sourceTable.Columns.Contains(columnName))
                {
                    targetTable.Columns.Add(columnName, sourceTable.Columns[columnName].DataType);
                }
            }

            // Copy rows with only required columns
            foreach (DataRow row in sourceTable.Rows)
            {
                DataRow newRow = targetTable.NewRow();
                foreach (var columnName in requiredColumns)
                {
                    if (sourceTable.Columns.Contains(columnName))
                    {
                        newRow[columnName] = row[columnName];
                    }
                }
                targetTable.Rows.Add(newRow);
            }

            //
            string json = JsonConvert.SerializeObject(targetTable);

            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }


        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> benpc(string kon, string y, [FromBody] FarmerFormModel form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District != "")
            {
                query += "bm.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "bm.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "bm.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "bm.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "bm.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "bm.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "bm.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "bm.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "bm.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "bm.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }

            //if (chkdrip.Checked == true)
            //{
            //    query += "SCH.drip_irrigation='1' and  ";
            //    queryS += "drip irrigation- Yes";
            //}

            if (form.DistrictOfficer != "")
            {
                query += "SCH.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "SCH.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }

            if (form.Scheme != "")
            {
                if (form.Scheme == "1")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07','05','08','09','10')) and ";
                }
                if (form.Scheme == "2")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('31')) and ";
                }
                if (form.Scheme == "3")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('32')) and ";
                }
                if (form.Scheme == "4")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('33')) and ";
                }

            }

            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "')) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "bm.bank_code='" + form.Bank + "' and ";

            }


            DataTable dt = new DataTable();
            List<string> requiredColumns = new List<string> { "district_name", "year_code", "appl_reg_no", "ApplicantName", "RelationName", "Farmer_Details", "Firm_Registered", "Firm_Details","scheme_name", "component", "pstatus" };

                string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
                dt = blog.getbennpbdatacypc(kon, form.District, query, qjoin, year, kon);




            //New Datatable
            DataTable sourceTable = dt;

            // Create a new DataTable with only required columns
            DataTable targetTable = new DataTable();

            foreach (var columnName in requiredColumns)
            {
                if (sourceTable.Columns.Contains(columnName))
                {
                    targetTable.Columns.Add(columnName, sourceTable.Columns[columnName].DataType);
                }
            }

            // Copy rows with only required columns
            foreach (DataRow row in sourceTable.Rows)
            {
                DataRow newRow = targetTable.NewRow();
                foreach (var columnName in requiredColumns)
                {
                    if (sourceTable.Columns.Contains(columnName))
                    {
                        newRow[columnName] = row[columnName];
                    }
                }
                targetTable.Rows.Add(newRow);
            }

            //
            string json = JsonConvert.SerializeObject(targetTable);

            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }




        //DistApproved Applications

        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportDatadist(string kon, [FromBody] FarmerFormModel form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District != "")
            {
                query += "ben.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "ben.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "ben.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "ben.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "ben.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "ben.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "ben.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "ben.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "ben.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "ben.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }


            if (form.DistrictOfficer != "")
            {
                query += "SCH.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "SCH.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }


            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "' or scheme_code in ('01','07'))) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "ben.bank_code='" + form.Bank + "' and ";

            }





            string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
            DataTable dt = blog.getbennpbdatacywsfaAlldistapp(kon, form.District, query, qjoin, year, kon);

            string json = JsonConvert.SerializeObject(dt);

            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }

        //DistApproved Applications

        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportDatastate(string kon, [FromBody] FarmerFormModel form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District != "")
            {
                query += "ben.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "ben.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "ben.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "ben.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "ben.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "ben.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "ben.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "ben.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "ben.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "ben.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }


            if (form.DistrictOfficer != "")
            {
                query += "SCH.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "SCH.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }


            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "' or scheme_code in ('01','07'))) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "ben.bank_code='" + form.Bank + "' and ";

            }





            string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
            DataTable dt = blog.getbennpbdatacywsfaAllstateapp(kon, form.District, query, qjoin, year, kon);

            string json = JsonConvert.SerializeObject(dt);

            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }





        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportDataall(string kon, [FromBody] FarmerFormModel form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District != "")
            {
                query += "ben.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "ben.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "ben.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "ben.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "ben.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "ben.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "ben.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "ben.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "ben.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "ben.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }


            if (form.DistrictOfficer != "")
            {
                query += "SCH.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "SCH.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }


            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "' or scheme_code in ('01','07'))) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "ben.bank_code='" + form.Bank + "' and ";

            }





            string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
            DataTable dt = blog.getbennpbdatacywsfaAlla(kon, form.District, query, qjoin, year, kon);

            string json = JsonConvert.SerializeObject(dt);

            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }



        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportDataschval(string kon, [FromBody] FarmerFormModel form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District != "")
            {
                query += "SCH.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "SCH.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "SCH.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "SCH.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "SCH.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "SCH.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "SCH.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "SCH.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "SCH.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            if (form.Beneficiaryre != "")
            {
                query += "SCH.swdh_name ='" + form.Beneficiaryre + "' and ";

                queryS += "Beneficiary Relation-" + form.Beneficiaryre + ",";
            }
            if (form.Beneficiarymb != "")
            {
                query += "SCH.mobile_no ='" + form.Beneficiarymb + "' and ";
                queryS += "Beneficiary ID-" + form.Beneficiarymb + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "SCH.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }


            if (form.DistrictOfficer != "")
            {
                query += "SCH.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "SCH.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }


            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "' or scheme_code in ('01','07'))) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "ben.bank_code='" + form.Bank + "' and ";

            }


            DataTable dt;
            DataTable myDataTable = new DataTable();
            string json="";

            //string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
            year = samp.getyears(kon);
            if (form.Aadhaar != "" || form.Beneficiarymb != "" || form.BeneficiaryName != "" || form.BeneficiaryNo != "" || form.Beneficiaryre != "")
            {
                if (year.Rows.Count != 0)
                {
                    for (int i = 0; i < year.Rows.Count; i++)
                    {
                        int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                        int yr2 = yr1 + 1;
                        string years = Convert.ToString(yr1) + Convert.ToString(yr2);

                        // dt = blog.getbennpbdatacywsfaAll(kon, form.District, query, qjoin, years, kon);


                        dt = blog.getbennpbdatacy(kon, form.District, form.Block, query, years, kon);

                        try
                        {
                            if (i == 1)
                            {
                                myDataTable = dt.Clone();
                            }

                            foreach (DataRow dr in dt.Rows)
                            {
                                myDataTable.Rows.Add(dr.ItemArray);

                            }

                        }
                        catch { }


                    }
                }
                json = JsonConvert.SerializeObject(myDataTable);


            }
            else 
            {
                json = null;
            }



                 

            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }


        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportDataschvalor(string kon, [FromBody] FarmerFormModel1 form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";

            if (form.District != "")
            {
                query += "ben.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "ben.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "ben.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "ben.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
           
                if (form.gender == 1)
                {
                query += "SCH.objection_check is NULL and SCH.counsel_status_blk ='R' and ";
                
                   
                }
                else 
                {
                query += "SCH.objection_check ='Y' and SCH.counsel_status_blk ='R' and ";
            }
           
            if (form.ExtentRange != "")
            {
                query += "ben.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "ben.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "ben.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "ben.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            if (form.Beneficiaryre != "")
            {
                query += "ben.swdh_name ='" + form.Beneficiaryre + "' and ";

                queryS += "Beneficiary Relation-" + form.Beneficiaryre + ",";
            }
            if (form.Beneficiarymb != "")
            {
                query += "ben.mobile_no ='" + form.Beneficiarymb + "' and ";
                queryS += "Beneficiary ID-" + form.Beneficiarymb + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "ben.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }


            if (form.DistrictOfficer != "")
            {
                query += "ws.adh_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "ws.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }


            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "' or scheme_code in ('01','07'))) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }
            if (form.Photo == true)
            {
                qjoin = "inner Join FileUploadPhoto as fp on fp.appl_reg_no=ben.appl_reg_no inner Join FileUploadDisplay as fd on fd.appl_reg_no=ben.appl_reg_no inner Join FileUploadbank as fb on fb.appl_reg_no=ben.appl_reg_no inner Join FileUploadPPP as fpp on fpp.appl_reg_no=ben.appl_reg_no ";

            }
            if (form.Bank != "")
            {
                query += "ben.bank_code='" + form.Bank + "' and ";

            }




            DataTable dt;
            DataTable myDataTable = new DataTable();
            string json = "";

            string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
    
                 
                    // dt = blog.getbennpbdatacywsfaAll(kon, form.District, query, qjoin, years, kon);


                     dt = blog.getbennpbdatacywsfaAlldistappor(kon, form.District, query, qjoin, year, kon);



                    
               
                json = JsonConvert.SerializeObject(dt);






            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }



        [HttpPost]
        [Route("[action]")]
        public ActionResult<List<FarmerResultModel>> PostReportDataschvalTech(string kon, [FromBody] FarmerFormModel form)
        {
            var results = "";

            string query = "", qjoin = "";

            string queryS = "";
            queryS = "Details of Approved Applications by UIHis Officer : ";
            if (form.District != "")
            {
                query += "ben.district_code='" + form.District + "' and ";
                queryS += "District-" + form.District + ",";
            }
            if (form.Block != "")
            {
                query += "ben.mandal_code='" + form.Block + "' and ";
                queryS += "Mandal-" + form.Block + ",";
            }
            if (form.Year != "")
            {

                queryS += "Year-" + form.Year + ",";
            }

            if (form.Category != "")
            {
                query += "ben.category_code='" + form.Category + "' and ";
                queryS += "Category-" + form.Category + ",";
            }

            if (form.Caste != "")
            {
                query += "ben.caste_code='" + form.Caste + "' and ";
                queryS += "Caste-" + form.Caste + ",";
            }
            if (form.Gender != "")
            {
                query += "ben.gender ='" + form.Gender + "' and ";
                queryS += "Gender-" + form.Gender + ",";
            }
            if (form.ExtentRange != "")
            {
                query += "ben.land_area_own " + form.ExtentRange + " and ";
                queryS += "Land Area-" + form.ExtentRange + ",";
            }
            if (form.Aadhaar != "")
            {
                query += "ben.Aadhaar_no ='" + form.Aadhaar + "' and ";
                queryS += "Aadhaar-" + form.Aadhaar + ",";
            }
            if (form.BeneficiaryName != "")
            {
                query += "ben.applicant_name LIKE '" + form.BeneficiaryName + "' and ";
                queryS += "Beneficiary Name-" + form.BeneficiaryName + ",";
            }
            if (form.BeneficiaryNo != "")
            {
                query += "ben.appl_reg_no ='" + form.BeneficiaryNo + "' and ";
                queryS += "Beneficiary ID-" + form.BeneficiaryNo + ",";
            }
            //////////

            if (form.SoilType != "")
            {
                query += "SCH.soiltype_code='" + form.SoilType + "' and ";
                queryS += "Soil Type-" + form.SoilType + ",";
            }

            if (form.LandType != "")
            {
                query += "SCH.landtype_code='" + form.LandType + "' and ";
                queryS += "Land Type-" + form.LandType + ",";
            }
            if (form.SourceOfIrrigation != "")
            {
                query += "SCH.irrigation_source_code='" + form.SourceOfIrrigation + "' and ";
                queryS += "Source of Irrigation-" + form.SourceOfIrrigation + ",";
            }
            if (form.ApplicantType != "")
            {
                query += "ben.appl_type='" + form.ApplicantType + "' and ";
                queryS += "Applicant Type-" + form.ApplicantType + ",";
            }


            if (form.DistrictOfficer != "")
            {
                query += "ws.reject_officer_code='" + form.DistrictOfficer + "' and  ";
                queryS += "Adh-" + form.DistrictOfficer;
            }
            if (form.BlockOfficer != "")
            {
                string mand, mandals;
                string[] mandls;

                mand = log.getmandals(kon, form.District, form.DistrictOfficer, form.BlockOfficer, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "SCH.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);


                query += "(" + mandals + ")" + " and ";
                queryS += "Block Officer-" + form.BlockOfficer;
            }


            if (form.SubScheme != "")
            {


                if (form.SubScheme == "01")
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where scheme_code in ('01','07')) and ";
                }
                else
                {
                    query = query + " SCH.component_type_code in (Select component_type_code from component_type_master where (scheme_code='" + form.SubScheme + "' or scheme_code in ('01','07'))) and ";
                }


            }

            if (form.ComponentType != "")
            {
                query += " SCH.component_type_code='" + form.ComponentType + "' and ";
                if (form.Component != "")
                {
                    query += "SCH.component_code='" + form.Component + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                    if (form.SubComponent != "")
                    {

                        query += "SCH.sub_component_code='" + form.SubComponent + "' and SCH.component_type_code='" + form.ComponentType + "' and ";

                        if (form.Crop != "")
                        {

                            query += "SCH.crop_item_code='" + form.Crop + "' and SCH.component_type_code='" + form.ComponentType + "' and ";
                        }
                    }
                }
            }


           

            DataTable dt;
            DataTable myDataTable = new DataTable();
            string json = "";

            string year = form.Year + (Convert.ToInt32(form.Year) + 1).ToString();
       
                       //int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                       // int yr2 = yr1 + 1;
                       // string years = Convert.ToString(yr1) + Convert.ToString(yr2);

                        // dt = blog.getbennpbdatacywsfaAll(kon, form.District, query, qjoin, years, kon);


                        dt = blog.getbennpbdatacytech(kon, form.District, form.Block, query, year, kon);





            json = JsonConvert.SerializeObject(dt);


          




            // Return JSON as response
            return Content(json, "application/json");



            // Use form values to fetch records from DB or do processing
            //var results = FetchResultsBasedOnForm(form); // This is your custom logic

            // return Ok(results);

        }






    }
}
