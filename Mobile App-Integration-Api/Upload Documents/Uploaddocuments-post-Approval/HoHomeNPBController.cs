using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;
using System.Reflection.Emit;
using System.Security.Policy;
using UIHis_Hapis_API.Models;
using UIHis_Web_Project;
using UIHisApi.Areas.Farmer_User.Models;
using UIHisApi.Areas.Ho_Activities.Models;
using UIHisApi.Ho_Activities.Models;
using UIHisApi.Models;
using static UIHis_Api.Controllers.AdminApiController;
using static UIHisApi.Areas.Farmer_User.Models.Farmer_Context;
using RegistrationValidator = UIHisApi.Areas.Ho_Activities.Models.RegistrationValidator;

namespace UIHisApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(ValidateJwtTokenAttribute))]
    public class HoHomeNPBController : ControllerBase
    {


        SqlConnection cons;
        private readonly IConfiguration _configuration;
        private hoHomeContext cxt;
        DataTable dt, year, dt0, dt1, dt2, dt3, dt4, dt5, dt6, dt7, dt8, bdt;
        login log;
        councelintimate councildata;
        sample samp;
        string user, unm, chkdata, desig, s1, mandals, tabname, tabsch, mand, tabws, tabnamews;
        int years;
        string[] mandls;
        Bendata bdata;
        GetData _data;
        BeneficiaryOperation objBenFun;
        GetBenData GetBen;
        Filing file;
        BenficiaryBAL BenBal;
        GetBenData Bendata;
        GetData getdata;
        string msg = "";
        BeneficiaryOperation objben;
        Masters mdata;
        Targets target;
        Count cnts;
        Areas.Farmer_User.Models.Bendetails bendetails;
        backlog blog;
        Filing filing;
        Targets objecs;
        BenficiaryBAL bal;
        Est_Int estint;
        private int grows;
        private string aregno = "", rregno = "";

        public HoHomeNPBController(IConfiguration configuration)
        {
            _configuration = configuration;
            cxt = new hoHomeContext(configuration);
            log = new login(configuration);
            councildata = new councelintimate(configuration);
            samp = new(configuration);
            bdata = new(configuration);
            _data = new(configuration);
            objBenFun = new(configuration);
            GetBen = new(configuration);
            file = new Filing(configuration);
            BenBal = new BenficiaryBAL(configuration);
            Bendata = new GetBenData(configuration);
            objben = new BeneficiaryOperation(configuration);
            getdata = new(configuration);
            mdata = new(configuration);
            target = new(configuration);
            cnts = new Count(configuration);
            blog = new backlog(configuration);
            bendetails = new(configuration);
            filing = new(configuration);
            objecs = new Targets(configuration);
            bal = new(configuration);
            estint = new(configuration);

            if (DateTime.Today.Month >= 4)
                years = DateTime.Today.Year;
            else
                years = DateTime.Today.Year - 1;

            s1 = years.ToString().Substring(2, 2);
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<IEnumerable<statemaster_ang>>> GetStateMaster(string kon)
        {

            try
            {
                DataTable dt = samp.getstate(kon);
                var data = StaticFunctions.ConvertDataTableToList(dt);
                return Ok(data);
            }
            catch (Exception ex)
            {
                throw;
            }


        }
        [HttpGet("PageLoad")]
        public IActionResult PageLoad(string statecd, string distcd, string adhdcode, string ho_codeho, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhdcode);
            inputs.Add("ho_code", ho_codeho);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                Ho_Page_Load_Resp resp = cxt.PageLoad(statecd, distcd, adhdcode, ho_codeho, kon);

                if (!resp.Success)
                    return BadRequest(new { Message = !string.IsNullOrWhiteSpace(resp.Message) ? resp.Message : "Something Went Wrong" });

                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ViewDoc_PageLoad")]
        public IActionResult ViewDoc_PageLoad(string statecd, string distcd, string adhdcode, string ho_codeho, string deptcd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhdcode);
            inputs.Add("deptcd", deptcd);
            inputs.Add("ho_code", ho_codeho);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                ViewDoc_Page_Load_Resp resp = cxt.View_doc_PageLoad(statecd, distcd, adhdcode, ho_codeho, deptcd, kon);

                if (!resp.Success)
                    return BadRequest(new { Message = !string.IsNullOrWhiteSpace(resp.Message) ? resp.Message : "Something Went Wrong" });

                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ViewDoc_PageLoadnew")]
        public IActionResult ViewDoc_PageLoadnew(string statecd, string distcd, string adhdcode, string ho_codeho, string deptcd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhdcode);
            inputs.Add("deptcd", deptcd);
            inputs.Add("ho_code", ho_codeho);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                ViewDoc_Page_Load_Resp resp = cxt.View_doc_PageLoadnew(statecd, distcd, adhdcode, ho_codeho, deptcd, kon);

                if (!resp.Success)
                    return BadRequest(new { Message = !string.IsNullOrWhiteSpace(resp.Message) ? resp.Message : "Something Went Wrong" });

                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("OnYearChange_ViewDoc")]
        public IActionResult OnYearChange_ViewDoc(string statecd, string distcd, string adhdcode, string ho_codeho, string selectedyearcd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhdcode);
            inputs.Add("ho_code", ho_codeho);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                ViewDoc_Page_Load_Resp resp = cxt.onYearIndexchange_Viewdoc(statecd, distcd, adhdcode, ho_codeho, selectedyearcd, kon);
                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("OnSchemeChange")]
        public IActionResult On_Scheme_Index_Change(string Scheme_code, string DepartmentCode, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("schemecd", Scheme_code);
            inputs.Add("deptcd", DepartmentCode);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                DataTable ComponentType = cxt.bindComponentType(kon, DepartmentCode, Scheme_code);
                var data = StaticFunctions.ConvertDataTableToList(ComponentType);
                if (data == null)
                {
                    return BadRequest(new { Message = "No Component Type Found" });
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }

        [HttpGet("OnCompTypeChange")]
        public IActionResult On_CompType_Index_Change(string CompTypeCd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("comptypcd", CompTypeCd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                DataTable Components = cxt.GetComponent(kon, CompTypeCd);
                var data = StaticFunctions.ConvertDataTableToList(Components);

                if (data == null)
                {
                    return BadRequest(new { Message = "No Component Type Found" });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }

        [HttpGet("OnCompChange")]
        public IActionResult On_Comp_Index_Change(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string CompTypeCd, string comp, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("comptypcd", CompTypeCd);
            inputs.Add("compcd", comp);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                ViewDoc_Page_Load_Resp resp = cxt.GetDocsData(statecd, distcd, adhcd, ho_code, selectedYear, CompTypeCd, comp, kon);

                if (!resp.Success)
                    return BadRequest(new { Message = !string.IsNullOrWhiteSpace(resp.Message) ? resp.Message : "Something Went Wrong" });

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ShowAllBeneficiares")]
        public IActionResult ShowAllBeneficiares(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                string mand, mandals;
                dt = new DataTable();
                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                year = samp.getyears(kon);
                s1 = !string.IsNullOrEmpty(selectedYear) ? selectedYear : s1;

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                mandals = mandals.Substring(0, mandals.Length - 3);
                tabname = cxt.tablename(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil_new(statecd, distcd, mandals, tabname, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count <= 0)
                    {
                        return BadRequest(new { Message = "No Records For Upload Documents" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Upload Documents" });
                }

                object data = StaticFunctions.ConvertDataTableToList(dt);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occurred" });
            }

        }

        [HttpGet("ViewDoc_SearchBenId")]
        public IActionResult ViewDoc_SearchBenId(string statecd, string distcd, string adhcd, string ho_codeho, string query, string selectedYear, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            string mand = log.getmandals(statecd, distcd, adhcd, ho_codeho, kon);

            mandls = mand.Split(',');
            for (int i = 0; i <= mandls.Length - 1; i++)
            {
                //  mdt = log.getmandal(statecd, distcd,mandls [i].ToString ());
                mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
            }
            mandals = mandals.Substring(0, mandals.Length - 3);
            year = samp.getyears(kon);
            s1 = !string.IsNullOrEmpty(selectedYear) ? selectedYear : s1;

            DataRow[] YearRows = year.Select($"year_code = '{s1}'");
            var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

            string finYear = SelYear[0].YearValue.ToString();

            tabname = cxt.tablename(statecd, distcd, finYear);
            tabnamews = cxt.tablenamews(statecd, distcd, finYear);


            //dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, BenRegno, kon);
            dt = councildata.getapprovedappsforcounsilbenid(statecd, distcd, mandals, tabname, query, kon);
            if (dt != null)
            {
                for (int i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                    dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                }
                if (dt.Rows.Count <= 0)
                {
                    return BadRequest(new { Message = "No Records For Upload Documents" });

                }
            }
            else
            {
                return BadRequest(new { Message = "No Records For Upload Documents" });

            }
            object data = StaticFunctions.ConvertDataTableToList(dt);

            return Ok(data);
        }

        //[HttpGet("ViewDoc_GetDocDetails")]
        //public IActionResult ViewDoc_GetDocDetails(string statecd, string distcd, string benRegno, string kon)
        //{
        //    var inputs = new Dictionary<string, string>();
        //    inputs.Add("statecd", statecd);
        //    inputs.Add("distcd", distcd);
        //    inputs.Add("kon", kon);
        //    var validator = new RegistrationValidator();
        //    bool isValid = validator.ValidateRegistrationInputs(inputs);

        //    if (!isValid)
        //    {
        //        return BadRequest(new { Message = "Invalid inputs" });
        //    }
        //    try
        //    {
        //        string selectedYear = (Convert.ToInt32(benRegno.Substring(1, 2))+1).ToString();
        //        List<DynamicControl> controls = new();
        //        year = samp.getyears(kon);
        //        s1 = !string.IsNullOrEmpty(selectedYear) ? selectedYear : s1;

        //        DataRow[] YearRows = year.Select($"year_code = '{s1}'");
        //        var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

        //        string finYear = SelYear[0].YearValue.ToString();

        //        tabname = cxt.tabnameforbm(statecd, distcd, s1);
        //        string tabnamesch = cxt.tablenameschforViewDoc(statecd, distcd, s1);

        //        DataTable dt1 = bdata.getackdatacomp(benRegno, tabnamesch, s1, kon);

        //        DataTable bdt = bdata.getbenidatasch(benRegno, tabname, tabnamesch, kon);
        //        string Aplicant_name = "";
        //        if (bdt.Rows.Count > 0)
        //        {
        //            Aplicant_name = bdt.Rows[0]["applicant_name"].ToString();

        //            try
        //            {

        //                //get();
        //                string compCd = dt1.Rows[0]["comp"].ToString();
        //                controls = cxt.CreateDynamicControls(benRegno, selectedYear, compCd, kon);

        //                var resp = new
        //                {
        //                    fileDetails = controls,
        //                    Component = StaticFunctions.ConvertDataTableToList(dt1),
        //                    applicantname = Aplicant_name,
        //                    FinYear = finYear
        //                };
        //                return Ok(resp);

        //            }
        //            catch
        //            {

        //            }

        //        }
        //        else { bdt = bdata.getbenidatasch(benRegno, tabname, kon); }

        //        var resp1 = new
        //        {
        //            fileDetails = controls,
        //            Component = StaticFunctions.ConvertDataTableToList(dt1),
        //            applicantname = Aplicant_name,
        //            FinYear = finYear
        //        };
        //        return Ok(resp1);
        //    }
        //    catch (Exception)
        //    {
        //        return BadRequest(new { Message = "Interal Error Occured" });
        //    }
        //}

        [HttpGet("ViewDoc_GetDocDetailssch")]
        public IActionResult ViewDoc_GetDocDetailssch(string statecd, string distcd, string benRegno, string choice, string kon,string comp )
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                string selectedYear = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
                List<DynamicControl> controls = new();
                year = samp.getyears(kon);
                s1 = !string.IsNullOrEmpty(selectedYear) ? selectedYear : s1;

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                tabname = cxt.tabnameforbm(statecd, distcd, s1);
                string tabnamesch = cxt.tablenameschforViewDoc(statecd, distcd, s1);

                DataTable dt1 = bdata.getackdatacomp(benRegno, tabnamesch, s1, kon);

                DataTable bdt = bdata.getbenidatasch(benRegno, tabname, tabnamesch, kon);
                string Aplicant_name = "";
                if (bdt.Rows.Count > 0)
                {
                    Aplicant_name = bdt.Rows[0]["applicant_name"].ToString();

                    try
                    {

                        //get();
                        string compCd = comp.Substring(0,8);
                        controls = cxt.CreateDynamicControls(benRegno, selectedYear, compCd, kon, choice);

                        var resp = new
                        {
                            fileDetails = controls,
                            Component = StaticFunctions.ConvertDataTableToList(dt1),
                            applicantname = Aplicant_name,
                            FinYear = finYear
                        };
                        return Ok(resp);

                    }
                    catch
                    {

                    }

                }
                else
                {
                    bdt = bdata.getbenidatasch(benRegno, tabname, kon);

                    try
                    {
                        controls = cxt.CreateDynamicControls(benRegno, selectedYear, "", kon, choice);

                        var resp = new
                        {
                            fileDetails = controls,
                            Component = StaticFunctions.ConvertDataTableToList(bdt),
                            applicantname = Aplicant_name,
                            FinYear = finYear
                        };
                        return Ok(resp);

                    }
                    catch
                    {

                    }
                }

                var resp1 = new
                {
                    fileDetails = controls,
                    Component = StaticFunctions.ConvertDataTableToList(dt1),
                    applicantname = Aplicant_name,
                    FinYear = finYear
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Interal Error Occured" });
            }
        }



        [HttpGet("ViewDoc_GetDocDetailsschsig")]
        public IActionResult ViewDoc_GetDocDetailsschsig(string statecd, string distcd, string benRegno, string choice, string kon, string comp)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                string selectedYear = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
                List<DynamicControl> controls = new();
                year = samp.getyears(kon);
                s1 = !string.IsNullOrEmpty(selectedYear) ? selectedYear : s1;

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                tabname = cxt.tabnameforbm(statecd, distcd, s1);
                string tabnamesch = cxt.tablenameschforViewDoc(statecd, distcd, s1);

                DataTable dt1 = bdata.getackdatacompsig(benRegno, tabnamesch, s1, comp, kon);

                DataTable bdt = bdata.getbenidatasch(benRegno, tabname, tabnamesch, kon);
                string Aplicant_name = "";
                if (bdt.Rows.Count > 0)
                {
                    Aplicant_name = bdt.Rows[0]["applicant_name"].ToString();

                    try
                    {

                        //get();
                        string compCd = comp.Substring(0, 8);
                        controls = cxt.CreateDynamicControls(benRegno, selectedYear, compCd, kon, choice);

                        var resp = new
                        {
                            fileDetails = controls,
                            Component = StaticFunctions.ConvertDataTableToList(dt1),
                            applicantname = Aplicant_name,
                            FinYear = finYear
                        };
                        return Ok(resp);

                    }
                    catch
                    {

                    }

                }
                else
                {
                    bdt = bdata.getbenidatasch(benRegno, tabname, kon);

                    try
                    {
                        controls = cxt.CreateDynamicControls(benRegno, selectedYear, "", kon, choice);

                        var resp = new
                        {
                            fileDetails = controls,
                            Component = StaticFunctions.ConvertDataTableToList(bdt),
                            applicantname = Aplicant_name,
                            FinYear = finYear
                        };
                        return Ok(resp);

                    }
                    catch
                    {

                    }
                }

                var resp1 = new
                {
                    fileDetails = controls,
                    Component = StaticFunctions.ConvertDataTableToList(dt1),
                    applicantname = Aplicant_name,
                    FinYear = finYear
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Interal Error Occured" });
            }
        }




        [HttpGet("ViewDoc_GetDocDetails")]
        public IActionResult ViewDoc_GetDocDetails(string statecd, string distcd, string benRegno, string choice, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                string selectedYear = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
                List<DynamicControl> controls = new();
                year = samp.getyears(kon);
                s1 = !string.IsNullOrEmpty(selectedYear) ? selectedYear : s1;

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                tabname = cxt.tabnameforbm(statecd, distcd, s1);
                string tabnamesch = cxt.tablenameschforViewDoc(statecd, distcd, s1);

                DataTable dt1 = bdata.getackdatacomp(benRegno, tabnamesch, s1, kon);

                DataTable bdt = bdata.getbenidatasch(benRegno, tabname, tabnamesch, kon);
                string Aplicant_name = "";
                if (bdt.Rows.Count > 0)
                {
                    Aplicant_name = bdt.Rows[0]["applicant_name"].ToString();

                    try
                    {

                        //get();
                        string compCd = dt1.Rows[0]["comp"].ToString();
                        controls = cxt.CreateDynamicControls(benRegno, selectedYear, compCd, kon, choice);

                        var resp = new
                        {
                            fileDetails = controls,
                            Component = StaticFunctions.ConvertDataTableToList(dt1),
                            applicantname = Aplicant_name,
                            FinYear = finYear
                        };
                        return Ok(resp);

                    }
                    catch
                    {

                    }

                }
                else
                {
                    bdt = bdata.getbenidatasch(benRegno, tabname, kon);

                    try
                    {
                        controls = cxt.CreateDynamicControls(benRegno, selectedYear, "", kon, choice);

                        var resp = new
                        {
                            fileDetails = controls,
                            Component = StaticFunctions.ConvertDataTableToList(bdt),
                            applicantname = Aplicant_name,
                            FinYear = finYear
                        };
                        return Ok(resp);

                    }
                    catch
                    {

                    }
                }

                var resp1 = new
                {
                    fileDetails = controls,
                    Component = StaticFunctions.ConvertDataTableToList(dt1),
                    applicantname = Aplicant_name,
                    FinYear = finYear
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Interal Error Occured" });
            }
        }

        [HttpGet("GetDocBytes")]
        public IActionResult GetDocbytes(string benRegNo, string selectedYear, string fileName, string dcomp, string kon)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(fileName))
                    return BadRequest(new { Message = "Please Select File" });

                tabname = fileName.Trim();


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


        [HttpGet("GetDocBytess")]
        public IActionResult GetDocbytess(string benRegNo, string selectedYear, string fileName, string dcomp, string kon)
        {

            try
            {
                if (string.IsNullOrWhiteSpace(fileName))
                    return BadRequest(new { Message = "Please Select File" });

                tabname = fileName.Trim();


                DataTable dts = samp.GetFiles_all_schs(benRegNo, tabname, dcomp.Substring(0, 2), dcomp.Substring(2, 2), dcomp.Substring(4, 2), dcomp.Substring(6, 2), kon, selectedYear);
                if (dts == null)
                {
                    dts = samp.GetFiles_alls(benRegNo, tabname, kon, selectedYear);
                }
                try
                {
                    if (dts.Rows.Count == 0)
                    {
                        dts = samp.GetFiles_alls(benRegNo, tabname, kon, selectedYear);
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
                return BadRequest(new { Message = "No Documents" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal error occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_Appverification_PageLoad")]
        public IActionResult AppVerification(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("deptcd", deptcd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = new DataTable();
                dtCompType = _data.getddlist("Comptype", kon);
                if (dtCompType.Rows.Count > 0)
                {
                    //ddlcomptype.DataSource = dtCompType;
                }


                int s2 = Convert.ToInt32(s1) + 1;
                //Session["yearcds"] = SelectedYear.ToString() + s2.ToString();

                dt = GetBen.getbendatahov(distcd, adhcd, ho_code, finYear, kon);

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        if (kon == "08" || kon == "34")
                        {

                            //foreach (GridViewRow row in GridView1.Rows)
                            //    row.Enabled = false;
                            //GridView1.Rows[0].Enabled = true;
                        }

                        if (kon == "02")
                        {
                            //txtdocs.Text = "ROR Copy,Pattadar Passbook, Bank Passbook, Aadhar Card";
                        }
                        var response = new
                        {
                            dt1 = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year)
                        };

                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            dt1 = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Approval"
                        };

                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        dt1 = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        StateInfo = stateInfo,
                        DistrictInfo = DistrictName,
                        Years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Approval"
                    };

                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }




        [HttpGet("AV_OnSchemeChange")]
        public IActionResult Av_OnSchemchange(string selectedSchemecd, string kon)
        {
            try
            {
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(selectedSchemecd, kon);
                try
                {
                    if (kon != "14")
                    {
                        //ddl_scheme1.Items.FindByValue("07").Enabled = false;
                    }
                }
                catch { }
                var resp = new
                {
                    SubScheme = StaticFunctions.ConvertDataTableToList(Sche1),
                };
                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_SubScheme_SelectedIndexChanged")]
        public IActionResult SubScheme_SelectedIndexChanged(string statecd, string distcd, string adhcd, string ho_code, string selectedSubSchemecd, string SelectedYear, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {

                DataTable dtCompType = new DataTable();

                dtCompType = objBenFun.GetComponentType(kon);


                dtCompType = samp.getcompstypesstate("01", selectedSubSchemecd, SelectedYear, kon);

                if (dtCompType.Rows.Count > 0)
                {
                    object ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType);

                    DataTable dt = cxt.load_AppVerification_data("", statecd, distcd, adhcd, ho_code, selectedSubSchemecd, "", "", "", "", SelectedYear, kon);

                    object objData = Empty;

                    if (dt.Rows.Count > 0)
                    {
                        objData = StaticFunctions.ConvertDataTableToList(dt);
                    }

                    var resp = new
                    {
                        CompType = ComponentType,
                        dt = objData
                    };
                    return Ok(resp);
                }

                return BadRequest(new { Message = "No Components Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Comptype_SelectedIndexChanged")]
        public IActionResult AV_Comptype_SelectedIndexChanged(string compTypecd, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                DataTable dtComponent = new DataTable();

                dtComponent = _data.getddlist("Comp", kon);

                var resp = new
                {
                    Componenets = StaticFunctions.ConvertDataTableToList(dtComponent),
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Component_SelectedIndexChanged")]
        public IActionResult AV_Component_SelectedIndexChanged(string compcd, string compTypecd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;

                DataTable dtSubcomp = _data.getddlist("Subcomp", kon);

                var resp = new
                {
                    Subcomponents = StaticFunctions.ConvertDataTableToList(dtSubcomp)
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Sub_Component_SelectedIndexChanged")]
        public IActionResult AV_Sub_Component_SelectedIndexChanged(string statecd, string distcd, string adhcd, string ho_code, string subschemcd, string subCompcd, string compcd, string compTypecd, string selectedYearcd, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("subcompcd", subCompcd);
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;

                DataTable dtCrop = _data.getddlist("Crop", kon);

                if (dtCrop.Rows.Count > 0)
                {
                    object dtCropobj = StaticFunctions.ConvertDataTableToList(dtCrop);
                    DataTable dt = cxt.load_AppVerification_data("", statecd, distcd, adhcd, ho_code, subschemcd, compTypecd, compcd, subCompcd, "", selectedYearcd, kon);

                    if (dt == null)
                    {
                        var resp2 = new
                        {
                            CropItems = dtCropobj,
                            dt = Empty
                        };
                        return Ok(resp2);
                    }


                    if (dt.Rows.Count > 0)
                    {
                        object data = StaticFunctions.ConvertDataTableToList(dt);
                        var resp1 = new
                        {
                            CropItems = dtCropobj,
                            dt = data
                        };
                        return Ok(resp1);
                    }

                    var resp = new
                    {
                        CropItems = dtCropobj,
                        dt = Empty
                    };
                    return Ok(resp);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Crop_Item_SelectedIndexChanged")]
        public IActionResult AV_Crop_Item_SelectedIndexChanged(string statecd, string distcd, string adhcd, string ho_code, string subschemcd, string subCompcd, string compcd, string compTypecd, string cropItemcd, string selectedYearcd, string kon)
        {

            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("subcompcd", subCompcd);
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("cropcd", cropItemcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;


                DataTable dt = cxt.load_AppVerification_data("", statecd, distcd, adhcd, ho_code, subschemcd, compTypecd, compcd, subCompcd, cropItemcd, selectedYearcd, kon);

                if (dt == null)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp = new
                    {
                        dt = data
                    };
                    return Ok(resp);
                }

                if (dt.Rows.Count > 0)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp1 = new
                    {
                        dt = data
                    };
                    return Ok(resp1);
                }

                return BadRequest(new { Message = "No Records Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_year_SelectedIndexChanged")]
        public IActionResult AV_year_SelectedIndexChanged(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {

                DataTable dt = cxt.load_AppVerification_data("", statecd, distcd, adhcd, ho_code, "", "", "", "", "", selectedYear, kon);

                if (dt.Rows.Count > 0)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp1 = new
                    {
                        dt = data
                    };
                    return Ok(resp1);
                }

                return BadRequest(new { Message = "No Records Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("AV_Search_Beneficiary")]
        public IActionResult AV_Search_Beneficiary([FromBody] AV_Search_Ben_Req req, [FromQuery] string kon)
        {
            try
            {
                char delimiter = req.Date_of_Applications.Contains("-") ? '-' : '/';
                string[] dates = req.Date_of_Applications.Split(delimiter);
                string strwhere = "";

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{req.Selectedyearcd}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                if (!string.IsNullOrWhiteSpace(req.statecd))
                {
                    strwhere = strwhere + "npb.state_code='" + req.statecd + "' and ";

                }
                if (!string.IsNullOrWhiteSpace(req.Name_Of_Beneficiary))
                {

                    strwhere = strwhere + "(npb.applicant_name LIKE '%" + req.Name_Of_Beneficiary + "%')  and ";
                }

                if (!string.IsNullOrWhiteSpace(req.Beneficiary_ID))
                {

                    strwhere = strwhere + "npb.appl_reg_no= '" + req.Beneficiary_ID + "'  and ";
                }

                if (!string.IsNullOrWhiteSpace(req.Date_of_Applications))
                {
                    try
                    {
                        strwhere = strwhere + "((npb.date_appl = '" + dates[0].TrimStart('0') + "/" + dates[1].TrimStart('0') + "/" + dates[2] + "' or npb.date_appl = '" + dates[1].TrimStart('0') + "/" + dates[0].TrimStart('0') + "/" + dates[2] + "') or (npb.date_appl='" + req.Date_of_Applications + "')) and ";
                    }
                    catch
                    {
                        string[] dates1 = req.Date_of_Applications.Split('-');
                        strwhere = strwhere + "((npb.date_appl = '" + dates1[0].TrimStart('0') + "-" + dates1[1].TrimStart('0') + "-" + dates1[2] + "' or npb.date_appl = '" + dates1[1].TrimStart('0') + "-" + dates1[0].TrimStart('0') + "-" + dates1[2] + "') or (npb.date_appl='" + req.Date_of_Applications + "')) and ";

                    }
                }
                if (!string.IsNullOrWhiteSpace(req.Date_Applications_Filed))
                {
                    strwhere = strwhere + "npb.Date = '" + req.Date_Applications_Filed + "' and ";
                }
                if (!string.IsNullOrWhiteSpace(req.from_Time) && !string.IsNullOrWhiteSpace(req.to_Time))
                {
                    // Assuming from_Time and to_Time are in the format "HH:mm"
                    string fromTime = req.from_Time + ":00"; // Add seconds
                    string toTime = req.to_Time + ":00";     // Add seconds

                    strwhere += $"(npb.Time BETWEEN '{fromTime}' AND '{toTime}') AND ";
                }
                else if (!string.IsNullOrWhiteSpace(req.from_Time))
                {
                    string fromTime = req.from_Time + ":00"; // Add seconds
                    strwhere += $"npb.Time = '{fromTime}' AND ";
                }

                try
                {
                    strwhere = strwhere.Substring(0, strwhere.Length - 4);
                }
                catch
                {
                }

                dt = GetBen.getbendatahovc(req.distcd, req.adhcd, req.ho_code, strwhere, finYear, kon);

                if (dt == null)
                    return BadRequest(new { Message = "No Records found" });

                object data = StaticFunctions.ConvertDataTableToList(dt);

                if (data == null)
                    return BadRequest(new { Message = "No Records found" });

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }


        [HttpPost("AV_Submit_Data_Drop")]
        public IActionResult AV_Submit_DataDrop([FromBody] AV_Submit_Req req, [FromQuery] string kon, [FromQuery] int row)
        {
            try
            {
                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                cxt.assignAvSubmit(req);


                if (!string.IsNullOrWhiteSpace(req.Date_OF_Counsiling))
                {
                    tabname = GetBen.tablename(req.statecd, req.distcd, finYear);


                    string lnk;

                    try
                    {



                        //try
                        //    {
                        //        if (kon == "08" || kon == "34")
                        //        {
                        //            DataTable bdt1 = bdata.getbenidata_sms(data.benregNo, tabname, kon);

                        //            if (bdt1.Rows.Count > 0)
                        //            {
                        //                cxt.BroadcastSMS(bdt1.Rows[0]["mobile_no"].ToString(), "1207165718380952492", "आपका आवेदन संख्या " + bdt1.Rows[0]["appl_reg_no"].ToString() + "को दस्तावेज की कमी/योग्य नहीं/अन्य कारणों से खारिज कर दिया गया है।HSHDA");
                        //            }
                        //        }

                        //    }
                        //    catch { }
                        rregno = rregno + " or appl_reg_no='" + req.TableData[row].benregNo + "'";

                        string rn = req.TableData[row].benregNo;
                        string commpcode = req.TableData[row].compcode;


                        string tab_sch = "UIHis_sch" + req.selectedYear + (Convert.ToInt32(req.selectedYear) + 1);

                        string sqlstring = "update " + tab_sch + " set appl_reg_no='B'+appl_reg_no where appl_reg_no='" + rn + "' and component_type_code='" + commpcode.Substring(0, 2) + "' and component_code='" + commpcode.Substring(2, 2) + "' and sub_component_code='" + commpcode.Substring(4, 2) + "' and crop_item_code='" + commpcode.Substring(6, 2) + "' ";
                        string result = file.updateanydata(sqlstring, kon);


                    }
                    catch { }


                    string arno = "";
                    if (aregno != "")
                    {

                        councildata.DOCS = req.DocsToBring;
                        councildata.VENUE = req.venue;
                        councildata.TOC = req.Timings;
                        councildata.Date = Convert.ToDateTime(req.Date_OF_Counsiling);

                        councildata.Hocd = req.ho_code;
                        councildata.Adhcd = req.adhcd;
                        councildata.RMKS = req.remarks;

                        arno = aregno.Remove(0, 3);



                        councildata.updatecouseladata(arno, tabname, kon);
                        return Ok(new { Message = "Records Updated" });
                    }
                    string rrno = "";
                    if (rregno != "")
                    {

                        councildata.Hocd = req.ho_code;
                        councildata.Adhcd = req.adhcd;
                        councildata.RMKS1 = req.resonIfRejected;


                        rrno = rregno.Remove(0, 3);
                        councildata.updatecounselrdata(rrno, tabname, kon);
                        return Ok(new { Message = "Data Droped Successfully" });
                    }




                    if (aregno == "" && rregno == "")
                    {
                        return BadRequest(new { Message = "Accept / Reject is Not Selected" });
                    }
                    return BadRequest(new { Message = "Try Again Later" });
                }
                else
                {
                    return BadRequest(new { Message = "Select Date" });
                }
            }
            catch
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }

        }

        [HttpPost("AV_Submit_Data")]
        public IActionResult AV_Submit_Data([FromBody] AV_Submit_Req req, [FromQuery] string kon)
        {
            try
            {
                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                cxt.assignAvSubmit(req);


                if (!string.IsNullOrWhiteSpace(req.Date_OF_Counsiling))
                {
                    tabname = GetBen.tablename(req.statecd, req.distcd, finYear);

                    foreach (var data in req.TableData)
                    {
                        if (!data.Accept && !data.reject)
                            continue;

                        string lnk;

                        try
                        {

                            int row;
                            if (data.Accept)
                            {
                                aregno = aregno + " or appl_reg_no='" + data.benregNo + "'";

                                string rn = data.benregNo;
                                string rmk = data.objection;
                                string commpcode = data.compcode;

                                String TM1 = req.Timings;
                                string tab_sch = "UIHis_sch" + req.selectedYear + (Convert.ToInt32(req.selectedYear) + 1);
                                string sqlstring = "update " + tab_sch + " set counsel_status_blk='Y',counsel_status_dis=NULL,counsel_rmk_blk='" + req.remarks + "' ,counsel_date_blk=getdate(), counsel_place='" + req.venue + "', counsel_docs='" + req.DocsToBring + "',counsel_time='" + TM1 + "' where appl_reg_no='" + rn + "' and component_type_code='" + commpcode.Substring(0, 2) + "' and component_code='" + commpcode.Substring(2, 2) + "' and sub_component_code='" + commpcode.Substring(4, 2) + "' and crop_item_code='" + commpcode.Substring(6, 2) + "' ";
                                string result = file.updateanydata(sqlstring, kon);
                            }
                            if (data.reject && (data.Object == false))
                            {
                                try
                                {
                                    if (kon == "08" || kon == "34")
                                    {
                                        DataTable bdt1 = bdata.getbenidata_sms(data.benregNo, tabname, kon);

                                        if (bdt1.Rows.Count > 0)
                                        {
                                            cxt.BroadcastSMS(bdt1.Rows[0]["mobile_no"].ToString(), "1207165718380952492", "आपका आवेदन संख्या " + bdt1.Rows[0]["appl_reg_no"].ToString() + "को दस्तावेज की कमी/योग्य नहीं/अन्य कारणों से खारिज कर दिया गया है।HSHDA");
                                        }
                                    }

                                }
                                catch { }
                                rregno = rregno + " or appl_reg_no='" + data.benregNo + "'";

                                string rn = data.benregNo;
                                string commpcode = data.compcode;

                                String TM1 = req.Timings;

                                string tab_sch = "UIHis_sch" + req.selectedYear + (Convert.ToInt32(req.selectedYear) + 1);

                                string sqlstring = "update " + tab_sch + " set counsel_status_blk='R',counsel_rmk_blk='" + req.resonIfRejected + "' ,counsel_date_blk=getdate() where appl_reg_no='" + rn + "' and component_type_code='" + commpcode.Substring(0, 2) + "' and component_code='" + commpcode.Substring(2, 2) + "' and sub_component_code='" + commpcode.Substring(4, 2) + "' and crop_item_code='" + commpcode.Substring(6, 2) + "' ";
                                string result = file.updateanydata(sqlstring, kon);
                            }
                            if (data.Object && data.reject)
                            {
                                aregno = aregno + " or appl_reg_no='" + data.benregNo + "'";

                                string rn = data.benregNo;
                                string rmk = data.objection;
                                string commpcode = data.compcode;

                                String TM1 = req.Timings;
                                string tab_sch = "UIHis_sch" + req.selectedYear + (Convert.ToInt32(req.selectedYear) + 1);
                                string sqlstring = "update " + tab_sch + " set objection_check='Y',counsel_status_blk='R',objection_remarks='" + rmk + "' ,objection_date=getdate() where appl_reg_no='" + rn + "' and component_type_code='" + commpcode.Substring(0, 2) + "' and component_code='" + commpcode.Substring(2, 2) + "' and sub_component_code='" + commpcode.Substring(4, 2) + "' and crop_item_code='" + commpcode.Substring(6, 2) + "' ";
                                string result = file.updateanydata(sqlstring, kon);
                            }
                        }
                        catch { }


                        string arno = "";
                        if (aregno != "")
                        {

                            councildata.DOCS = req.DocsToBring;
                            councildata.VENUE = req.venue;
                            councildata.TOC = req.Timings;
                            councildata.Date = Convert.ToDateTime(req.Date_OF_Counsiling);

                            councildata.Hocd = req.ho_code;
                            councildata.Adhcd = req.adhcd;
                            councildata.RMKS = req.remarks;

                            arno = aregno.Remove(0, 3);



                            councildata.updatecouseladata(arno, tabname, kon);
                            return Ok(new { Message = "Records Updated" });
                        }
                        string rrno = "";
                        if (rregno != "")
                        {

                            councildata.Hocd = req.ho_code;
                            councildata.Adhcd = req.adhcd;
                            councildata.RMKS1 = req.resonIfRejected;


                            rrno = rregno.Remove(0, 3);
                            councildata.updatecounselrdata(rrno, tabname, kon);
                            return Ok(new { Message = "Data Added Successfully" });
                        }
                    }



                    if (aregno == "" && rregno == "")
                    {
                        return BadRequest(new { Message = "Accept / Reject is Not Selected" });
                    }
                    return BadRequest(new { Message = "Try Again Later" });
                }
                else
                {
                    return BadRequest(new { Message = "Select Date" });
                }
            }
            catch
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }

        }


        [HttpPost("AV_Submit_Datarej")]
        public IActionResult AV_Submit_Datarej([FromBody] AV_Submit_Req req, [FromQuery] string kon)
        {
            try
            {
                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                cxt.assignAvSubmit(req);


                if (!string.IsNullOrWhiteSpace(req.Date_OF_Counsiling))
                {
                    tabname = GetBen.tablename(req.statecd, req.distcd, finYear);

                    foreach (var data in req.TableData)
                    {
                        if (!data.Accept && !data.reject)
                            continue;

                        string lnk;

                        try
                        {

                            int row;
                            if (data.Accept)
                            {
                                aregno = aregno + " or appl_reg_no='" + data.benregNo + "'";

                                string rn = data.benregNo;
                                string rmk = data.objection;
                                string commpcode = data.compcode;

                                String TM1 = req.Timings;
                                string tab_sch = "UIHis_sch" + req.selectedYear + (Convert.ToInt32(req.selectedYear) + 1);
                                string sqlstring = "update " + tab_sch + " set counsel_status_blk='Y',counsel_status_dis=NULL,counsel_rmk_blk='" + req.remarks + "' ,counsel_date_blk=getdate(), counsel_place='" + req.venue + "', counsel_docs='" + req.DocsToBring + "',counsel_time='" + TM1 + "',accept_reject_flag='True',accept_reject_date=getdate(),accept_remarks='"+ req.remarks + "' where appl_reg_no='" + rn + "' and component_type_code='" + commpcode.Substring(0, 2) + "' and component_code='" + commpcode.Substring(2, 2) + "' and sub_component_code='" + commpcode.Substring(4, 2) + "' and crop_item_code='" + commpcode.Substring(6, 2) + "' ";
                                string result = file.updateanydata(sqlstring, kon);
                            }
                            if (data.reject && (data.Object == false))
                            {
                                try
                                {
                                    if (kon == "08" || kon == "34")
                                    {
                                        DataTable bdt1 = bdata.getbenidata_sms(data.benregNo, tabname, kon);

                                        if (bdt1.Rows.Count > 0)
                                        {
                                            cxt.BroadcastSMS(bdt1.Rows[0]["mobile_no"].ToString(), "1207165718380952492", "आपका आवेदन संख्या " + bdt1.Rows[0]["appl_reg_no"].ToString() + "को दस्तावेज की कमी/योग्य नहीं/अन्य कारणों से खारिज कर दिया गया है।HSHDA");
                                        }
                                    }

                                }
                                catch { }
                                rregno = rregno + " or appl_reg_no='" + data.benregNo + "'";

                                string rn = data.benregNo;
                                string commpcode = data.compcode;

                                String TM1 = req.Timings;

                                string tab_sch = "UIHis_sch" + req.selectedYear + (Convert.ToInt32(req.selectedYear) + 1);

                                string sqlstring = "update " + tab_sch + " set counsel_status_blk='R',counsel_rmk_blk='" + req.resonIfRejected + "' ,counsel_date_blk=getdate() where appl_reg_no='" + rn + "' and component_type_code='" + commpcode.Substring(0, 2) + "' and component_code='" + commpcode.Substring(2, 2) + "' and sub_component_code='" + commpcode.Substring(4, 2) + "' and crop_item_code='" + commpcode.Substring(6, 2) + "' ";
                                string result = file.updateanydata(sqlstring, kon);
                            }
                            if (data.Object && data.reject)
                            {
                                aregno = aregno + " or appl_reg_no='" + data.benregNo + "'";

                                string rn = data.benregNo;
                                string rmk = data.objection;
                                string commpcode = data.compcode;

                                String TM1 = req.Timings;
                                string tab_sch = "UIHis_sch" + req.selectedYear + (Convert.ToInt32(req.selectedYear) + 1);
                                string sqlstring = "update " + tab_sch + " set objection_check='Y',counsel_status_blk='R',objection_remarks='" + rmk + "' ,objection_date=getdate() where appl_reg_no='" + rn + "' and component_type_code='" + commpcode.Substring(0, 2) + "' and component_code='" + commpcode.Substring(2, 2) + "' and sub_component_code='" + commpcode.Substring(4, 2) + "' and crop_item_code='" + commpcode.Substring(6, 2) + "' ";
                                string result = file.updateanydata(sqlstring, kon);
                            }
                        }
                        catch { }


                        string arno = "";
                        if (aregno != "")
                        {

                            councildata.DOCS = req.DocsToBring;
                            councildata.VENUE = req.venue;
                            councildata.TOC = req.Timings;
                            councildata.Date = Convert.ToDateTime(req.Date_OF_Counsiling);

                            councildata.Hocd = req.ho_code;
                            councildata.Adhcd = req.adhcd;
                            councildata.RMKS = req.remarks;

                            arno = aregno.Remove(0, 3);



                            councildata.updatecouseladata(arno, tabname, kon);
                            return Ok(new { Message = "Records Updated" });
                        }
                        string rrno = "";
                        if (rregno != "")
                        {

                            councildata.Hocd = req.ho_code;
                            councildata.Adhcd = req.adhcd;
                            councildata.RMKS1 = req.resonIfRejected;


                            rrno = rregno.Remove(0, 3);
                            councildata.updatecounselrdata(rrno, tabname, kon);
                            return Ok(new { Message = "Data Added Successfully" });
                        }
                    }



                    if (aregno == "" && rregno == "")
                    {
                        return BadRequest(new { Message = "Accept / Reject is Not Selected" });
                    }
                    return BadRequest(new { Message = "Try Again Later" });
                }
                else
                {
                    return BadRequest(new { Message = "Select Date" });
                }
            }
            catch
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }

        }


        [HttpGet("Hos_AdminSanction_TechApprove_PageLoad")]
        public IActionResult AdminSanction_TechApprove(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            dt = new DataTable();
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = new DataTable();
                dtCompType = _data.getddlist("Comptype", kon);
                if (dtCompType.Rows.Count > 0)
                {
                    //ddlcomptype.DataSource = dtCompType;
                }


                int s2 = Convert.ToInt32(s1) + 1;
                //Session["yearcds"] = SelectedYear.ToString() + s2.ToString();

                dt = GetBen.getbendatahov_asc(distcd, adhcd, ho_code, finYear, kon);

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        if (kon == "08" || kon == "34")
                        {

                            //foreach (GridViewRow row in GridView1.Rows)
                            //    row.Enabled = false;
                            //GridView1.Rows[0].Enabled = true;
                        }

                        if (kon == "02")
                        {
                            //txtdocs.Text = "ROR Copy,Pattadar Passbook, Bank Passbook, Aadhar Card";
                        }
                        var response = new
                        {
                            dt1 = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year)
                        };

                        return Ok(response);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Approval" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Approval" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ATA_OnSchemeChange")]
        public IActionResult TA_OnSchemchange(string selectedSchemecd, string kon)
        {
            try
            {
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(selectedSchemecd, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();
                try
                {
                    if (kon != "14")
                    {
                        //ddl_scheme1.Items.FindByValue("07").Enabled = false;
                    }
                }
                catch { }
                var resp = new
                {
                    SubScheme = StaticFunctions.ConvertDataTableToList(Sche1),
                };
                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ATA_SubScheme_SelectedIndexChanged")]
        public IActionResult ATA_SubScheme_SelectedIndexChanged(string statecd, string distcd, string adhcd, string ho_code, string selectedSubSchemecd, string SelectedYear, string kon)
        {
            try
            {

                DataTable dtCompType = new DataTable();

                dtCompType = objBenFun.GetComponentType(kon);

                dtCompType = samp.getcompstypesstate("01", selectedSubSchemecd, SelectedYear, kon);

                if (dtCompType.Rows.Count > 0)
                {
                    object ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType);

                    DataTable dt = cxt.load_TechnicalApproval_data("", statecd, distcd, adhcd, ho_code, "", "", "", "", kon);

                    object objData = Empty;

                    if (dt.Rows.Count > 0)
                    {
                        objData = StaticFunctions.ConvertDataTableToList(dt);
                    }

                    var resp = new
                    {
                        CompType = ComponentType,
                        dt = objData
                    };
                    return Ok(resp);
                }

                return BadRequest(new { Message = "No Components Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ATA_Comptype_SelectedIndexChanged")]
        public IActionResult ATA_Comptype_SelectedIndexChanged(string compTypecd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                DataTable dtComponent = new DataTable();

                dtComponent = _data.getddlist("Comp", kon);

                var resp = new
                {
                    Componenets = StaticFunctions.ConvertDataTableToList(dtComponent),
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ATA_Component_SelectedIndexChanged")]
        public IActionResult ATA_Component_SelectedIndexChanged(string compcd, string compTypecd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;

                DataTable dtSubcomp = _data.getddlist("Subcomp", kon);

                var resp = new
                {
                    Subcomponents = StaticFunctions.ConvertDataTableToList(dtSubcomp),
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ATA_Sub_Component_SelectedIndexChanged")]
        public IActionResult ATA_Sub_Component_SelectedIndexChanged(string statcd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;

                DataTable dtCrop = _data.getddlist("Crop", kon);

                if (dtCrop.Rows.Count > 0)
                {
                    DataTable dt = cxt.load_TechnicalApproval_data("", statcd, distcd, adhcd, ho_code, compTypecd, compcd, subCompcd, "", kon);

                    if (dt == null)
                    {

                        var resp2 = new
                        {
                            CropItems = StaticFunctions.ConvertDataTableToList(dtCrop),
                            dt = Empty
                        };
                        return Ok(resp2);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        object data = StaticFunctions.ConvertDataTableToList(dt);
                        var resp1 = new
                        {
                            CropItems = dtCrop,
                            dt = data
                        };
                        return Ok(resp1);
                    }

                    var resp = new
                    {
                        CropItems = StaticFunctions.ConvertDataTableToList(dtCrop),
                        dt = Empty
                    };
                    return Ok(resp);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("ATA_Crop_Item_SelectedIndexChanged")]
        public IActionResult ATA_Crop_Item_SelectedIndexChanged(string statcd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;

                DataTable dtCrop = _data.getddlist("Crop", kon);

                if (dtCrop.Rows.Count > 0)
                {
                    DataTable dt = cxt.load_TechnicalApproval_data("", statcd, distcd, adhcd, ho_code, compTypecd, compcd, subCompcd, cropItemcd, kon);
                    if (dt == null)
                    {
                        var resp2 = new
                        {
                            dt = Empty
                        };
                        return Ok(resp2);
                    }

                    if (dt.Rows.Count > 0)
                    {
                        object data = StaticFunctions.ConvertDataTableToList(dt);
                        var resp1 = new
                        {
                            dt = data
                        };
                        return Ok(resp1);
                    }

                    var resp = new
                    {
                        dt = Empty
                    };
                    return Ok(resp);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Tv_Search_Beneficiary")]
        public IActionResult ATA_Search_Beneficiary([FromBody] ATA_Search_Ben_Req req, [FromQuery] string kon)
        {
            try
            {
                char delimiter = req.Date_of_Applications.Contains("-") ? '-' : '/';
                string[] dates = req.Date_of_Applications.Split(delimiter);
                string strwhere = "";

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{req.Selectedyearcd}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                if (!string.IsNullOrWhiteSpace(req.statecd))
                {
                    strwhere = strwhere + "npb.state_code='" + req.statecd + "' and ";

                }
                if (!string.IsNullOrWhiteSpace(req.Name_Of_Beneficiary))
                {

                    strwhere = strwhere + "(npb.applicant_name LIKE '%" + req.Name_Of_Beneficiary + "%')  and ";
                }

                if (!string.IsNullOrWhiteSpace(req.Beneficiary_ID))
                {

                    strwhere = strwhere + "npb.appl_reg_no= '" + req.Beneficiary_ID + "'  and ";
                }

                if (!string.IsNullOrWhiteSpace(req.Date_of_Applications))
                {
                    try
                    {
                        strwhere = strwhere + "((npb.date_appl = '" + dates[0].TrimStart('0') + "/" + dates[1].TrimStart('0') + "/" + dates[2] + "' or npb.date_appl = '" + dates[1].TrimStart('0') + "/" + dates[0].TrimStart('0') + "/" + dates[2] + "') or (npb.date_appl='" + req.Date_of_Applications + "')) and ";
                    }
                    catch
                    {
                        string[] dates1 = req.Date_of_Applications.Split('-');
                        strwhere = strwhere + "((npb.date_appl = '" + dates1[0].TrimStart('0') + "-" + dates1[1].TrimStart('0') + "-" + dates1[2] + "' or npb.date_appl = '" + dates1[1].TrimStart('0') + "-" + dates1[0].TrimStart('0') + "-" + dates1[2] + "') or (npb.date_appl='" + req.Date_of_Applications + "')) and ";

                    }
                }
                if (!string.IsNullOrWhiteSpace(req.Date_Applications_Filed))
                {
                    strwhere = strwhere + "npb.Date = '" + req.Date_Applications_Filed + "' and ";
                }

                if (!string.IsNullOrWhiteSpace(req.Date_of_Applications))
                {
                    try
                    {
                        strwhere = strwhere + "((npb.date_appl = '" + dates[0].TrimStart('0') + "/" + dates[1].TrimStart('0') + "/" + dates[2] + "' or npb.date_appl = '" + dates[1].TrimStart('0') + "/" + dates[0].TrimStart('0') + "/" + dates[2] + "') or (npb.date_appl='" + req.Date_of_Applications + "')) and ";
                    }
                    catch
                    {
                        string[] dates1 = req.Date_of_Applications.Split('-');
                        strwhere = strwhere + "((npb.date_appl = '" + dates1[0].TrimStart('0') + "-" + dates1[1].TrimStart('0') + "-" + dates1[2] + "' or npb.date_appl = '" + dates1[1].TrimStart('0') + "-" + dates1[0].TrimStart('0') + "-" + dates1[2] + "') or (npb.date_appl='" + req.Date_of_Applications + "')) and ";

                    }
                }
                if (!string.IsNullOrWhiteSpace(req.Date_Applications_Filed))
                {
                    strwhere = strwhere + "npb.Date = '" + req.Date_Applications_Filed + "' and ";
                }
                try
                {
                    strwhere = strwhere.Substring(0, strwhere.Length - 4);
                }
                catch
                {
                }
                dt = GetBen.getbendatahov(req.distcd, req.adhcd, req.ho_code, strwhere, finYear, kon);

                if (dt == null)
                    return BadRequest(new { Message = "No Records found" });

                object data = StaticFunctions.ConvertDataTableToList(dt);

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Tv_OnViewClick")]
        public IActionResult Tv_OnViewClick(string benRegno, string yearcd, string dcomp, string kon)
        {
            try
            {
                string year = yearcd;
                string tabname = cxt.tablename_by_regno(benRegno);
                string tabschname = cxt.tableSchname_by_regno(benRegno);
                dt = file.getbenTechnicalAprrove(benRegno, dcomp.Substring(0, 2), dcomp.Substring(2, 2), dcomp.Substring(4, 2), dcomp.Substring(6, 2), tabname, tabschname, kon);
                if (dt.Rows.Count > 0)
                {
                    var resp = new
                    {
                        CounselDate = Convert.ToDateTime(dt.Rows[0]["counsel_date"]).ToString("dd-MM-yyyy"),
                        ApplicantName = dt.Rows[0]["applicant_name"].ToString(),
                        LandArea = dt.Rows[0]["land_area"].ToString(),
                        BenRegNo = dt.Rows[0]["appl_reg_no"].ToString(),
                        RegisteredData = dt.Rows[0]["date_appl"].ToString(),
                        component = dcomp,
                        scheme = dt.Rows[0]["scheme_name"].ToString(),
                        District = samp.getDistnm(dt.Rows[0]["state_code"].ToString(), dt.Rows[0]["district_code"].ToString(), kon).ToUpper(),
                        District1 = samp.getDistnm(dt.Rows[0]["state_code"].ToString(), dt.Rows[0]["district_code"].ToString(), kon).ToUpper(),
                    };
                    return Ok(resp);
                }

                return BadRequest(new { Message = "Details Not Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Check District Approval.Server Error" });
            }
        }

        [HttpGet("App_Verification_Post_pageLoad")]
        public IActionResult App_Verification_Post_pageLoad(string statecd, string distcd, string adhcd, string ho_code, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();


                DataTable hmnd = new DataTable();
                hmnd = log.getmandalsnew(statecd, distcd, adhcd, ho_code, kon);
                int hyear = Convert.ToInt32(hmnd.Rows[0][1]);
                mandls = hmnd.Rows[0][0].ToString().Split(',');
                mandals = "";

                if (statecd == "37")
                {

                    if ((hyear >= Convert.ToInt32(finYear.Substring(2, 2))) && (Convert.ToInt32(finYear.Substring(2, 2)) >= 15))
                    {
                        for (int i = 0; i <= mandls.Length - 1; i++)
                        {

                            mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                        }

                        mandals = mandals.Substring(0, mandals.Length - 3);

                        tabname = cxt.tablename(statecd, distcd, finYear);
                        tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                        dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, kon);
                    }
                    else if ((hyear <= Convert.ToInt32(finYear.Substring(2, 2))) && (Convert.ToInt32(finYear.Substring(2, 2)) <= 14))
                    {
                        for (int i = 0; i <= mandls.Length - 1; i++)
                        {

                            mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                        }

                        mandals = mandals.Substring(0, mandals.Length - 3);

                        tabname = cxt.tablename(statecd, distcd, finYear);
                        tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                        dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, kon);
                    }
                    else
                    {

                        for (int i = 0; i <= mandls.Length - 1; i++)
                        {

                            mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                        }

                        mandals = mandals.Substring(0, mandals.Length - 3);

                        tabname = cxt.tablename(statecd, distcd, finYear);
                        tabnamews = cxt.tablenamews(statecd, distcd, finYear);
                        dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, kon);
                        //dt = null;
                    }
                }
                else
                {
                    string mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                    mandls = mand.Split(',');
                    for (int i = 0; i <= mandls.Length - 1; i++)
                    {
                        //  mdt = log.getmandal(statecd, distcd,mandls [i].ToString ());
                        mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                    }
                    mandals = mandals.Substring(0, mandals.Length - 3);

                    tabname = cxt.tablename(statecd, distcd, finYear);
                    tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                    dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, kon);
                }

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        var resp = new
                        {
                            Statedetails = stateInfo,
                            District_Name = DistrictName,
                            DistrictDetails = StaticFunctions.ConvertDataTableToList(dtDist),
                            Years = StaticFunctions.ConvertDataTableToList(year),
                            data = StaticFunctions.ConvertDataTableToList(dt)
                        };
                        return Ok(resp);
                    }
                    else
                    {
                        var resp = new
                        {
                            Statedetails = stateInfo,
                            District_Name = DistrictName,
                            DistrictDetails = StaticFunctions.ConvertDataTableToList(dtDist),
                            Years = StaticFunctions.ConvertDataTableToList(year),
                            data = Empty,
                            Message = "No Records For Scheme Filing"
                        };
                        return Ok(resp);
                    }
                }
                else
                {
                    var resp = new
                    {
                        Statedetails = stateInfo,
                        District_Name = DistrictName,
                        DistrictDetails = StaticFunctions.ConvertDataTableToList(dtDist),
                        Years = StaticFunctions.ConvertDataTableToList(year),
                        data = Empty,
                        Message = "No Records For Scheme Filing"
                    };
                    return Ok(resp);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("App_Verification_Post_NameChange")]
        public IActionResult App_Verification_Post_NameChange(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string benName, string kon)
        {
            try
            {

                string mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    //  mdt = log.getmandal(statecd, distcd,mandls [i].ToString ());
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }
                mandals = mandals.Substring(0, mandals.Length - 3);

                string finYear = cxt.GetFinYear(selectedYear, kon);

                tabname = cxt.tablename(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);


                dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, benName, statecd);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        var data = StaticFunctions.ConvertDataTableToList(dt);
                        return Ok(data);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Approval" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Approval" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("App_Verification_Post_Calendarchange")]
        public IActionResult App_Verification_Post_Calendarchange(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string dateOfApplication, string kon)
        {
            try
            {
                string[] dates = dateOfApplication.Split('/');

                string mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    //  mdt = log.getmandal(statecd, distcd,mandls [i].ToString ());
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }
                mandals = mandals.Substring(0, mandals.Length - 3);

                string finYear = cxt.GetFinYear(selectedYear, kon);

                tabname = cxt.tablename(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);


                dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, dates[0] + "/" + dates[1] + "/" + dates[2], dates[1] + "/" + dates[0] + "/" + dates[2], statecd);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        var data = StaticFunctions.ConvertDataTableToList(dt);
                        return Ok(data);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Approval" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Approval" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("App_Verification_Post_BenRegChange")]
        public IActionResult App_Verification_Post_BenRegChange(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string benRegno, string kon)
        {
            if (string.IsNullOrWhiteSpace(benRegno))
                return BadRequest(new { Message = "Please enter valid Beneficiary Id" });

            try
            {
                string mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    //  mdt = log.getmandal(statecd, distcd,mandls [i].ToString ());
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }
                mandals = mandals.Substring(0, mandals.Length - 3);

                string finYear = cxt.GetFinYear(selectedYear, kon);

                tabname = cxt.tablename(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);


                dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, benRegno, statecd);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        var data = StaticFunctions.ConvertDataTableToList(dt);
                        return Ok(data);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Approval" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Approval" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("App_Verification_Post_Update")]
        public IActionResult App_Verification_Post_Update(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string benRegno, bool IsAttended, string kon)
        {
            if (string.IsNullOrWhiteSpace(benRegno))
                return BadRequest(new { Message = "Please enter valid Beneficiary Id" });
            int count = 0;

            try
            {
                string finYear = cxt.GetFinYear(selectedYear, kon);
                DataTable scu;
                string date;
                tabname = GetBen.tablename(statecd, distcd, finYear);


                string year1, year2, year, yearcd;


                yearcd = finYear;



                year1 = yearcd.Substring(2, 2);
                year2 = yearcd.Substring(7, 2);
                year = year1 + year2;


                string tabnames = "UIHis" + "_" + "Sch" + year;

                //GridViewRow grow = (GridViewRow)btn.NamingContainer;
                string benid = benRegno;
                scu = councildata.getschemeupdate(benid, tabnames, kon);
                if (scu.Rows.Count > 0)
                {


                    bool isChecked = IsAttended;
                    bool isChecked2 = !isChecked;

                    if (isChecked == true)
                    {
                        councildata.updatecouseladataAtt(benid, tabname, kon);
                        return Ok(new { Message = "Data Added Successfully" });
                    }
                    else if (isChecked2 == true)
                    {
                        date = "attended not data";
                        councildata.updatecounselrdataNtt(benid, Convert.ToString(count + 1), date, tabname, kon);
                        return Ok(new { Message = "Data Added Successfully" });
                    }
                    else
                    {
                        return BadRequest(new { Message = "Please select atleast one Option" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "Please select atleast one Scheme" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }


        [HttpGet("Hos_Scheme_Filing_pageLoadup")]
        public IActionResult Hos_Scheme_Filing_pageLoadup(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;

                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                tabname = cxt.tablename(statecd, distcd, finYear);
                string tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil_newup(statecd, distcd, mandals, tabname, tabsch, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,

                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            data = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Counselling",
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,
                        };
                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        data = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Counselling",
                        StateDetails = stateInfo,
                        DistrictDetails = DistrictName,
                    };
                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }


        [HttpGet("Hos_Scheme_Filing_pageLoad")]
        public IActionResult Hos_Scheme_Filing_pageLoad(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();


                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;

                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                tabname = cxt.tablename(statecd, distcd, finYear);
                string tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil_new(statecd, distcd, mandals, tabname, tabsch, kon);
                if (dt != null)
                {

                    string mandal_c = "";
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        mandal_c = dt.Rows[i]["mandal_code"].ToString();
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,
                            mandalcd = mandal_c,

                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            data = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Counselling",
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,
                        };
                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        data = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Counselling",
                        StateDetails = stateInfo,
                        DistrictDetails = DistrictName,
                    };
                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }


        //-----


        [HttpGet("Hos_Scheme_Filing_pageLoadurp")]
        public IActionResult Hos_Scheme_Filing_pageLoadurp(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;

                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                tabname = cxt.tablename(statecd, distcd, finYear);
                string tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil_newurp(statecd, distcd, mandals, tabname, tabsch, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,

                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            data = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Counselling",
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,
                        };
                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        data = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Counselling",
                        StateDetails = stateInfo,
                        DistrictDetails = DistrictName,
                    };
                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }


        [HttpGet("Hos_Scheme_Filing_pageLoadurc")]
        public IActionResult Hos_Scheme_Filing_pageLoadurc(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();


                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;

                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                tabname = cxt.tablename(statecd, distcd, finYear);
                string tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil_newurc(statecd, distcd, mandals, tabname, tabsch, kon);
                if (dt != null)
                {

                    string mandal_c = "";
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        mandal_c = dt.Rows[i]["mandal_code"].ToString();
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,
                            mandalcd = mandal_c,

                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            data = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Counselling",
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,
                        };
                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        data = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Counselling",
                        StateDetails = stateInfo,
                        DistrictDetails = DistrictName,
                    };
                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }





        [HttpGet("Hos_SF_OnSchemeChange")]
        public IActionResult Hos_SF_OnSchemeChange(string selectedSchemecd, string kon)
        {
            try
            {
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(selectedSchemecd, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();
                try
                {
                    if (kon != "14")
                    {
                        //ddl_scheme1.Items.FindByValue("07").Enabled = false;
                    }
                }
                catch { }
                var resp = new
                {
                    SubScheme = StaticFunctions.ConvertDataTableToList(Sche1),
                };
                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_SF_SubScheme_SelectedIndexChanged")]
        public IActionResult Hos_SF_SubScheme_SelectedIndexChanged(string statecd, string distcd, string adhcd, string ho_code, string selectedSubSchemecd, string SelectedYear, string kon)
        {
            try
            {

                DataTable dtCompType = new DataTable();

                dtCompType = objBenFun.GetComponentType(kon);

                dtCompType = samp.getcompstypesstate("01", selectedSubSchemecd, SelectedYear, kon);

                if (selectedSubSchemecd == "01")
                {
                    dtCompType = samp.getcompstypesstate("01", "07", SelectedYear, kon);
                    if (dtCompType.Rows.Count > 0 && dtCompType != null)
                    {

                    }
                    else
                    {
                        dtCompType = samp.getcompstypesstate("01", "01", SelectedYear, kon);
                    }
                }
                else
                {
                    dtCompType = samp.getcompstypesstate("01", selectedSubSchemecd, SelectedYear, kon);
                }

                if (dtCompType.Rows.Count > 0)
                {
                    object ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType);

                    var resp = new
                    {
                        CompType = ComponentType,
                    };
                    return Ok(resp);
                }

                return BadRequest(new { Message = "No Components Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_SF_Comptype_SelectedIndexChanged")]
        public IActionResult Hos_SF_Comptype_SelectedIndexChanged(string compTypecd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                DataTable dtComponent = new DataTable();

                dtComponent = _data.getddlist("Comp", kon);

                var resp = new
                {
                    Componenets = StaticFunctions.ConvertDataTableToList(dtComponent),
                    dt = Empty
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_SF_Component_SelectedIndexChanged")]
        public IActionResult Hos_SF_Component_SelectedIndexChanged(string statecd, string compcd, string compTypecd, string selectedYear, string distcd, string adhcd, string ho_code, string kon)
        {
            try
            {
                string finYear = cxt.GetFinYear(selectedYear, kon);
                tabname = cxt.tablename(kon, distcd, finYear);
                tabsch = cxt.tablenamesch(kon, distcd, finYear);

                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                dt = councildata.getapprovedappsforcounsilcomp_new(statecd, distcd, mandals, tabname, tabsch, compTypecd, compcd, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var resp = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt)
                        };
                        return Ok(resp);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Counselling" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Counselling" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_SF_GetAllData")]
        public IActionResult Hos_SF_GetAllData(string statecd, string distcd, string adhcd, string selectedyear, string ho_code, string kon)
        {
            try
            {
                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);
                string finYear = cxt.GetFinYear(s1, kon);

                tabname = cxt.tablename(statecd, distcd, selectedyear);
                tabsch = cxt.tablenamesch(statecd, distcd, selectedyear);
                tabnamews = cxt.tablenamews(statecd, distcd, selectedyear);

                dt = councildata.getapprovedappsforcounsil_new(statecd, distcd, mandals, tabname, tabsch, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var resp = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt)
                        };
                        return Ok(resp);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Counselling" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Counselling" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_SF_NameChange")]
        public IActionResult Hos_SF_NameChange(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string benName, string kon)
        {
            try
            {
                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);
                string finYear = cxt.GetFinYear(selectedYear, kon);

                tabname = cxt.tablename(statecd, distcd, finYear);
                tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil_snew(statecd, distcd, mandals, tabname, tabsch, benName, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var resp = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt)
                        };
                        return Ok(resp);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Counselling" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Counselling" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_SF_Calendarchange")]
        public IActionResult Hos_SF_Calendarchange(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string dateOfApplication, string kon)
        {
            try
            {
                string[] dates = dateOfApplication.Split('/');

                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);
                string finYear = cxt.GetFinYear(s1, kon);

                tabname = cxt.tablename(statecd, distcd, selectedYear);
                tabsch = cxt.tablenamesch(statecd, distcd, selectedYear);
                tabnamews = cxt.tablenamews(statecd, distcd, selectedYear);

                dt = councildata.getapprovedappsforcounsil_snew(statecd, distcd, mandals, tabname, tabsch, dates[0] + "/" + dates[1] + "/" + dates[2], dates[1] + "/" + dates[0] + "/" + dates[2], kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var resp = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt)
                        };
                        return Ok(resp);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Counselling" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Counselling" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_SF_BenRegChange")]
        public IActionResult Hos_SF_BenRegChange(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string benRegno, string kon)
        {
            if (string.IsNullOrWhiteSpace(benRegno))
                return BadRequest(new { Message = "Please enter valid Beneficiary Id" });

            try
            {
                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);
                string finYear = cxt.GetFinYear(selectedYear, kon);

                tabname = cxt.tablename(statecd, distcd, finYear);
                tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil_snew(statecd, distcd, mandals, tabname, tabsch, benRegno, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var resp = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt)
                        };
                        return Ok(resp);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Counselling" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Counselling" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("HoBenificiary_Entry_Pre_Get")]
        public IActionResult HoBenificiary_Entry_Pre_Get(string benRegno, string kon)
        {
            try
            {
                BenBal.Bencode = benRegno;

                DataTable bdt = new DataTable();
                try
                {

                    int years;
                    years = ((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100);
                    years= ((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100);

                    //years = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100).ToString("D2"));

                    s1 = years.ToString();

                    string year = s1 + (years + 1);
                    //Session["yearcds"] = year;

                    bdt = Bendata.getbendatabm(benRegno, year, kon);

                    //bindGender();

                    DataTable dtQualification = getdata.getddlist("Qualification", kon);
                    DataTable dtCaste = getdata.getddlist("Caste", kon);
                    DataTable dtType = getdata.getddlist("AppType", kon);
                    DataTable Dept = getdata.getddlist("Dept", kon);
                    DataTable dtCategory = getdata.getddlist("Category", kon);
                    DataTable dtFinyear = getdata.getddlist("Year", kon);



                    bdt = Bendata.getbendata(benRegno, year, kon);

                    string applicationTypestr = bdt.Rows[0]["appl_type"].ToString();
                    string CategoryCodestr = bdt.Rows[0]["category_code"].ToString();
                    string ApplicantNamestr = bdt.Rows[0]["applicant_name"].ToString();
                    string GuardianNamestr = bdt.Rows[0]["so_wo_do_ho"].ToString();
                    string SwdhNamestr = bdt.Rows[0]["swdh_name"].ToString();
                    string CasteCodestr = bdt.Rows[0]["caste_code"].ToString();
                    string QualificationCodestr = bdt.Rows[0]["qualification_code"].ToString();
                    string genderstr = bdt.Rows[0]["gender"].ToString();
                    string ApplicantAgestr = bdt.Rows[0]["applicant_age"].ToString();
                    string EmailIdstr = bdt.Rows[0]["email_id"].ToString();
                    string Incomestr = bdt.Rows[0]["income"].ToString();
                    string Rationstr = bdt.Rows[0]["Ration_no"].ToString();
                    string pancardstr = bdt.Rows[0]["pan_card_no"].ToString();
                    string ellectionNostr = bdt.Rows[0]["Ellection_no"].ToString();
                    string PanNostr = bdt.Rows[0]["Aadhaar_no"].ToString();
                    string Kissanstr = bdt.Rows[0]["Kissan_card_no"].ToString();
                    string Housenostr = bdt.Rows[0]["h_no"].ToString();
                    string Locationstr = bdt.Rows[0]["street_location"].ToString();
                    string Pincodestr = bdt.Rows[0]["pin_code"].ToString();
                    string Stdstr = bdt.Rows[0]["std_code"].ToString();
                    string Phonestr = bdt.Rows[0]["phone_resi"].ToString();
                    string Mobilestr = bdt.Rows[0]["mobile_no"].ToString();


                    object qualificationList = StaticFunctions.ConvertDataTableToList(dtQualification);
                    object CasteList = StaticFunctions.ConvertDataTableToList(dtCaste);
                    object AppTypeList = StaticFunctions.ConvertDataTableToList(dtType);
                    object DeptList = StaticFunctions.ConvertDataTableToList(Dept);
                    object CategoryList = StaticFunctions.ConvertDataTableToList(dtCategory);
                    object FinYearList = StaticFunctions.ConvertDataTableToList(dtFinyear);

                    DataTable dtState = new DataTable();
                    dtState = getdata.getddlist("State", kon);

                    getdata.Statecode = bdt.Rows[0]["state_code"].ToString();

                    DataRow[] StateRows = dtState.Select($"state_code = '{getdata.Statecode}'");
                    var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();


                    DataTable dtDist = new DataTable();
                    dtDist = getdata.getddlist("District", kon);

                    getdata.Districtcode = bdt.Rows[0]["district_code"].ToString();


                    DataRow[] districtRows = dtDist.Select($"district_code = '{getdata.Districtcode}'");
                    var DistrictInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();


                    DataTable dtBank = getdata.getddlist("Bank", kon);

                    object BankList = StaticFunctions.ConvertDataTableToList(dtBank);

                    DataTable dtMand = new DataTable();
                    dtMand = getdata.getddlist("Mandal", kon);

                    getdata.Mandalcode = bdt.Rows[0]["mandal_code"].ToString();

                    DataRow[] MandalRows = dtMand.Select($"mandal_code = '{getdata.Mandalcode}'");
                    var MandalInfo = MandalRows.Select(row => new { MandalCode = row["mandal_code"], MandalName = row["mandal_name"], }).ToList();


                    DataTable dtPanchat = new DataTable();
                    dtPanchat = getdata.getddlist("Panchayat", kon);

                    object PanchayatList = StaticFunctions.ConvertDataTableToList(dtPanchat);

                    getdata.Panchayatcode = bdt.Rows[0]["panchayat_code"].ToString();

                    DataTable dtVillage = new DataTable();
                    dtVillage = getdata.getddlist("Village", kon);

                    getdata.Villagecode = bdt.Rows[0]["village_code"].ToString();
                    object VillageList = StaticFunctions.ConvertDataTableToList(dtVillage);


                    DataTable dtHabitation = getdata.getddlist("Habitation", kon);
                    object HabitationList = StaticFunctions.ConvertDataTableToList(dtHabitation);

                    getdata.Habitationcode = bdt.Rows[0]["habitation_code"].ToString();

                    getdata.Bankcode = bdt.Rows[0]["bank_code"].ToString();

                    DataTable dtBranch = getdata.getddlist("Branch", kon);
                    object branchList = StaticFunctions.ConvertDataTableToList(dtBranch);

                    getdata.Branchcode = bdt.Rows[0]["branch_code"].ToString();

                    string Branch_Ecs_Code = bdt.Rows[0]["branch_ECS_code"].ToString();

                    string Account_No = bdt.Rows[0]["account_no"].ToString();

                    string LandAreaown = bdt.Rows[0]["land_area_own"].ToString();
                    string SurveyNo = bdt.Rows[0]["survey_no"].ToString();

                    //////


                    getdata.Departmentcode = bdt.Rows[0]["dept_code"].ToString();


                    getdata.Yearcode = bdt.Rows[0]["year_code"].ToString();
                    //Session["pdyear"] = s1;

                    DataTable dtStateLL = new DataTable();
                    dtStateLL = getdata.getddlist("Statell", kon);


                    getdata.Statellcode = bdt.Rows[0]["ll_state_code"].ToString();

                    DataRow[] llStateRows = dtStateLL.Select($"state_code = '{getdata.Statellcode}'");
                    var ll_stateInfo = llStateRows.Select(row => new { ll_StateCode = row["state_code"], ll_StateName = row["state_name"], }).ToList();


                    DataTable dtDist_ll = new DataTable();
                    dtDist_ll = getdata.getddlist("Districtll", kon);

                    getdata.Districtllcode = bdt.Rows[0]["ll_district_code"].ToString();

                    DataRow[] llDistRows = dtDist_ll.Select($"district_code = '{getdata.Districtllcode}'");
                    var ll_DistInfo = llDistRows.Select(row => new { ll_district_code = row["district_code"], ll_district_name = row["district_name"], }).ToList();

                    DataTable dtMandal_LL = new DataTable();
                    dtMandal_LL = getdata.getddlist("Mandalll", kon);

                    getdata.Mandalllcode = bdt.Rows[0]["ll_mandal_code"].ToString();

                    DataRow[] llMandalRows = dtMandal_LL.Select($"mandal_code = '{getdata.Mandalllcode}'");
                    var ll_MandalInfo = llMandalRows.Select(row => new { ll_mandal_code = row["mandal_code"], ll_mandal_name = row["mandal_name"], }).ToList();

                    DataTable dtPanchatll = new DataTable();
                    dtPanchatll = getdata.getddlist("Panchayatll", kon);

                    object panchayatllList = StaticFunctions.ConvertDataTableToList(dtPanchatll);

                    getdata.Panchayatllcode = bdt.Rows[0]["ll_panchayat_code"].ToString();

                    DataTable dtVillage_ll = new DataTable();
                    dtVillage_ll = getdata.getddlist("Villagell", kon);

                    object VillagellList = StaticFunctions.ConvertDataTableToList(dtVillage_ll);

                    getdata.Villagellcode = bdt.Rows[0]["ll_village_code"].ToString();

                    DataTable dtHabitationll = new DataTable();
                    dtHabitationll = getdata.getddlist("Habitationll", kon);

                    object HabillationllList = StaticFunctions.ConvertDataTableToList(dtHabitationll);

                    getdata.Habitationllcode = bdt.Rows[0]["ll_habitation_code"].ToString();

                    var resp = new
                    {
                        applicationType = applicationTypestr,
                        CategoryCode = CategoryCodestr,
                        ApplicantName = ApplicantNamestr,
                        GuardianName = GuardianNamestr,
                        SwdhName = SwdhNamestr,
                        CasteCode = CasteCodestr,
                        QualificationCode = QualificationCodestr,
                        gender = genderstr,
                        ApplicantAge = ApplicantAgestr,
                        EmailId = EmailIdstr,
                        Income = Incomestr,
                        Ration = Rationstr,
                        pancard = pancardstr,
                        ellectionNo = ellectionNostr,
                        PanNo = PanNostr,
                        Kissan = Kissanstr,
                        Houseno = Housenostr,
                        Location = Locationstr,
                        Pincode = Pincodestr,
                        Std = Stdstr,
                        Phone = Phonestr,
                        Mobile = Mobilestr,
                        Qualification = qualificationList,
                        Caste = CasteList,
                        AppType = AppTypeList,
                        Dept = DeptList,
                        Category = CategoryList,
                        FinYear = FinYearList,
                        StateDetails = stateInfo,
                        DistrictDetails = DistrictInfo,
                        BankDetails = BankList,
                        MandalDetails = MandalInfo,
                        PanchayatDetails = PanchayatList,
                        PanchayatCode = getdata.Panchayatcode,
                        VillageDetails = VillageList,
                        VillageCode = getdata.Villagecode,
                        HabitationDetails = HabitationList,
                        HabitationCode = getdata.Habitationcode,
                        BranchDetails = branchList,
                        BranchCode = getdata.Branchcode,
                        Branch_Ecs = Branch_Ecs_Code,
                        Applicant_AccNo = Account_No,
                        App_LandAreaown = LandAreaown,
                        App_SurveyNo = SurveyNo,
                        Dept_code = getdata.Departmentcode,
                        year_code = getdata.Yearcode,
                        Statell_code = getdata.Statellcode,
                        Distll_code = getdata.Districtllcode,
                        Villagell_code = getdata.Villagellcode,
                        Mandalll_code = getdata.Mandalllcode,
                        Panchayatll_code = getdata.Panchayatllcode,
                        Habitationll_code = getdata.Habitationllcode,
                        ll_stateDetails = ll_stateInfo,
                        ll_DistDetails = ll_DistInfo,
                        ll_MandalDetails = ll_MandalInfo,
                        ll_VillageDetails = VillagellList,
                        ll_PanchayatDetails = panchayatllList,
                        ll_HabilationDetails = HabillationllList
                    };

                    return Ok(resp);
                }
                catch (Exception ex)
                {
                    return BadRequest(new { Message = "An Error Occured", Error = ex.Message });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("HoBenificiary_Entry_Pre_UpdateForm")]
        public IActionResult HoBenificiary_Entry_Pre_UpdateForm([FromBody] HoBenificiary_Entry_Pre_Req req, string benRegno, string kon)
        {
            try
            {
                bool returns;
                DataTable bdt = new DataTable();
                try
                {
                    int years;
                    years = ((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100);

                    s1 = years.ToString();

                    string year = s1 + (years + 1);
                    //Session["yearcds"] = year;

                    string tablexit = BenBal.checktablews(benRegno, year, kon);

                    if (tablexit == "0")
                    {
                        bdt = Bendata.getbendatabm(benRegno, year, kon);
                        if (bdt.Rows.Count == 1)
                        {
                            cxt.Benificiary_Entry_Pre_assignControl(req);
                            BenBal.Yearcode = year;

                            string query1 = "";
                            query1 = "Select * from UIHis_StageInspec" + req.YearCd + "_npb where appl_reg_no='" + benRegno + "' and (AdhtoEd is NOT NULL or AdhtoEd2 is NOT NULL or AdhtoEd3 is NOT NULL) ";
                            DataTable dt = file.getdataany(query1, kon);
                            if (dt.Rows.Count > 0)
                            {
                                //Response.End();
                            }

                            returns = BenBal.UpdateBeneficiary(kon);
                            if (returns)
                            {
                                return Ok(new { Message = "Beneficiary Details Updated Successfully" });
                            }
                            else
                            {
                                return BadRequest(new { Message = "Details Not Updated" });
                            }
                        }
                        else
                        {
                            return BadRequest(new { Message = "Details Not Updated" });
                        }
                    }
                    else
                    {
                        bdt = Bendata.getbendatabmp(benRegno, year, kon);
                        if (bdt.Rows.Count == 0)
                        {
                            cxt.Benificiary_Entry_Pre_assignControl(req);
                            BenBal.Yearcode = year;

                            string query1 = "";
                            query1 = "Select * from UIHis_StageInspec" + req.YearCd + "_npb where appl_reg_no='" + benRegno + "' and (AdhtoEd is NOT NULL or AdhtoEd2 is NOT NULL or AdhtoEd3 is NOT NULL) ";
                            DataTable dt = file.getdataany(query1, kon);
                            if (dt.Rows.Count > 0)
                            {
                                //Response.End();
                            }

                            returns = BenBal.UpdateBeneficiary(kon);
                            if (returns == true)
                            {
                                return Ok(new { Message = "Beneficiary Details Updated Successfully" });
                            }
                            else
                            {
                                return BadRequest(new { Message = "Details Not Updated" });
                            }
                        }
                        else
                        {
                            return BadRequest(new { Message = " Estimate and Proceedings – Print &  Handing Over Documents ! Not Updated " });
                        }
                    }
                }
                catch (Exception ex)
                {
                    return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("HoBenificiary_Entry_Pre_Counselling")]
        public IActionResult HoBenificiary_Entry_Pre_Counselling(string benRegno, string distcd, string ho_code, string ctype, string comp, string subcomp, string citem, string kon)
        {
            try
            {
                int inc = 0;
                //year = yearcd;
                tabname = cxt.tablename_by_regno(benRegno);
                string yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();

                //  edt = user.getphotos(kon, distcd, adhcd, Session["ho_code"].ToString(), regno, tabname );
                string tname = cxt.tabnameforws_by_regno(benRegno);
                string tsch = cxt.tableSchname_by_regno(benRegno);
                DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
                DataTable sdt = councildata.getapprovedappsforcounsilben(kon, distcd, tsch, tabname, ctype, comp, subcomp, citem, benRegno, kon); //bdata.getbenidataSch(regno, Session["ctcode"].ToString(), Session["ccode"].ToString(), Session["scode"].ToString(), Session["cicode"].ToString(), year,tsch, kon);
                DataTable sdt1 = councildata.getapprovedappsforcounsilben(kon, distcd, tsch, ctype, comp, subcomp, citem, kon);
                int sta;
                DataTable wdt;
                string ccode, sccode, cicode, surveyno;


                if (bdt != null)
                {
                    if (bdt.Rows.Count > 0)
                    {
                        if (sdt.Rows.Count > 0)
                        {
                            sta = sdt.Rows.Count - 1;
                            wdt = file.getbendidataws(benRegno, ctype, comp, subcomp, citem, tname, kon);
                            //Get target achievement

                            (string LabelTarget, string labelach, string BenRegNo, string Alert) = cxt.target_ach(benRegno, ctype, comp, subcomp, citem, tname, ho_code, yearcd);

                            //
                            ccode = comp;
                            sdt.Rows[inc]["component_code"] = bdata.getcomponet(ctype, comp, kon);
                            sccode = subcomp;
                            sdt.Rows[inc]["sub_component_code"] = bdata.gesubcomp(ctype, ccode, sdt.Rows[inc]["sub_component_code"].ToString(), kon);
                            cicode = citem;
                            sdt.Rows[inc]["crop_item_code"] = bdata.getcrop(ctype, ccode, sccode, citem, kon);

                            string Unit = bdata.getunit(ctype, ccode, sccode, citem, yearcd, kon);
                            try
                            {

                                string sp = sdt.Rows[inc]["crop_item_code"].ToString().Substring(sdt.Rows[inc]["crop_item_code"].ToString().Length - 5, 5);
                                sp = sp.Trim(new Char[] { ')', '(', ' ', '*', '.' });
                                sp = sp.Trim();

                                if (sp == "IHD")
                                {

                                }
                                else
                                {
                                    //chk_ck.Checked = true;
                                    //chk_ck.Enabled = false;
                                    //btnApprove.Enabled = true;
                                }
                            }
                            catch { }

                            surveyno = sdt.Rows[inc]["survey_no"].ToString();
                            string regno = bdt.Rows[0]["appl_reg_no"].ToString();
                            string lbllandApplied = sdt.Rows[inc]["land_area"].ToString();
                            string applicant_name = bdt.Rows[0]["applicant_name"].ToString();
                            string swdh_name = bdt.Rows[0]["swdh_name"].ToString();

                            string LandAprroved = "";
                            if (wdt != null)
                            {
                                if (wdt.Rows.Count > 0)
                                {
                                    LandAprroved = wdt.Rows[0]["land_area_sanctioned"].ToString();
                                }
                                else
                                {
                                    LandAprroved = lbllandApplied;
                                }
                            }

                            string set1 = sdt.Rows[inc]["component_code"] + "/ " + sdt.Rows[inc]["sub_component_code"] + "/ " + sdt.Rows[inc]["crop_item_code"];

                            var response = new
                            {
                                data = StaticFunctions.ConvertDataTableToList(sdt),
                                TargetMessage = Alert,
                                LabelTarget = LabelTarget,
                                labelach = labelach,
                                benificaryNo = BenRegNo,
                                Units = Unit,
                                benapp = sdt1.Rows.Count
                            };
                            return Ok(response);
                        }
                    }
                }
                return BadRequest("Details Not Found");
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }




        [HttpPost("Ho_BE_Pre_Counselling_AScheme")]
        public IActionResult Ho_BE_Pre_Counselling_AScheme(string benRegno, string distcd, string ho_code, string ctype, string comp, string subcomp, string citem, string surveyNo, string kon)
        {
            tabname = cxt.tabnameforws_by_regno(benRegno);
            string tsch = cxt.tableSchname_by_regno(benRegno);
            string squery = "Select appl_reg_no from " + tsch + " where appl_reg_no='" + benRegno + "' and  component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and IBDC_Approval is NULL";
            DataTable dt = file.getdataany(squery, kon);
            string msg = "";
            if (dt.Rows.Count == 0)
            {
                msg = "Beneficiary Already Approved";
            }
            else
            {
                DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
                DataTable sdt = councildata.getapprovedappsforcounsilben(kon, distcd, tsch, ctype, comp, subcomp, citem, benRegno, kon); //bdata.getbenidataSch(regno, Session["ctcode"].ToString(), Session["ccode"].ToString(), Session["scode"].ToString(), Session["cicode"].ToString(), year,tsch, kon);

                //ccode, sccode, cicode,surveyno;
                string insert, returns = "0";
                string tablen = cxt.tabnameforws_by_regno(benRegno);
                string tabsch = cxt.tableSchname_by_regno(benRegno);

                insert = "Update " + tabsch + " set IBDC_Approval='1',IBDC_Approval_date=getdate() where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'   ";

                //returns = file.insertFilling(insert, kon);

                //insert = "Delete from " + tabsch + " where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and survey_no='" + surveyNo + "'  ";

                returns = file.insertFilling(insert, kon);
                if (returns == "1")
                {
                    msg = "Record Droped";
                }
                else
                {
                    msg = "Could not Drop Approved";
                }
            }
            return Ok(new { Message = msg });
        }


        [HttpPost("Ho_BE_Pre_Counselling_UScheme")]
        public IActionResult Ho_BE_Pre_Counselling_UScheme(string benRegno, string distcd, string ho_code, string ctype, string comp, string subcomp, string citem, string surveyNo, string land, string kon)
        {
            tabname = cxt.tabnameforws_by_regno(benRegno);
            string tsch = cxt.tableSchname_by_regno(benRegno);
            string squery = "Select appl_reg_no from " + tsch + " where appl_reg_no='" + benRegno + "' and  component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and IBDC_Approval is NULL";
            DataTable dt = file.getdataany(squery, kon);
            string msg = "";
            if (dt.Rows.Count == 0)
            {
                msg = "Beneficiary Already Approved";
            }
            else
            {
                DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
                DataTable sdt = councildata.getapprovedappsforcounsilben(kon, distcd, tsch, ctype, comp, subcomp, citem, benRegno, kon); //bdata.getbenidataSch(regno, Session["ctcode"].ToString(), Session["ccode"].ToString(), Session["scode"].ToString(), Session["cicode"].ToString(), year,tsch, kon);

                //ccode, sccode, cicode,surveyno;
                string insert, returns = "0";
                string tablen = cxt.tabnameforws_by_regno(benRegno);
                string tabsch = cxt.tableSchname_by_regno(benRegno);

                insert = "Update " + tabsch + " set land_area=" + land + " where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'   ";

                //returns = file.insertFilling(insert, kon);

                //insert = "Delete from " + tabsch + " where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and survey_no='" + surveyNo + "'  ";

                returns = file.insertFilling(insert, kon);
                if (returns == "1")
                {
                    msg = "Record Updated";
                }
                else
                {
                    msg = "Could not Drop Record";
                }
            }
            return Ok(new { Message = msg });
        }

        [HttpPost("Ho_BE_Pre_Counselling_DropScheme")]
        public IActionResult Ho_BE_Pre_Counselling_DropScheme(string benRegno, string distcd, string ho_code, string ctype, string comp, string subcomp, string citem, string surveyNo, string kon)
        {
            tabname = cxt.tabnameforws_by_regno(benRegno);
            string tsch = cxt.tableSchname_by_regno(benRegno);
            string squery = "Select appl_reg_no from " + tabname + " where appl_reg_no='" + benRegno + "' and  component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'";
            DataTable dt = file.getdataany(squery, kon);
            string msg = "";
            if (dt.Rows.Count > 0)
            {
                msg = "Beneficiary Already Approved";
            }
            else
            {
                DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
                DataTable sdt = councildata.getapprovedappsforcounsilben(kon, distcd, tsch, ctype, comp, subcomp, citem, benRegno, kon); //bdata.getbenidataSch(regno, Session["ctcode"].ToString(), Session["ccode"].ToString(), Session["scode"].ToString(), Session["cicode"].ToString(), year,tsch, kon);

                //ccode, sccode, cicode,surveyno;
                string insert, returns = "0";
                string tablen = cxt.tabnameforws_by_regno(benRegno);
                string tabsch = cxt.tableSchname_by_regno(benRegno);

                insert = "Update " + tabsch + " set appl_reg_no='D'+appl_reg_no where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'   ";

                //returns = file.insertFilling(insert, kon);

                //insert = "Delete from " + tabsch + " where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and survey_no='" + surveyNo + "'  ";

                returns = file.insertFilling(insert, kon);
                if (returns == "1")
                {
                    msg = "Record Droped";
                }
                else
                {
                    msg = "Could not Drop Record";
                }
            }
            return Ok(new { Message = msg });
        }



        [HttpPost("Ho_BE_Pre_Counselling_ApproveSch")]
        public IActionResult Ho_BE_Pre_Counselling_ApproveSch(string benRegno, string distcd, string adhcd, string ho_code, string ctype, string comp, string subcomp, string citem, string surveyNo, string landItemApplied, string benname, string landapproved, string kon)
        {
            try
            {
                tabname = cxt.tablename_by_regno(benRegno);
                string SelectedYear = cxt.GetYearCodeByRegno(benRegno);
                string tsch = cxt.tableSchname_by_regno(benRegno);
                DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
                DataTable sdt = councildata.getapprovedappsforcounsilben(kon, distcd, tsch, ctype, comp, subcomp, citem, benRegno, kon);
                string msg = "";

                // bdt = bdata.getbenidata(benRegno, tabname, kon);
                string Bename = "";
                string MandalCode = "";
                if (bdt.Rows.Count > 0)
                {

                        Bename = bdt.Rows[0]["applicant_name"].ToString();
                        MandalCode = bdt.Rows[0]["mandal_code"].ToString();
                        file.updatebenaccept(benRegno, tabname, bdt.Rows[0]["mandal_code"].ToString(), kon);
                        msg = cxt.approveComponents(benRegno, surveyNo, MandalCode, SelectedYear, distcd, adhcd, ho_code, ctype, comp, subcomp, citem, landItemApplied, benname, landapproved, sdt, bdt, kon);

                }
                else
                {
                    return BadRequest(new { Message = "No Data Available" });
                }
                return Ok(new { Message = msg });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpPost("Ho_BE_Pre_Counselling_RejectSch")]
        public IActionResult Ho_BE_Pre_Counselling_RejectSch(string benRegno, string comp, string subcomp, string citem, string reasonsifRejected, string kon)
        {
            try
            {
                tabname = cxt.tabnameforws_by_regno(benRegno);
                string squery = "Select appl_reg_no from " + tabname + " where appl_reg_no='" + benRegno + "' and  component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'";
                DataTable dt = file.getdataany(squery, kon);

                if (dt.Rows.Count > 0)
                {
                    msg = "Beneficiary Already Approved";
                }
                else
                {

                    tabname = cxt.tablename_by_regno(benRegno);
                    file.updatebenreject(benRegno, tabname, kon);
                    file.updatewsreject(benRegno, reasonsifRejected, tabname, kon);

                    msg = "Beneficiary Rejected Successfully";

                }
                return Ok(new { Message = msg });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Ho_BE_Pre_Counselling_GetSurveyDetails")]
        public IActionResult Ho_BE_Pre_Counselling_GetSurveyDetails(string benRegno, string distcd, string ctype, string comp, string subcomp, string citem, string reasonsifRejected, string kon)
        {
            try
            {
                string tsch = cxt.tableSchname_by_regno(benRegno);

                DataTable sdt = councildata.getapprovedappsforcounsilben(kon, distcd, tsch, ctype, comp, subcomp, citem, benRegno, kon);

                string statecd, mandcd, villcd, surveyno, year, un, pwd;
                if (kon == "38")
                {
                    un = "ws_land";
                    pwd = "en9rgy5tar";
                    distcd = sdt.Rows[0]["ll_district_code"].ToString();
                    mandcd = sdt.Rows[0]["ll_mandal_code"].ToString();
                    //mdata.Panchayatcode = ddl_panchayat.SelectedValue;
                    DataTable vdt = objben.GetVillage_lsurvey(kon, sdt.Rows[0]["ll_district_code"].ToString(), sdt.Rows[0]["ll_mandal_code"].ToString(), sdt.Rows[0]["ll_village_code"].ToString(), kon);


                    villcd = vdt.Rows[0]["wl_villcd"].ToString();

                    surveyno = sdt.Rows[0]["survey_no"].ToString();
                    year = "2015";

                    return Ok(new
                    {
                        distcode = distcd,
                        MandalCode = mandcd,
                        villagecode = villcd,
                        Survey = surveyno,
                        Year = year,
                        Message = msg
                    });
                }
                return BadRequest(new { Message = "Something Went Wrong" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Ho_BE_Pre_Counselling_Cancel_PreSanction_LA")]
        public IActionResult Ho_BE_Pre_Counselling_Cancel_PreSanction_LA(string benRegno, string ctype, string comp, string subcomp, string citem, string surveyNo, string kon)
        {
            try
            {
                string insert, returns = "0";
                string tablen = cxt.tabnameforws_by_regno(benRegno);
                string tabsch = cxt.tableSchname_by_regno(benRegno);

                insert = "Update " + tablen + " set land_area_sanctioned='0.000',approval_status=NULL where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and survey_no='" + surveyNo + "'  ";

                returns = file.insertFilling(insert, kon);

                if (returns == "0")
                {
                    msg = "Record Droped";
                    return Ok(new { Message = msg });
                }

                return BadRequest(new { Message = "Unable to Drop Record" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_Uploaddoc_PageLoad")]
        public IActionResult Uploaddoc(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable Sche = new DataTable();
                Sche = objBenFun.GetSchemes(deptcd, kon);

                _data.Scheme = "01";
                _data.Departmentcode = deptcd;
                DataTable components = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;
                //Session["yearcds"] = SelectedYear.ToString() + s2.ToString();

                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                tabname = cxt.tablename(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil(statecd, distcd, mandals, tabname, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            dt1 = StaticFunctions.ConvertDataTableToList(dt),
                            Years = cxt.GetFinYearList(kon),
                            Schemes = StaticFunctions.ConvertDataTableToList(Sche),
                            StateInfo = stateInfo,
                            DistInfo = districtInfo,
                            Components = StaticFunctions.ConvertDataTableToList(components),
                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            dt1 = Empty,
                            Years = cxt.GetFinYearList(kon),
                            Schemes = StaticFunctions.ConvertDataTableToList(Sche),
                            StateInfo = stateInfo,
                            DistInfo = districtInfo,
                            Components = StaticFunctions.ConvertDataTableToList(components),
                            Message = "No Records For Upload Documents"
                        };
                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        dt1 = Empty,
                        Years = cxt.GetFinYearList(kon),
                        Schemes = StaticFunctions.ConvertDataTableToList(Sche),
                        StateInfo = stateInfo,
                        DistInfo = districtInfo,
                        Components = StaticFunctions.ConvertDataTableToList(components),
                        Message = "No Records For Upload Documents"
                    };
                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_Ud_OnSchemeChange")]
        public IActionResult Hos_Ud_OnSchemeChange(string Scheme_code, string DepartmentCode, string kon)
        {
            try
            {
                DataTable ComponentType = cxt.bindComponentType(kon, DepartmentCode, Scheme_code);
                var data = StaticFunctions.ConvertDataTableToList(ComponentType);
                if (data == null)
                {
                    return BadRequest(new { Message = "No Component Type Found" });
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }

        [HttpGet("Hos_Ud_OnCompTypeChange")]
        public IActionResult Hos_Ud_OnCompTypeChange(string CompTypeCd, string kon)
        {
            try
            {
                DataTable Components = cxt.GetComponent(kon, CompTypeCd);
                var data = StaticFunctions.ConvertDataTableToList(Components);
                if (data == null)
                {
                    return BadRequest(new { Message = "No Component Type Found" });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }

        [HttpGet("Hos_Ud_OnCompChange")]
        public IActionResult Hos_Ud_OnCompTypeChange(string statecd, string distcd, string adhcd, string ho_code, string compcd, string CompTypeCd, string selectedYearcd, string kon)
        {
            try
            {
                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                string finYear = cxt.GetFinYear(selectedYearcd, kon);

                tabname = cxt.tablename(statecd, distcd, finYear);
                tabnamews = cxt.tablenamesch(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsilcompben(statecd, distcd, mandals, tabname, tabnamews, CompTypeCd, compcd, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        return Ok(StaticFunctions.ConvertDataTableToList(dt));
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Upload Documents" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Upload Documents" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }
        [HttpGet("Hos_Ud_OnBenIdChange")]
        public IActionResult Hos_Ud_OnBenIdChange(string statecd, string distcd, string adhcd, string ho_code, string compcd, string CompTypeCd, string selectedYearcd, string benRegno, string kon)
        {
            if (string.IsNullOrWhiteSpace(benRegno))
                return BadRequest(new { Message = "Please enter valid Beneficiary Id" });
            try
            {
                benRegno = benRegno.Trim();
                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                string finYear = cxt.GetFinYear(selectedYearcd, kon);

                tabname = cxt.tablename(statecd, distcd, finYear);
                tabnamews = cxt.tablenamesch(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsilbenid(statecd, distcd, mandals, tabname, benRegno, kon);
                if (dt != null)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        return Ok(StaticFunctions.ConvertDataTableToList(dt));
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Upload Documents" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Upload Documents" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }

        [HttpGet("Hos_ListforEstimate_pageLoad")]
        public IActionResult Hos_ListforEstimate_pageLoad(string statecd, string distcd, string deptcd, string adhcd, string ho_code, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();


                int s2 = Convert.ToInt32(s1) + 1;

                object data = cxt.load_ListforEstimate_data(statecd, distcd, s1, adhcd, ho_code, "", "", "", "", "", "", "", kon);

                if (data == null)
                {
                    var resp = new
                    {
                        Message = "No Records For Approval",
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        StateInfo = stateInfo,
                        DistrictInfo = DistrictName,
                        Years = StaticFunctions.ConvertDataTableToList(year)
                    };
                    return Ok(resp);
                }

                var response = new
                {
                    dt = data,
                    Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                    SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                    StateInfo = stateInfo,
                    DistrictInfo = DistrictName,
                    Years = StaticFunctions.ConvertDataTableToList(year)
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Interal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_LFE_OnSchemeChange")]
        public IActionResult Hos_ListforEstimate_OnSchemeChange(string selectedSchemecd, string kon)
        {
            try
            {
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(selectedSchemecd, kon);

                var resp = new
                {
                    SubScheme = StaticFunctions.ConvertDataTableToList(Sche1),
                };
                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_OnSubSchemeChange")]
        public IActionResult Hos_LFE_OnSubSchemeChange(string statecd, string distcd, string adhcd, string ho_code, string selectedSubSchemecd, string SelectedYear, string kon)
        {
            try
            {
                DataTable dtCompType = new DataTable();
                dtCompType = objBenFun.GetComponentType(kon);
                dtCompType = samp.getcompstypesstate("01", selectedSubSchemecd, SelectedYear, kon);

                if (selectedSubSchemecd == "01")
                {
                    dtCompType = samp.getcompstypesstate("01", "07", SelectedYear, kon);
                    if (dtCompType.Rows.Count <= 0 && dtCompType == null)
                    {
                        dtCompType = samp.getcompstypesstate("01", "01", SelectedYear, kon);
                    }
                }
                else
                {
                    dtCompType = samp.getcompstypesstate("01", selectedSubSchemecd, SelectedYear, kon);
                }
                object ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType);

                var resp = new
                {
                    CompType = ComponentType,
                };
                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_OnCompTypeChange")]
        public IActionResult Hos_LFE_OnCompTypeChange(string compTypecd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                DataTable dtComponent = new DataTable();

                dtComponent = _data.getddlist("Comp", kon);

                var resp = new
                {
                    Componenets = StaticFunctions.ConvertDataTableToList(dtComponent),
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_OnCompChange")]
        public IActionResult Hos_LFE_OnCompChange(string statecd, string distcd, string deptcd, string adhcd, string ho_code, string compTypecd, string compcd, string selectedYear, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;

                DataTable dtSubcomp = _data.getddlist("Subcomp", kon);

                object data = cxt.load_ListforEstimate_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, "", "", "", "", kon);

                var resp = new
                {
                    Subcomponents = StaticFunctions.ConvertDataTableToList(dtSubcomp),
                    dt = data
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_OnSubCompChange")]
        public IActionResult Hos_LFE_OnSubCompChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string selectedYear, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;

                DataTable dtCrop = _data.getddlist("Crop", kon);

                if (dtCrop.Rows.Count > 0)
                {
                    object data = cxt.load_ListforEstimate_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, "", "", "", kon);
                    var resp1 = new
                    {
                        CropItems = StaticFunctions.ConvertDataTableToList(dtCrop),
                        dt = data
                    };
                    return Ok(resp1);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_OnCropItemChange")]
        public IActionResult Hos_LFE_OnCropItemChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string selectedYear, string kon)
        {
            try
            {
                object data = cxt.load_ListforEstimate_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, "", "", "", kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_YearChange")]
        public IActionResult Hos_LFE_YearChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string dateofApplication, string selectedYear, string kon)
        {
            try
            {
                object data = cxt.load_ListforEstimate_data(statecd, distcd, selectedYear, adhcd, ho_code, dateofApplication, compTypecd, compcd, subCompcd, cropItemcd, "", "", kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_OnCalendarChange")]
        public IActionResult Hos_LFE_OnCalendarChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string dateofApplication, string selectedYear, string kon)
        {
            try
            {
                object data = cxt.load_ListforEstimate_data(statecd, distcd, selectedYear, adhcd, ho_code, dateofApplication, compTypecd, compcd, subCompcd, cropItemcd, "", "", kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_OnBenNameChange")]
        public IActionResult Hos_LFE_OnBenNameChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string benName, string selectedYear, string kon)
        {
            try
            {
                object data = cxt.load_ListforEstimate_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, cropItemcd, benName, "", kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_LFE_OnBenIdChange")]
        public IActionResult Hos_LFE_OnBenIdChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string benRegno, string selectedYear, string kon)
        {
            try
            {
                object data = cxt.load_ListforEstimate_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, cropItemcd, "", benRegno, kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Hos_LFE_Forward_to_Dist_Lvl_Officer")]
        public IActionResult Hos_LFE_Forward_to_Dist_Lvl_Officer([FromBody] List<LFE_ForwardTocounsilling> req, [FromQuery] string kon)
        {
            try
            {
                if (req.Count == 0)
                {
                    return BadRequest(new { Message = "Try again Later." });
                }

                foreach (var item in req)
                {

                    string est = "Ben_subsidy_Details";

                    //DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
                    string ests = file.checkuserexitwp(est, item.benRegno, item.component_type_code, item.component_code, item.sub_component_code, item.crop_item_code, s1, kon);


                    if (Convert.ToInt32(ests) <= 0)
                    {

                        return BadRequest(new { Message = "Update Estimates for ID"+ item.benRegno });
                        
                    }

                    string wstab = cxt.tabnameforws_by_regno(item.benRegno);

                    string stm = "UPDATE " + wstab + " SET est_proced_farmer_ho='y' WHERE appl_reg_no='" + item.benRegno + "' and component_type_code='" + item.component_type_code + "' and component_code='" + item.component_code + "' and sub_component_code='" + item.sub_component_code + "' and crop_item_code='" + item.crop_item_code + "' ";
                    file.updateFillingep(stm, kon);

                }
                return Ok(new { Message = "Forwarded" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error occured" });
            }
        }

        [HttpPost("Hos_LFE_Reject_For_Recounsilling")]
        public IActionResult Hos_LFE_Reject_For_Recounsilling([FromBody] List<LFE_ForwardTocounsilling> req, [FromQuery] string kon)
        {
            try
            {
                if (req.Count == 0)
                {
                    return BadRequest(new { Message = "Try again Later." });
                }

                foreach (var item in req)
                {
                    string wstab = cxt.tabnameforws_by_regno(item.benRegno);

                    string stm = "UPDATE " + wstab + " SET appli_status_ac=NULL WHERE appl_reg_no='" + item.benRegno + "'  ";
                    file.updateFillingep(stm, kon);

                }
                return Ok(new { Message = "Forwarded" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error occured" });
            }
        }

        [HttpGet("Hos_LFE_Calculate")]
        public IActionResult Hos_LFE_Estimate_Calculate(string statecd, string regno, string comptype, string comp, string subcomp, string citem, string approvedland, string kon)
        {
            DataTable data;
            tabname = cxt.tabnameforws_by_regno(regno);
            int inc = 0;
            string topuptext = "";
            string codes = "";
            decimal f1 = 0, f2 = 0, f3 = 0;
            bool istopupenabled = true;
            string comptypecode = comptype;
            string componentcode = comp;
            string subcompcode = subcomp;
            string cropitemcode = citem;
            string lblspacing = "";
            string lblplants = "";
            string cyear = cxt.GetYearCodeByRegno(regno);
            data = file.getbenidetailss(regno, tabname, comptypecode, componentcode, subcompcode, cropitemcode, statecd);

            DataTable topup = file.getbenidetailss(regno, tabname, comptypecode, componentcode, subcompcode, cropitemcode, cyear, statecd);

            if (topup.Rows.Count > 0)
            {
                topuptext = (Convert.ToDecimal(approvedland) * Convert.ToDecimal(topup.Rows[0]["topup"].ToString())).ToString();
                istopupenabled = false;
            }

            comptypecode = data.Rows[inc]["component_type_code"].ToString();
            componentcode = data.Rows[inc]["component_code"].ToString();
            subcompcode = data.Rows[inc]["sub_component_code"].ToString();
            cropitemcode = data.Rows[inc]["crop_item_code"].ToString();



            string subsidy1 = "0";
            string txt_topup = "0";
            string lbl_Agy = "0";
            string subsidy = "0";
            string CS = "0";
            string SS = "0";
            string TS = "0";
            decimal sub = 0;
            string lbl_ut = "0";
            string subsidy0 = "0";



            //Get Subsidy New


            try
            {
                decimal tpup = 0;
                DataTable subs = samp.getsubsidycroppc(comptypecode, componentcode, subcompcode, cropitemcode, cyear, kon);


                subsidy = subs.Rows[0]["subsidy_allowed"].ToString();
                CS = subs.Rows[0]["GOI_uihis"].ToString();
                SS = subs.Rows[0]["GOI_SHM"].ToString();
                TS = subs.Rows[0]["GOI_Topup"].ToString();
                sub = Convert.ToDecimal(subs.Rows[0]["subsidy_allowed"].ToString());
                lbl_ut = subs.Rows[0]["unit_code"].ToString();

                decimal sub1 = Convert.ToDecimal(approvedland);
                decimal sub2 = sub * sub1;
                subsidy0 = Math.Round(sub2, 2).ToString();
            }
            catch { }


            DataTable cdata = mdata.getassistanceproductgroupexist(comptypecode, componentcode, subcompcode, cropitemcode, cyear, statecd);

            if (cdata.Rows.Count > 0)
            {
                EstimateCalculationGridResp grid = new();
                List<EstimatecalculationModel> estModel = new();
                for (int i = 0; i < cdata.Rows.Count; i++)
                {
                    DataTable compdt = file.getassistance(cdata.Rows[i]["estimate_component_code"].ToString(), comptypecode, componentcode, subcompcode, cropitemcode, cyear, approvedland, kon);

                    if (compdt != null && compdt.Rows.Count == 0)
                    {
                        return BadRequest(new { Message = "Component Not found" });
                    }

                    lblspacing = compdt.Rows[0]["spacing"].ToString();
                    lblplants = compdt.Rows[0]["no_plants"].ToString().Substring(0, compdt.Rows[0]["no_plants"].ToString().Length - 4);
                    var est = new EstimatecalculationModel
                    {
                        parentCompName = compdt.Rows[0]["estimate_sub_component_name"].ToString(),
                        compname = compdt.Rows[0]["estimate_sub_component_name"].ToString(),
                        fyr_assistance = compdt.Rows[0]["fyr_assistance"].ToString(),
                        syr_assistance = compdt.Rows[0]["syr_assistance"].ToString(),
                        tyr_assistance = compdt.Rows[0]["tyr_assistance"].ToString(),
                        compcode = compdt.Rows[0]["estimate_component_code"].ToString(),
                        subcompcode = compdt.Rows[0]["estimate_sub_component_code"].ToString(),
                        Eligiblesub = subsidy,
                        Subtogive = subsidy0,
                        Difftopup = subsidy1,

                    };
                    estModel.Add(est);

                    for (int j = 0; j <= compdt.Rows.Count - 1; j++)
                    {
                        try
                        {
                            codes += compdt.Rows[j][0].ToString() + "," + compdt.Rows[j][1].ToString() + ",";
                            f1 = f1 + Convert.ToDecimal(compdt.Rows[j]["fyr_assistance"].ToString());
                            f2 = f2 + Convert.ToDecimal(compdt.Rows[j]["syr_assistance"].ToString());
                            f3 = f3 + Convert.ToDecimal(compdt.Rows[j]["tyr_assistance"].ToString());
                        }
                        catch
                        {
                        }
                    }
                }
                grid.compDetails = estModel;
                grid.fyr_assistance_Total = f1;
                grid.syr_assistance_Total = f2;
                grid.tyr_assistance_Total = f3;



                return Ok(new
                {
                    topuptext = topuptext,
                    istopupenabled = istopupenabled,
                    EstModel = grid,
                    lblspacing = lblspacing,
                    lblplants = lblplants
                });
            }
            else
            {
                return BadRequest(new { Message = "No Data is Available" });
            }
        }

        [HttpPost("Hos_LFE_Estimate_SaveEstimate")]
        public IActionResult Hos_LFE_Estimate_SaveEstimate([FromBody] List<EstimatecalculationModel> ecomp, string comptypecd, string comp, string subcomp, string citem, string benRegno, string Uid, string spacing, string plants, string topUpval, string kon)
        {
            int inc = 0;
            int cnt = 0;
            string Spacing, No_Plants;
            string FyrPmA, SyrPmA, TyrPmA;
            int j = 0;
            string returns = "0";
            string insert = "";
            string years = DateTime.Today.Year.ToString();
            tabname = cxt.tabnameforws_by_regno(benRegno);
            DataTable bdata;

            string comptypecode = comptypecd;
            string componentcode = comp;
            string subcompcode = subcomp;
            string cropitemcode = citem;
            string cyear = cxt.GetYearCodeByRegno(benRegno);

            //data = file.getbenidetails(benRegno, tabname, kon);
            bdata = file.getbenidetailss(benRegno, tabname, comptypecode, componentcode, subcompcode, cropitemcode, kon);

            string adata = file.getsubsidystatus(benRegno, cyear, kon);

            if (bdata.Rows.Count > 0)
            {
                string regno = benRegno;
                string ComponentType = bdata.Rows[inc]["component_type_code"].ToString();
                string Component = bdata.Rows[inc]["component_code"].ToString();
                string SubComponent = bdata.Rows[inc]["sub_component_code"].ToString();
                string Crop = bdata.Rows[inc]["crop_item_code"].ToString();

                string User = Uid;


                foreach (var item in ecomp)
                {
                    FyrPmA = item.fyr_assistance;
                    SyrPmA = item.syr_assistance;
                    TyrPmA = item.tyr_assistance;
                    Spacing = spacing;
                    No_Plants = plants;

                    returns = estint.SetEstimate(kon, regno, ComponentType, Component, SubComponent, Crop, item.compcode, item.subcompcode, FyrPmA, SyrPmA, TyrPmA, Spacing, No_Plants, User, s1, Convert.ToDecimal(topUpval));
                }
            }

            if (returns == "0")
            {
                return Ok(new { Message = "Estimate Generated Previously" });
            }
            else
            {
                return Ok(new { Message = "Data Inserted Successfully" });
            }
        }

        [HttpGet("Hos_LFE_Estimate_generate")]
        public IActionResult Hos_LFE_Estimate_generate(string statecd, string distcd, string adhcd, string ho_code, string benRegno, string comptypecd, string compcd, string subcomp, string cropItemcd, string applicantname, string kon)
        {
            try
            {
                string selectedYear = cxt.GetYearCodeByRegno(benRegno);
                DataTable adh, ho, comptype, dtState, dtDist;
                comptype = samp.getcompotypes(kon);

                dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                adh = log.getadh(statecd, distcd, kon);

                DataRow[] adhRows = adh.Select($"adh_code = '{adhcd}'");
                var adhInfo = adhRows.Select(row => new { OfficerCode = row["adh_code"], officer_name = row["officer_name"], }).ToList();

                ho = samp.gethos(statecd, distcd, adhcd, kon);

                DataRow[] HoRows = ho.Select($"ho_code = '{ho_code}'");
                var hoInfo = HoRows.Select(row => new { ho_Code = row["ho_code"], ho_name = row["ho_name"], }).ToList();


                tabname = cxt.tabnameforws_by_regno(benRegno);

                int inc = 0, sta = 0;
                DataTable data = file.getbenidetailss(benRegno, tabname, comptypecd, compcd, subcomp, cropItemcd, kon);


                if (data.Rows.Count <= 0)
                {
                    return BadRequest(new { Message = "No data found" });
                }
                sta = data.Rows.Count - 1;

                comptypecd = data.Rows[inc]["component_type_code"].ToString();
                compcd = data.Rows[inc]["component_code"].ToString();
                subcomp = data.Rows[inc]["sub_component_code"].ToString();
                cropItemcd = data.Rows[inc]["crop_item_code"].ToString();

                string comptypeName = file.getcomponenttypename(comptypecd, kon);
                string componentName = file.getcomponetname(comptypecd, compcd, kon);
                string subcompName = file.gesubcompname(comptypecd, compcd, subcomp, kon);
                string cropItemName = file.getcropname(comptypecd, compcd, subcomp, cropItemcd, kon);
                string regNo = data.Rows[inc]["appl_reg_no"].ToString();
                //string benname = data.Rows[0]["applicant_name"].ToString();

                string LandApplied = data.Rows[inc]["land_area_applied"].ToString();
                string lblapprovedland = data.Rows[inc]["land_area_sanctioned"].ToString();


                DataTable cdata = mdata.getassistanceproductgroupexist(comptypecd, compcd, subcomp, cropItemcd, selectedYear, kon);

                object componentdetails = StaticFunctions.ConvertDataTableToList(cdata);

                var resp = new
                {
                    StateInfo = stateInfo,
                    DistrictInfo = districtInfo,
                    AdhInfo = adhInfo,
                    HoInfo = hoInfo,
                    CompTypeName = comptypeName,
                    ComponentName = componentName,
                    SubcompName = subcompName,
                    CropItemName = cropItemName,
                    RegNo = regNo,
                    Benname = applicantname,
                    data = componentdetails,
                    LandAppl = LandApplied,
                    LandAppr = lblapprovedland
                };

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_LFE_Estimate_Inputpackage")]
        public IActionResult Hos_LFE_Estimate_Inputpackage(string statecd, string distcd, string adhcd, string ho_code, string benRegno, string comptypecd, string compcd, string subcomp, string cropItemcd, string kon)
        {
            try
            {
                DataTable adh, ho, comptype, dtState, dtDist;
                comptype = samp.getcompotypes(kon);

                dtState = _data.getddlist("State", kon);
                string selectedYear = cxt.GetYearCodeByRegno(benRegno);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                adh = log.getadh(statecd, distcd, kon);

                DataRow[] adhRows = adh.Select($"adh_code = '{adhcd}'");
                var adhInfo = adhRows.Select(row => new { OfficerCode = row["adh_code"], officer_name = row["officer_name"], }).ToList();

                ho = samp.gethos(statecd, distcd, adhcd, kon);

                DataRow[] HoRows = ho.Select($"ho_code = '{ho_code}'");
                var hoInfo = HoRows.Select(row => new { ho_Code = row["ho_code"], ho_name = row["ho_name"], }).ToList();

                string chkdata = target.checkdisttargets(statecd, distcd, adhcd, ho_code, selectedYear, kon);
                tabname = cxt.tabnameforws_by_regno(benRegno);
                string subcompcd = subcomp;
                string cropitemcode = cropItemcd;

                DataTable data = file.getbenidetailss(benRegno, tabname, comptypecd, compcd, subcompcd, cropitemcode, kon);


                int inc = 0;
                if (data.Rows.Count > 0)
                {
                    comptypecd = data.Rows[inc]["component_type_code"].ToString();
                    compcd = data.Rows[inc]["component_code"].ToString();
                    subcompcd = data.Rows[inc]["sub_component_code"].ToString();
                    cropitemcode = data.Rows[inc]["crop_item_code"].ToString();
                    data.Rows[inc]["component_type_code"] = file.getcomponenttypename(comptypecd, kon);
                    data.Rows[inc]["component_code"] = file.getcomponetname(comptypecd, compcd, kon);
                    data.Rows[inc]["sub_component_code"] = file.gesubcompname(comptypecd, compcd, subcompcd, kon);
                    data.Rows[inc]["crop_item_code"] = file.getcropname(comptypecd, compcd, subcompcd, cropitemcode, kon);
                }

                //DataTable cdata = mdata.getinputproductgroupexist(comptypecd, compcd, subcomp, cropitemcode, selectedYear, kon);

                var resp = new
                {
                    dt = StaticFunctions.ConvertDataTableToList(data),
                    //dt1 = StaticFunctions.ConvertDataTableToList(cdata),
                    StateInfo = stateInfo,
                    DistrictInfo = districtInfo,
                    AdhInfo = adhInfo,
                    HoInfo = hoInfo,
                };

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }


        [HttpGet("Hos_LFE_InputPackge_Calculate")]
        public IActionResult Hos_LFE_InputPackge_Calculate(string statecd, string regno, string comptype, string comp, string subcomp, string citem, string approvedland, string kon)
        {
            try
            {

                DataTable data;
                tabname = cxt.tabnameforws_by_regno(regno);
                int inc = 0;
                string topuptext = "";
                string codes = "";
                decimal f1 = 0, f2 = 0, f3 = 0;
                bool istopupenabled = true;
                string comptypecode = comptype;
                string componentcode = comp;
                string subcompcode = subcomp;
                string cropitemcode = citem;
                string lblspacing = "";
                string lblplants = "";
                string cyear = cxt.GetYearCodeByRegno(regno);
                data = file.getbenidetailss(regno, tabname, comptypecode, componentcode, subcompcode, cropitemcode, statecd);



                comptypecode = data.Rows[inc]["component_type_code"].ToString();
                componentcode = data.Rows[inc]["component_code"].ToString();
                subcompcode = data.Rows[inc]["sub_component_code"].ToString();
                cropitemcode = data.Rows[inc]["crop_item_code"].ToString();

                string subsidy1 = "0";
                string txt_topup = "0";
                string lbl_Agy = "0";
                string subsidy = "0";
                string CS = "0";
                string SS = "0";
                string TS = "0";
                decimal sub = 0;
                string lbl_ut = "0";
                string subsidy0 = "0";



                //Get Subsidy New


                try
                {
                    decimal tpup = 0;
                    DataTable subs = samp.getsubsidycroppc(comptypecode, componentcode, subcompcode, cropitemcode, cyear, kon);


                    subsidy = subs.Rows[0]["subsidy_allowed"].ToString();
                    CS = subs.Rows[0]["GOI_uihis"].ToString();
                    SS = subs.Rows[0]["GOI_SHM"].ToString();
                    TS = subs.Rows[0]["GOI_Topup"].ToString();
                    sub = Convert.ToDecimal(subs.Rows[0]["subsidy_allowed"].ToString());
                    lbl_ut = subs.Rows[0]["unit_code"].ToString();

                    decimal sub1 = Convert.ToDecimal(approvedland);
                    decimal sub2 = sub * sub1;
                    subsidy0 = Math.Round(sub2, 2).ToString();
                }
                catch { return BadRequest(new { Message = "Error Subsidy:No Data is Available" }); }





                    DataTable cdata = mdata.getinputproductgroupexist(comptypecode, componentcode, subcompcode, cropitemcode, cyear, kon);

                if (cdata.Rows.Count > 0)
                {

                    try
                    {
                        EstimateCalculationGridResp grid = new();
                        List<EstimatecalculationModel> estModel = new();
                        for (int i = 0; i < cdata.Rows.Count; i++)
                        {
                            DataTable compdt = file.getbeninputdetailsI(regno, comptypecode, componentcode, subcompcode, cropitemcode, cdata.Rows[i]["product_group_code"].ToString(), kon, cyear);
                            if (compdt.Rows.Count <= 0)
                            {
                                compdt = file.getinputassistance(cdata.Rows[i]["product_group_code"].ToString(), comptypecode, componentcode, subcompcode, cropitemcode, cyear, approvedland, kon);
                            }
                            if (compdt != null && compdt.Rows.Count == 0)
                            {
                                return BadRequest(new { Message = "Component Not found" });
                            }

                            if (i == 0)
                            {
                                lblspacing = compdt.Rows[0]["spacing"].ToString();
                                lblplants = compdt.Rows[0]["no_plants"].ToString();
                            }

                            for (int k = 0; k < compdt.Rows.Count; k++)
                            {
                                var est = new EstimatecalculationModel
                                {
                                    parentCompName = i + 1 + " . " + cdata.Rows[i]["product_group_name"].ToString(),
                                    compname = k + 1 + " . " + compdt.Rows[k]["product_name"].ToString(),
                                    fyr_assistance = compdt.Rows[k]["fyr_assistance"].ToString(),
                                    syr_assistance = compdt.Rows[k]["syr_assistance"].ToString(),
                                    tyr_assistance = compdt.Rows[k]["tyr_assistance"].ToString(),
                                    product_code = compdt.Rows[k]["product_code"].ToString(),
                                    product_Group_code = compdt.Rows[k]["product_group_code"].ToString(),
                                    Total_Assistance = compdt.Rows[k]["total_assistance"].ToString(),
                                    unit_desc = compdt.Rows[k]["unit_desc"].ToString(),
                                    compcode= componentcode,
                                    subcompcode= subcompcode,
                                    Centralshare = CS,
                                    Stateshare = SS,
                                    Topupshare = TS,
                                    Eligiblesub = subsidy,
                                    Subtogive = subsidy0,
                                    Difftopup = subsidy1,
                                    topup = compdt.Rows[k]["topup"].ToString()
                                };
                                estModel.Add(est);
                            }


                        }
                        grid.compDetails = estModel;
                        grid.fyr_assistance_Total = f1;
                        grid.syr_assistance_Total = f2;
                        grid.tyr_assistance_Total = f3;


                        return Ok(new
                        {
                            topuptext = topuptext,
                            istopupenabled = istopupenabled,
                            EstModel = grid,
                            lblspacing = lblspacing,
                            lblplants = lblplants
                        });
                    }
                    catch { return BadRequest(new { Message = "Error:No Data is Available" }); }


                }
                else
                {
                    return BadRequest(new { Message = "No Data is Available" });
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpGet("Hos_LFE_InputPackge_CalculatePC")]
        public IActionResult Hos_LFE_InputPackge_CalculatePC(string statecd, string regno, string comptype, string comp, string subcomp, string citem, string approvedland, string kon)
        {
            try
            {

                DataTable data;
                tabname = cxt.tabnameforws_by_regno(regno);
                int inc = 0;
                string topuptext = "";
                string codes = "";
                decimal f1 = 0, f2 = 0, f3 = 0;
                bool istopupenabled = true;
                string comptypecode = comptype;
                string componentcode = comp;
                string subcompcode = subcomp;
                string cropitemcode = citem;
                string lblspacing = "";
                string lblplants = "";
                string cyear = cxt.GetYearCodeByRegno(regno);
                data = file.getbenidetailss(regno, tabname, comptypecode, componentcode, subcompcode, cropitemcode, statecd);



                comptypecode = data.Rows[inc]["component_type_code"].ToString();
                componentcode = data.Rows[inc]["component_code"].ToString();
                subcompcode = data.Rows[inc]["sub_component_code"].ToString();
                cropitemcode = data.Rows[inc]["crop_item_code"].ToString();

                string subsidy1 = "0";
                string txt_topup = "0";
                string lbl_Agy = "0";
                string subsidy = "0";
                string CS = "0";
                string SS = "0";
                string TS = "0";
                decimal sub =0;
                string lbl_ut = "0";
                string subsidy0 = "0";



                //Get Subsidy New


                try
                {
                    decimal tpup = 0;
                    DataTable subs = samp.getsubsidycroppc(comptypecode, componentcode, subcompcode, cropitemcode, cyear, kon);

                 
                  subsidy = subs.Rows[0]["subsidy_allowed"].ToString();
                     CS = subs.Rows[0]["GOI_uihis"].ToString();
                     SS = subs.Rows[0]["GOI_SHM"].ToString();
                     TS = subs.Rows[0]["GOI_Topup"].ToString();
                     sub = Convert.ToDecimal(subs.Rows[0]["subsidy_allowed"].ToString());
                     lbl_ut = subs.Rows[0]["unit_code"].ToString();
                 
                    decimal sub1 = Convert.ToDecimal(approvedland);
                    decimal sub2 = sub * sub1;
                     subsidy0 = Math.Round(sub2, 2).ToString();

                    //New pc Code
                    DataTable dt1 = new DataTable();

                
                        try
                        {
                            string stm1 = "";

                            string yearcd = cyear;

                            string distcd = regno.Substring(5, 2);

                            int yr1 = Convert.ToInt32(yearcd);
                            int yr2 = yr1 + 1;

                            string cy = yr1.ToString() + yr2.ToString();


                            stm1 = "select bm.appl_reg_no,caste_code,sch.landtype_code,Agency_ppo from UIHis_sch" + cy + " as sch inner join UIHis" + "_bm" + cy + " as bm on bm.appl_reg_no=sch.appl_reg_no  where bm.appl_reg_no='" + regno + "' and component_type_code='" + comptypecode + "' and component_code='" + componentcode + "' and sub_component_code='" + subcompcode + "' and crop_item_code='" + cropitemcode + "'";
                            DataTable dt = file.getdataany(stm1, kon);

                            if (dt.Rows.Count > 0)
                            {
                                if (dt.Rows[0]["caste_code"].ToString() == "01" || dt.Rows[0]["caste_code"].ToString() == "02")
                                {

                                    if (dt.Rows[0]["Agency_ppo"].ToString() == "")
                                    {
                                        lbl_Agy = "Self";
                                        stm1 = "select bm.component_type_code,bm.component_code,bm.sub_component_code, bm.crop_item_code,crop.crop_item_name,bm.unit_code,bm.subsidy_allowed,bm.Land_eligibility,bm.pb_npb,bm.Is_req,bm.subsidy_unit,bm.unit_cost as fyr_assistance,bm.GOI_SHM,bm.GOI_uihis,bm.GOI_Topup,bm.RateofAssistance,socail_status,Landowner_LL,Additionaltoup_subsidyunderMIDH, AdditionalTop_upsubsidypercent,Additionaltopup_subsidyextra, SubsidyIHDSCSPpercent, Totaltoupsubsidyandscspamt, FinalsubsidyAmt as syr_assistance,'0' as tyr_assistance,Subsicidy_percentage,Landown_name,caste_name,prod.estimate_sub_component_name  from subsidy_master_ap10_new as bm inner join landown_master as ll on ll.Landown_code=bm.Landowner_LL Inner Join caste_master as c on  c.caste_code=bm.socail_status INNER JOIN crop_item_master crop ON bm.component_type_code = crop.component_type_code and bm.component_code = crop.component_code and bm.sub_component_code = crop.sub_component_code and bm.crop_item_code = crop.crop_item_code and crop.year_code='" + cyear + "'  INNER JOIN estimate_sub_components_master as prod ON prod.estimate_component_code ='42' and prod.estimate_sub_component_code ='01' where bm.component_type_code='" + comptypecode + "' and bm.component_code='" + componentcode + "' and bm.sub_component_code='" + subcompcode + "' and bm.crop_item_code='" + cropitemcode + "' and bm.year_code='" + cyear + "' and socail_status='01' and Own_Leased='" + dt.Rows[0]["landtype_code"].ToString() + "' and Agy_Emp='S'";
                                        dt1 = file.getdataany(stm1, kon);

                                    }
                                    else
                                    {
                                        try
                                        {
                                            DataTable agt = new DataTable();
                                            agt = councildata.getagencies(dt.Rows[0]["Agency_ppo"].ToString(), kon);

                                            lbl_Agy = "Agency-Empanelled-" + agt.Rows[0]["nameof_company"].ToString();

                                        }
                                        catch
                                        {

                                        }
                                        stm1 = "select bm.component_type_code,bm.component_code,bm.sub_component_code, bm.crop_item_code,crop.crop_item_name,bm.unit_code,bm.subsidy_allowed,bm.Land_eligibility,bm.pb_npb,bm.Is_req,bm.subsidy_unit,bm.unit_cost as fyr_assistance,bm.GOI_SHM,bm.GOI_uihis,bm.GOI_Topup,bm.RateofAssistance,socail_status,Landowner_LL,Additionaltoup_subsidyunderMIDH, AdditionalTop_upsubsidypercent,Additionaltopup_subsidyextra, SubsidyIHDSCSPpercent, Totaltoupsubsidyandscspamt, FinalsubsidyAmt as syr_assistance,'0' as tyr_assistance,Subsicidy_percentage,Landown_name,caste_name,prod.estimate_sub_component_name  from subsidy_master_ap10_new as bm inner join landown_master as ll on ll.Landown_code=bm.Landowner_LL Inner Join caste_master as c on  c.caste_code=bm.socail_status INNER JOIN crop_item_master crop ON bm.component_type_code = crop.component_type_code and bm.component_code = crop.component_code and bm.sub_component_code = crop.sub_component_code and bm.crop_item_code = crop.crop_item_code and crop.year_code='" + cyear + "'  INNER JOIN estimate_sub_components_master as prod ON prod.estimate_component_code ='42' and prod.estimate_sub_component_code ='01' where bm.component_type_code='" + comptypecode + "' and bm.component_code='" + componentcode + "' and bm.sub_component_code='" + subcompcode + "' and bm.crop_item_code='" + cropitemcode + "' and bm.year_code='" + cyear + "' and socail_status='01' and Own_Leased='" + dt.Rows[0]["landtype_code"].ToString() + "' and Agy_Emp='A'";
                                        dt1 = file.getdataany(stm1, kon);

                                    }
                                }
                                else
                                {

                                    if (dt.Rows[0]["Agency_ppo"].ToString() == "")
                                    {
                                        lbl_Agy = "Self";
                                        stm1 = "select bm.component_type_code,bm.component_code,bm.sub_component_code, bm.crop_item_code,crop.crop_item_name,bm.unit_code,bm.subsidy_allowed,bm.Land_eligibility,bm.pb_npb,bm.Is_req,bm.subsidy_unit,bm.unit_cost as fyr_assistance,bm.GOI_SHM,bm.GOI_uihis,bm.GOI_Topup,bm.RateofAssistance,socail_status,Landowner_LL,Additionaltoup_subsidyunderMIDH, AdditionalTop_upsubsidypercent,Additionaltopup_subsidyextra, SubsidyIHDSCSPpercent, Totaltoupsubsidyandscspamt, FinalsubsidyAmt as syr_assistance,'0' as tyr_assistance,Subsicidy_percentage,Landown_name,caste_name,prod.estimate_sub_component_name  from subsidy_master_ap10_new as bm inner join landown_master as ll on ll.Landown_code=bm.Landowner_LL Inner Join caste_master as c on  c.caste_code=bm.socail_status INNER JOIN crop_item_master crop ON bm.component_type_code = crop.component_type_code and bm.component_code = crop.component_code and bm.sub_component_code = crop.sub_component_code and bm.crop_item_code = crop.crop_item_code and crop.year_code='" + cyear + "'  INNER JOIN estimate_sub_components_master as prod ON prod.estimate_component_code ='42' and prod.estimate_sub_component_code ='01' where bm.component_type_code='" + comptypecode + "' and bm.component_code='" + componentcode + "' and bm.sub_component_code='" + subcompcode + "' and bm.crop_item_code='" + cropitemcode + "' and bm.year_code='" + cyear + "' and socail_status='04' and Own_Leased='" + dt.Rows[0]["landtype_code"].ToString() + "' and Agy_Emp='S'";
                                        dt1 = file.getdataany(stm1, kon);

                                    }
                                    else
                                    {
                                        try
                                        {
                                            DataTable agt = new DataTable();
                                            agt = councildata.getagencies(dt.Rows[0]["Agency_ppo"].ToString(), kon);

                                            lbl_Agy = "Agency-Empanelled-" + agt.Rows[0]["nameof_company"].ToString();

                                        }
                                        catch
                                        {

                                        }
                                        stm1 = "select bm.component_type_code,bm.component_code,bm.sub_component_code, bm.crop_item_code,crop.crop_item_name,bm.unit_code,bm.subsidy_allowed,bm.Land_eligibility,bm.pb_npb,bm.Is_req,bm.subsidy_unit,bm.unit_cost as fyr_assistance,bm.GOI_SHM,bm.GOI_uihis,bm.GOI_Topup,bm.RateofAssistance,socail_status,Landowner_LL,Additionaltoup_subsidyunderMIDH, AdditionalTop_upsubsidypercent,Additionaltopup_subsidyextra, SubsidyIHDSCSPpercent, Totaltoupsubsidyandscspamt, FinalsubsidyAmt as syr_assistance,'0' as tyr_assistance,Subsicidy_percentage,Landown_name,caste_name,prod.estimate_sub_component_name  from subsidy_master_ap10_new as bm inner join landown_master as ll on ll.Landown_code=bm.Landowner_LL Inner Join caste_master as c on  c.caste_code=bm.socail_status INNER JOIN crop_item_master crop ON bm.component_type_code = crop.component_type_code and bm.component_code = crop.component_code and bm.sub_component_code = crop.sub_component_code and bm.crop_item_code = crop.crop_item_code and crop.year_code='" + cyear + "'  INNER JOIN estimate_sub_components_master as prod ON prod.estimate_component_code ='42' and prod.estimate_sub_component_code ='01' where bm.component_type_code='" + comptypecode + "' and bm.component_code='" + componentcode + "' and bm.sub_component_code='" + subcompcode + "' and bm.crop_item_code='" + cropitemcode + "' and bm.year_code='" + cyear + "' and socail_status='04' and Own_Leased='" + dt.Rows[0]["landtype_code"].ToString() + "' and Agy_Emp='A'";
                                        dt1 = file.getdataany(stm1, kon);

                                    }
                                }

                                CS = dt1.Rows[0]["GOI_uihis"].ToString();
                                SS = dt1.Rows[0]["GOI_SHM"].ToString();
                                TS = dt1.Rows[0]["GOI_Topup"].ToString();



                                subsidy = dt1.Rows[0]["syr_assistance"].ToString();

                                try
                                {

                                    if (TS == "0.00")
                                    {
                                        TS = (Convert.ToDecimal(dt1.Rows[0]["syr_assistance"]) - (Convert.ToDecimal(dt1.Rows[0]["GOI_uihis"]) + Convert.ToDecimal(dt1.Rows[0]["GOI_SHM"]))).ToString();
                                    }
                                    else { }


                                    decimal subpc = Convert.ToDecimal(Convert.ToDecimal(dt1.Rows[0]["GOI_uihis"]) + Convert.ToDecimal(dt1.Rows[0]["GOI_SHM"]));

                                    decimal sub1pc = Convert.ToDecimal(approvedland);
                                    decimal sub2pc = subpc * sub1pc;
                                    subsidy0 = Math.Round(sub2pc, 2).ToString();

                                    subsidy1 = Math.Round((sub1pc * Convert.ToDecimal(TS)), 2).ToString();
                                    txt_topup = subsidy1;
                                }
                                catch { }
                                if (txt_topup == "" || txt_topup == "0")
                                {
                                    txt_topup = "0.00";
                                    subsidy1 = "0.00";
                                }

                            }
                        }
                        catch { }
                    


                    //

                }
                catch
                {

                }



                //End

                DataTable cdata = mdata.getinputproductgroupexist(comptypecode, componentcode, subcompcode, cropitemcode, cyear, kon);

                if (cdata.Rows.Count > 0)
                {
                    EstimateCalculationGridRespPC grid = new();
                    List<EstimatecalculationModelPC> estModel = new();




                    for (int i = 0; i < cdata.Rows.Count; i++)
                    {
                        DataTable compdt = file.getbeninputdetailsI(regno, comptypecode, componentcode, subcompcode, cropitemcode, cdata.Rows[i]["product_group_code"].ToString(), kon, cyear);
                        if (compdt.Rows.Count <= 0)
                        {
                          compdt = file.getinputassistance(cdata.Rows[i]["product_group_code"].ToString(), comptypecode, componentcode, subcompcode, cropitemcode, cyear, approvedland, kon);
                        }
                        if (compdt != null && compdt.Rows.Count == 0)
                        {
                            return BadRequest(new { Message = "Component Not found" });
                        }



                        if (i == 0)
                        {
                            lblspacing = compdt.Rows[0]["spacing"].ToString();
                            lblplants = compdt.Rows[0]["no_plants"].ToString();
                        }

                        for (int k = 0; k < compdt.Rows.Count; k++)
                        {
                            var est = new EstimatecalculationModelPC
                            {
                                parentCompName = i + 1 + " . " + cdata.Rows[i]["product_group_name"].ToString(),
                                compname = k + 1 + " . " + compdt.Rows[k]["product_name"].ToString(),
                                fyr_assistance = compdt.Rows[k]["fyr_assistance"].ToString(),
                                syr_assistance = compdt.Rows[k]["syr_assistance"].ToString(),
                                tyr_assistance = Convert.ToString(Convert.ToDecimal(subsidy0) + Convert.ToDecimal(subsidy1)),
                                product_code = compdt.Rows[k]["product_code"].ToString(),
                                product_Group_code = compdt.Rows[k]["product_group_code"].ToString(),
                                Total_Assistance = compdt.Rows[k]["total_assistance"].ToString(),
                                unit_desc = compdt.Rows[k]["unit_desc"].ToString(),

                                Centralshare = CS,
                                Stateshare = SS,
                                Topupshare = TS,
                                Eligiblesub = subsidy,
                                Subtogive = subsidy0,
                                Difftopup = subsidy1,
                                topup = txt_topup


                            };
                            estModel.Add(est);
                        }


                    }
                    grid.compDetails = estModel;
                    grid.fyr_assistance_Total = f1;
                    grid.syr_assistance_Total = f2;
                    grid.tyr_assistance_Total = f3;


                    return Ok(new
                    {
                        topuptext = topuptext,
                        istopupenabled = istopupenabled,
                        EstModel = grid,
                        lblspacing = lblspacing,
                        lblplants = lblplants
                    });
                }
                else
                {
                    return BadRequest(new { Message = "No Data is Available" });
                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        [HttpGet("Hos_EstimateProceedingPrint_pageLoad")]
        public IActionResult Hos_EstimateProceedingPrint_pageLoad(string statecd, string distcd, string deptcd, string adhcd, string ho_code, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();


                int s2 = Convert.ToInt32(s1) + 1;

                object data = cxt.load_EstimateProceedingPrint_data(statecd, distcd, s1, adhcd, ho_code, "", "", "", "", "", "", "", kon);

                if (data == null)
                {
                    var resp = new
                    {
                        Message = "No Records For Approval",
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        StateInfo = stateInfo,
                        DistrictInfo = DistrictName,
                        Years = StaticFunctions.ConvertDataTableToList(year)
                    };
                    return Ok(resp);
                }

                var response = new
                {
                    dt = data,
                    Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                    SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                    StateInfo = stateInfo,
                    DistrictInfo = DistrictName,
                    Years = StaticFunctions.ConvertDataTableToList(year)
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Interal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_EPP_OnCompChange")]
        public IActionResult Hos_EPP_OnCompChange(string statecd, string distcd, string deptcd, string adhcd, string ho_code, string compTypecd, string compcd, string selectedYear, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;

                DataTable dtSubcomp = _data.getddlist("Subcomp", kon);

                object data = cxt.load_EstimateProceedingPrint_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, "", "", "", "", kon);

                var resp = new
                {
                    Subcomponents = StaticFunctions.ConvertDataTableToList(dtSubcomp),
                    dt = data
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_EPP_OnSubCompChange")]
        public IActionResult Hos_EPP_OnSubCompChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string selectedYear, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;

                DataTable dtCrop = _data.getddlist("Crop", kon);

                if (dtCrop.Rows.Count > 0)
                {
                    object data = cxt.load_EstimateProceedingPrint_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, "", "", "", kon);

                    var resp1 = new
                    {
                        CropItems = StaticFunctions.ConvertDataTableToList(dtCrop),
                        dt = data
                    };
                    return Ok(resp1);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_EPP_OnCropItemChange")]
        public IActionResult Hos_EPP_OnCropItemChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string selectedYear, string kon)
        {
            try
            {
                object data = cxt.load_EstimateProceedingPrint_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, cropItemcd, "", "", kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_EPP_YearChange")]
        public IActionResult Hos_EPP_YearChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string dateofApplication, string selectedYear, string kon)
        {
            try
            {
                object data = cxt.load_EstimateProceedingPrint_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, cropItemcd, "", "", kon);
                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_EPP_OnCalendarChange")]
        public IActionResult Hos_EPP_OnCalendarChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string dateofApplication, string selectedYear, string kon)
        {
            try
            {
                object data = cxt.load_EstimateProceedingPrint_data(statecd, distcd, selectedYear, adhcd, ho_code, dateofApplication, compTypecd, compcd, subCompcd, cropItemcd, "", "", kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_EPP_OnBenNameChange")]
        public IActionResult Hos_EPP_OnBenNameChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string benName, string selectedYear, string kon)
        {
            dt = new DataTable();
            try
            {
                object data = cxt.load_EstimateProceedingPrint_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, cropItemcd, benName, "", kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_EPP_OnBenIdChange")]
        public IActionResult Hos_EPP_OnBenIdChange(string statecd, string distcd, string adhcd, string ho_code, string subCompcd, string compcd, string compTypecd, string cropItemcd, string benRegno, string selectedYear, string kon)
        {
            dt = new DataTable();
            try
            {
                if (string.IsNullOrWhiteSpace(benRegno))
                {
                    return BadRequest(new { Message = "Please Enter Valid Registration No" });
                }

                benRegno = benRegno.Trim();

                object data = cxt.load_EstimateProceedingPrint_data(statecd, distcd, selectedYear, adhcd, ho_code, "", compTypecd, compcd, subCompcd, cropItemcd, "", benRegno, kon);

                var resp1 = new
                {
                    dt = data
                };
                return Ok(resp1);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_EPP_Estimate_generate")]
        public IActionResult Hos_EPP_Estimate_generate(string statecd, string distcd, string adhcd, string ho_code, string benRegno, string comptypecd, string compcd, string subcomp, string cropItemcd, string applicantname, string kon)
        {
            dt = new DataTable();
            string txt_topup = "0";
            string lblspacing = "";
            string lblplants = "";
            string codes = "";
            decimal f1 = 0, f2 = 0, f3 = 0;
            try
            {
                string selectedYear = cxt.GetYearCodeByRegno(benRegno);
                DataTable adh, ho, comptype, dtState, dtDist;
                comptype = samp.getcompotypes(kon);

                dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                adh = log.getadh(statecd, distcd, kon);

                DataRow[] adhRows = adh.Select($"adh_code = '{adhcd}'");
                var adhInfo = adhRows.Select(row => new { OfficerCode = row["adh_code"], officer_name = row["officer_name"], }).ToList();

                ho = samp.gethos(statecd, distcd, adhcd, kon);

                DataRow[] HoRows = ho.Select($"ho_code = '{ho_code}'");
                var hoInfo = HoRows.Select(row => new { ho_Code = row["ho_code"], ho_name = row["ho_name"], }).ToList();


                tabname = cxt.tabnameforws_by_regno(benRegno);

                int inc = 0, sta = 0;
                DataTable data = file.getbenidetailss(benRegno, tabname, comptypecd, compcd, subcomp, cropItemcd, kon);


                if (data.Rows.Count <= 0)
                {
                    return BadRequest(new { Message = "No data found" });
                }
                sta = data.Rows.Count - 1;

                comptypecd = data.Rows[inc]["component_type_code"].ToString();
                compcd = data.Rows[inc]["component_code"].ToString();
                subcomp = data.Rows[inc]["sub_component_code"].ToString();
                cropItemcd = data.Rows[inc]["crop_item_code"].ToString();


                DataTable topup = file.getbenidetailss(benRegno, tabname, comptypecd, compcd, subcomp, cropItemcd, selectedYear, kon);
                if (topup.Rows.Count > 0)
                {
                    txt_topup = topup.Rows[0]["topup"].ToString();
                }

                string comptypeName = file.getcomponenttypename(comptypecd, kon);
                string componentName = file.getcomponetname(comptypecd, compcd, kon);
                string subcompName = file.gesubcompname(comptypecd, compcd, subcomp, kon);
                string cropItemName = file.getcropname(comptypecd, compcd, subcomp, cropItemcd, kon);
                string regNo = data.Rows[inc]["appl_reg_no"].ToString();

                string LandApplied = data.Rows[inc]["land_area_applied"].ToString();
                string lblapprovedland = data.Rows[inc]["land_area_sanctioned"].ToString();


                DataTable cdata = mdata.getassistanceproductgroupexist(comptypecd, compcd, subcomp, cropItemcd, selectedYear, kon);

                if (cdata.Rows.Count > 0)
                {
                    EstimateCalculationGridResp grid = new();
                    List<EstimatecalculationModel> estModel = new();
                    for (int i = 0; i < cdata.Rows.Count; i++)
                    {
                        DataTable compdt = file.getassistance(cdata.Rows[i]["estimate_component_code"].ToString(), comptypecd, compcd, subcomp, cropItemcd, selectedYear, lblapprovedland, kon);

                        if (compdt != null && compdt.Rows.Count == 0)
                        {
                            return BadRequest(new { Message = "Component Not found" });
                        }

                        lblspacing = compdt.Rows[0]["spacing"].ToString();
                        lblplants = compdt.Rows[0]["no_plants"].ToString().Substring(0, compdt.Rows[0]["no_plants"].ToString().Length - 4);
                        var est = new EstimatecalculationModel
                        {
                            parentCompName = cdata.Rows[i]["estimate_component_name"].ToString(),
                            compname = compdt.Rows[0]["estimate_sub_component_name"].ToString(),
                            fyr_assistance = compdt.Rows[0]["fyr_assistance"].ToString(),
                            syr_assistance = compdt.Rows[0]["syr_assistance"].ToString(),
                            tyr_assistance = compdt.Rows[0]["tyr_assistance"].ToString(),
                            compcode = compdt.Rows[0]["estimate_component_code"].ToString(),
                            subcompcode = compdt.Rows[0]["estimate_sub_component_code"].ToString(),
                        };
                        estModel.Add(est);

                        for (int j = 0; j <= compdt.Rows.Count - 1; j++)
                        {
                            try
                            {
                                codes += compdt.Rows[j][0].ToString() + "," + compdt.Rows[j][1].ToString() + ",";
                                f1 = f1 + Convert.ToDecimal(compdt.Rows[j]["fyr_assistance"].ToString());
                                f2 = f2 + Convert.ToDecimal(compdt.Rows[j]["syr_assistance"].ToString());
                                f3 = f3 + Convert.ToDecimal(compdt.Rows[j]["tyr_assistance"].ToString());
                            }
                            catch
                            {
                            }
                        }
                    }
                    grid.compDetails = estModel;
                    grid.fyr_assistance_Total = f1;
                    grid.syr_assistance_Total = f2;
                    grid.tyr_assistance_Total = f3;


                    return Ok(new
                    {
                        topuptext = txt_topup,
                        EstModel = grid,
                        lblspacing = lblspacing,
                        lblplants = lblplants,
                        StateInfo = stateInfo,
                        DistrictInfo = districtInfo,
                        AdhInfo = adhInfo,
                        HoInfo = hoInfo,
                        CompTypeName = comptypeName,
                        ComponentName = componentName,
                        SubcompName = subcompName,
                        CropItemName = cropItemName,
                        RegNo = regNo,
                        Benname = applicantname,
                        LandAppl = LandApplied,
                        LandAppr = lblapprovedland
                    });
                }
                else
                {
                    return BadRequest(new { Message = "No Data is Available" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_EPP_Estimate_ProceedingInEng")]
        public IActionResult Hos_EPP_Estimate_ProceedingInEng(string statecd, string distcd, string adhcd, string ho_code, string benRegno, string comptypecd, string compcd, string subcomp, string cropItemcd, string applicantname, string kon)
        {
            try
            {
                dt = new DataTable();
                string selectedYear = cxt.GetYearCodeByRegno(benRegno);
                string year = selectedYear;
                string tabname = cxt.tablename_by_regno(benRegno);
                string tabnamews = cxt.tabnameforws_by_regno(benRegno);
                int yearno = Convert.ToInt32(year) + 1;
                string year1 = Convert.ToString(yearno);
                int inc = 0;

                DataTable yeardt = samp.getyears(kon);

                DataRow[] YearRows = yeardt.Select($"year_code = '{selectedYear}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                dt = file.getbenproceedings(benRegno, tabname, tabnamews, comptypecd, compcd, subcomp, cropItemcd, kon);

                if (kon == "11")
                {
                    dt.Rows[inc]["approved_date"] = dt.Rows[inc]["date_appl"].ToString();
                }

                DataTable bdt = file.getbensanproceedings(benRegno, comptypecd, compcd, subcomp, cropItemcd, selectedYear, kon);
                string lblsancamt = "";
                try
                {
                    decimal count = 0;

                    for (int i = 0; i <= bdt.Rows.Count - 1; i++)
                    {
                        if (bdt.Rows[i]["syr_assistance"].ToString() != null)
                        {

                            count = count + Convert.ToDecimal(bdt.Rows[i]["syr_assistance"].ToString());
                        }
                        else
                        {
                            count = count + 0;
                        }
                    }


                    lblsancamt = Convert.ToString(count);
                }
                catch
                {
                    lblsancamt = "";
                }

                dt.Rows[inc]["component_code"] = file.getcomponetname(comptypecd, compcd, kon);
                dt.Rows[inc]["sub_component_code"] = file.gesubcompname(comptypecd, compcd, subcomp, kon);
                dt.Rows[inc]["crop_item_code"] = file.getcropname(comptypecd, compcd, subcomp, cropItemcd, kon);



                string lbladhname = samp.getadhname(dt.Rows[inc]["state_code"].ToString(), dt.Rows[inc]["district_code"].ToString(), dt.Rows[inc]["adh_code"].ToString(), kon);
                string lblhoname = samp.gethoname(dt.Rows[inc]["state_code"].ToString(), dt.Rows[inc]["district_code"].ToString(), dt.Rows[inc]["adh_code"].ToString(), dt.Rows[inc]["ho_code"].ToString(), kon);
                string lblhoname2 = samp.gethoname(dt.Rows[inc]["state_code"].ToString(), dt.Rows[inc]["district_code"].ToString(), dt.Rows[inc]["adh_code"].ToString(), dt.Rows[inc]["ho_code"].ToString(), kon);
                string lblhoname3 = samp.gethoname(dt.Rows[inc]["state_code"].ToString(), dt.Rows[inc]["district_code"].ToString(), dt.Rows[inc]["adh_code"].ToString(), dt.Rows[inc]["ho_code"].ToString(), kon);
                string lblcategory = samp.getcategoryname(dt.Rows[inc]["category_code"].ToString(), kon);
                string lblhomobno = samp.gethomobno(dt.Rows[inc]["state_code"].ToString(), dt.Rows[inc]["district_code"].ToString(), dt.Rows[inc]["adh_code"].ToString(), dt.Rows[inc]["ho_code"].ToString(), kon);
                string lbldistrict = samp.getDistnm(dt.Rows[inc]["state_code"].ToString(), dt.Rows[inc]["district_code"].ToString(), kon).ToUpper();
                string lblmandal = samp.getmandnm(dt.Rows[inc]["state_code"].ToString(), dt.Rows[inc]["district_code"].ToString(), dt.Rows[inc]["mandal_code"].ToString(), kon);
                string lblvillage = samp.getvillagenm(dt.Rows[inc]["state_code"].ToString(), dt.Rows[inc]["district_code"].ToString(), dt.Rows[inc]["mandal_code"].ToString(), dt.Rows[inc]["panchayat_code"].ToString(), dt.Rows[inc]["village_code"].ToString(), kon);

                var lblDetails = new
                {
                    lbladhname = lbladhname,
                    lblhoname = lblhoname,
                    lblcategory = lblcategory,
                    lblhomobno = lblhomobno,
                    lbldistrict = lbldistrict,
                    lblmandal = lblmandal,
                    lblvillage = lblvillage,
                    lblsancamt = lblsancamt,
                    FinYear = finYear
                };

                dt1 = file.getproceed(comptypecd, compcd, subcomp, cropItemcd, kon);

                var resp = new
                {
                    data = StaticFunctions.ConvertDataTableToList(dt),
                    data1 = StaticFunctions.ConvertDataTableToList(dt1),
                    LableDetails = lblDetails,

                };

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_EPP_Estimate_Inputpackage_Print")]
        public IActionResult Hos_EPP_Estimate_Inputpackage(string statecd, string distcd, string adhcd, string ho_code, string benRegno, string comptypecd, string compcd, string subcomp, string cropItemcd, string kon)
        {
            try
            {
                string lblspacing = "";
                string lblplants = "";
                string lblapprovedland = "";
                DataTable adh, ho, comptype, dtState, dtDist;
                comptype = samp.getcompotypes(kon);

                string selectedYear = cxt.GetYearCodeByRegno(benRegno);

                dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                adh = log.getadh(statecd, distcd, kon);

                DataRow[] adhRows = adh.Select($"adh_code = '{adhcd}'");
                var adhInfo = adhRows.Select(row => new { OfficerCode = row["adh_code"], officer_name = row["officer_name"], }).ToList();

                ho = samp.gethos(statecd, distcd, adhcd, kon);

                DataRow[] HoRows = ho.Select($"ho_code = '{ho_code}'");
                var hoInfo = HoRows.Select(row => new { ho_Code = row["ho_code"], ho_name = row["ho_name"], }).ToList();

                string chkdata = target.checkdisttargets(statecd, distcd, adhcd, ho_code, selectedYear, kon);
                tabname = cxt.tabnameforws_by_regno(benRegno);
                string subcompcd = subcomp;
                string cropitemcode = cropItemcd;

                DataTable data = file.getbenidetailss(benRegno, tabname, comptypecd, compcd, subcompcd, cropitemcode, kon);


                int inc = 0;
                if (data.Rows.Count > 0)
                {
                    comptypecd = data.Rows[inc]["component_type_code"].ToString();
                    compcd = data.Rows[inc]["component_code"].ToString();
                    subcompcd = data.Rows[inc]["sub_component_code"].ToString();
                    cropitemcode = data.Rows[inc]["crop_item_code"].ToString();
                    lblapprovedland = data.Rows[inc]["land_area_sanctioned"].ToString();

                    data.Rows[inc]["component_type_code"] = file.getcomponenttypename(comptypecd, kon);
                    data.Rows[inc]["component_code"] = file.getcomponetname(comptypecd, compcd, kon);
                    data.Rows[inc]["sub_component_code"] = file.gesubcompname(comptypecd, compcd, subcompcd, kon);
                    data.Rows[inc]["crop_item_code"] = file.getcropname(comptypecd, compcd, subcompcd, cropitemcode, kon);
                }
                else
                {
                    return BadRequest(new { Message = "Try Again Later" });
                }

                DataTable cdata = mdata.getinputproductgroupexist(comptypecd, compcd, subcomp, cropitemcode, selectedYear, kon);


                if (cdata.Rows.Count > 0)
                {
                    EstimateCalculationGridResp grid = new();
                    List<EstimatecalculationModel> estModel = new();
                    for (int i = 0; i < cdata.Rows.Count; i++)
                    {
                        DataTable compdt = file.getinputassistance(cdata.Rows[i]["product_group_code"].ToString(), comptypecd, compcd, subcompcd, cropitemcode, selectedYear, lblapprovedland, kon);

                        if (compdt != null && compdt.Rows.Count == 0)
                        {
                            return BadRequest(new { Message = "Component Not found" });
                        }

                        if (i == 0)
                        {
                            lblspacing = compdt.Rows[0]["spacing"].ToString();
                            lblplants = compdt.Rows[0]["no_plants"].ToString().Substring(0, compdt.Rows[0]["no_plants"].ToString().Length - 4);
                        }

                        for (int k = 0; k < compdt.Rows.Count; k++)
                        {
                            var est = new EstimatecalculationModel
                            {
                                parentCompName = cdata.Rows[i]["product_group_name"].ToString(),
                                compname = compdt.Rows[k]["product_name"].ToString(),
                                fyr_assistance = compdt.Rows[k]["fyr_assistance"].ToString(),
                                syr_assistance = compdt.Rows[k]["syr_assistance"].ToString(),
                                tyr_assistance = compdt.Rows[k]["tyr_assistance"].ToString(),
                                product_code = compdt.Rows[k]["product_code"].ToString(),
                                product_Group_code = compdt.Rows[k]["product_group_code"].ToString(),
                                unit_desc = compdt.Rows[k]["unit_desc"].ToString(),
                                Total_Assistance = compdt.Rows[k]["total_assistance"].ToString()
                            };
                            estModel.Add(est);
                        }


                    }
                    grid.compDetails = estModel;


                    return Ok(new
                    {
                        dt = StaticFunctions.ConvertDataTableToList(data),
                        StateInfo = stateInfo,
                        DistrictInfo = districtInfo,
                        AdhInfo = adhInfo,
                        HoInfo = hoInfo,
                        EstModel = grid,
                        lblspacing = lblspacing,
                        lblplants = lblplants
                    });
                }
                else
                {
                    return BadRequest(new { Message = "No Data is Available" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_EPP_farmerIdcard")]
        public async Task<IActionResult> Hos_EPP_farmerIdcard(string benRegno, string kon)
        {
            try
            {
                string selectedYearcd = cxt.GetYearCodeByRegno(benRegno);

                FarmerIdResp data = await cxt.GetFarmerIddetails(benRegno, selectedYearcd, kon);

                if (!data.Success)
                {
                    return BadRequest(new { Message = data.Message });
                }

                var JsonDt = StaticFunctions.ConvertDataTableToList(data.dt);
                var JsonDt1 = StaticFunctions.ConvertDataTableToList(data.dt1);

                return Ok(new { dt = JsonDt, dt1 = JsonDt1, ImageUrl = data.ImgUrl });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }

        [HttpPost("Hos_EPP_ConfirmPrinting")]
        public IActionResult Hos_EPP_ConfirmPrinting_UpdateGrievances([FromBody] List<LFE_ForwardTocounsilling> req, [FromQuery] string stateCode, [FromQuery] string districtCode, [FromQuery] string kon)
        {
            if (req == null || req.Count == 0)
            {
                return BadRequest("No grievances provided.");
            }

            string wstab = cxt.tabnameforws_by_regno(req[0].benRegno);

            foreach (var grievance in req)
            {
                string bno = grievance.benRegno;

                DataTable dst = file.FiledatawsAa(bno, stateCode, districtCode, wstab, kon);

                if (dst.Rows.Count != 0 && !string.IsNullOrEmpty(dst.Rows[0][0].ToString()))
                {
                    string stm = "UPDATE " + wstab + " SET est_proced_farmer='y' WHERE appl_reg_no='" + bno + "' and component_type_code='" + grievance.component_type_code + "' and component_code='" + grievance.component_code + "' and sub_component_code='" + grievance.sub_component_code + "' and crop_item_code='" + grievance.crop_item_code + "' ";

                    file.updateFillingep(stm, kon);
                }
                else
                {
                    return BadRequest(new { Message = $"No data found or ADH not approved for Bno: {bno}" });
                }
            }

            return Ok(new { Message = "Grievances updated successfully." });
        }

        [HttpGet("Hos_WorkProgress_pageLoad")]
        public IActionResult Hos_WorkProgress_pageLoad(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";


                _data.Departmentcode = deptcd;
                _data.Scheme = "01";
                DataTable dtCompType = new DataTable();
                dtCompType = _data.getddlist("Comptype", kon);



                int s2 = Convert.ToInt32(s1) + 1;

                object data = cxt.Load_WorkProgress_data(statecd, distcd, s1, adhcd, ho_code, "", "", "", "", kon, "", "", "");

                var response = new
                {
                    dt1 = data,
                    Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                    ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                    StateInfo = stateInfo,
                    DistrictInfo = DistrictName,
                    Years = StaticFunctions.ConvertDataTableToList(year)
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_WP_OnSchemeChange")]
        public IActionResult Hos_WP_OnSchemeChange(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string selectedYearcd, string SchemeCode, string kon)
        {
            try
            {
                _data.Departmentcode = deptcd;
                _data.Scheme = SchemeCode;
                DataTable dtCompType = objBenFun.GetComponentType(kon);


                object data = cxt.Load_WorkProgress_data(statecd, distcd, selectedYearcd, adhcd, ho_code, "", "", "", "", kon, "", "", "");

                var response = new
                {
                    dt1 = data,
                    ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_WP_OnCompTypeChange")]
        public IActionResult Hos_WP_OnCompTypeChange(string statecd, string adhcd, string ho_code, string selectedYearcd, string distcd, string compTypecd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                DataTable dtComponent = _data.getddlist("Comp", kon);
                object data = cxt.Load_WorkProgress_data(statecd, distcd, selectedYearcd, adhcd, ho_code, compTypecd, "", "", "", kon, "", "", "");
                var response = new
                {
                    dt1 = data,
                    Components = StaticFunctions.ConvertDataTableToList(dtComponent),
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_WP_OnCompChange")]
        public IActionResult Hos_WP_OnCompChange(string statecd, string adhcd, string ho_code, string selectedYearcd, string distcd, string SchemeCode, string compTypecd, string compcd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                DataTable dtSubComponents = _data.getddlist("Subcomp", kon);
                object data = cxt.Load_WorkProgress_data(statecd, distcd, selectedYearcd, adhcd, ho_code, compTypecd, compcd, "", "", kon, "", "", "");
                var response = new
                {
                    dt1 = data,
                    SubComponents = StaticFunctions.ConvertDataTableToList(dtSubComponents),
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_WP_OnSubCompChange")]
        public IActionResult Hos_WP_OnSubCompChange(string statecd, string adhcd, string ho_code, string selectedYearcd, string distcd, string SchemeCode, string compTypecd, string compcd, string subcompcd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subcompcd;
                DataTable dtCrop = _data.getddlist("Crop", kon);
                object data = cxt.Load_WorkProgress_data(statecd, distcd, selectedYearcd, adhcd, ho_code, compTypecd, compcd, subcompcd, "", kon, "", "", "");
                var response = new
                {
                    dt1 = data,
                    dtCrop = StaticFunctions.ConvertDataTableToList(dtCrop),
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_WP_OnCropItemChange")]
        public IActionResult Hos_WP_OnCropItemChange(string statecd, string adhcd, string ho_code, string selectedYearcd, string distcd, string SchemeCode, string compTypecd, string compcd, string subcompcd, string cropItemcd, string kon)
        {
            try
            {

                object data = cxt.Load_WorkProgress_data(statecd, distcd, selectedYearcd, adhcd, ho_code, compTypecd, compcd, subcompcd, cropItemcd, kon, "", "", "");
                var response = new
                {
                    dt1 = data,
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_WP_OnSearchClick")]
        public IActionResult Hos_WP_OnSearchClick(string statecd, string adhcd, string ho_code, string selectedYearcd, string distcd, string kon, string bname = null, string benRegno = null, string dateOfApplication = null, string compTypecd = null, string compcd = null, string subcompcd = null, string cropItemcd = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dateOfApplication) && string.IsNullOrWhiteSpace(bname) && string.IsNullOrWhiteSpace(benRegno))
                    return BadRequest(new { Message = "Please Enter Name or benregno" });


                object data = cxt.Load_WorkProgress_data(statecd, distcd, selectedYearcd, adhcd, ho_code, compTypecd, compcd, subcompcd, cropItemcd, kon, dateOfApplication, bname, benRegno);
                var response = new
                {
                    dt1 = data,
                };

                return Ok(response);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_WP_OnCheckBoxClick")]
        public IActionResult Hos_WP_OnSearchClick(string ctype, string comp, string scomp, string citem, string kon)
        {
            try
            {
                DataTable dt = file.getworks(ctype, comp, scomp, citem, kon);

                return Ok(StaticFunctions.ConvertDataTableToList(dt));
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_WP_EstimateActual_PageLoad")]
        public IActionResult Hos_WP_EstimateActual_PageLoad(string statecd, string distcd, string adhcd, string ho_code, string benRegno, string comptypecd, string compcd, string subcomp, string cropItemcd, string kon)
        {
            try
            {
                DataTable adh, ho, comptype, dtState, dtDist;
                comptype = samp.getcompotypes(kon);

                dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;
                dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                adh = log.getadh(statecd, distcd, kon);

                DataRow[] adhRows = adh.Select($"adh_code = '{adhcd}'");
                var adhInfo = adhRows.Select(row => new { OfficerCode = row["adh_code"], officer_name = row["officer_name"], }).ToList();

                ho = samp.gethos(statecd, distcd, adhcd, kon);

                DataRow[] HoRows = ho.Select($"ho_code = '{ho_code}'");
                var hoInfo = HoRows.Select(row => new { ho_Code = row["ho_code"], ho_name = row["ho_name"], }).ToList();


                tabname = cxt.tabnameforws_by_regno(benRegno);

                int inc = 0, sta = 0;
                DataTable data = file.getbenidetailss(benRegno, tabname, comptypecd, compcd, subcomp, cropItemcd, kon);

                if (data.Rows.Count <= 0)
                {
                    return BadRequest(new { Message = "No data found" });
                }
                sta = data.Rows.Count - 1;

                comptypecd = data.Rows[inc]["component_type_code"].ToString();
                compcd = data.Rows[inc]["component_code"].ToString();
                subcomp = data.Rows[inc]["sub_component_code"].ToString();
                cropItemcd = data.Rows[inc]["crop_item_code"].ToString();

                string comptypeName = file.getcomponenttypename(comptypecd, kon);
                string componentName = file.getcomponetname(comptypecd, compcd, kon);
                string subcompName = file.gesubcompname(comptypecd, compcd, subcomp, kon);
                string cropItemName = file.getcropname(comptypecd, compcd, subcomp, cropItemcd, kon);
                string regNo = data.Rows[inc]["appl_reg_no"].ToString();

                var resp = new
                {
                    StateInfo = stateInfo,
                    DistrictInfo = districtInfo,
                    AdhInfo = adhInfo,
                    HoInfo = hoInfo,
                    CompTypeName = comptypeName,
                    ComponentName = componentName,
                    SubcompName = subcompName,
                    CropItemName = cropItemName,
                    RegNo = regNo,
                };

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });

            }
        }

        [HttpPost("Hos_WP_EstimateActual_Calculate")]
        public IActionResult Hos_WP_EstimateActual_Calculate(string statecd, string distcd, string adhcd, string ho_code, string benRegno, string comptypecd, string compcd, string subcomp, string cropItemcd, string selectedYear, string kon)
        {
            try
            {
                DataTable cdata = mdata.getassistanceproductgroupexist(comptypecd, compcd, subcomp, cropItemcd, selectedYear, kon);

                DataTable estimate = file.estimate(benRegno, kon);

                var resp = new
                {
                    data1 = StaticFunctions.ConvertDataTableToList(cdata),
                    data2 = StaticFunctions.ConvertDataTableToList(estimate),
                };

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });

            }
        }

        [HttpPost("Hos_WP_EstimateActual_Save")]
        public async Task<IActionResult> Hos_WP_EstimateActual_Save(EstimateRequest request, string kon)
        {
            try
            {
                string result = await cxt.SaveEstimate(request, kon);

                if (result == "0")
                    return BadRequest(new { Message = "Estimate Generated Previously" });

                return Ok(new { Message = "Data Inserted Successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });

            }
        }

        [HttpGet("Hos_WP_InputPackagePrintActual_pageLoad")]
        public IActionResult Hos_WP_InputPackagePrintActual_pageLoad(string statecd, string adhcd, string ho_code, string distcd, string comptypecd, string compcd, string subcompcd, string citem, string benRegno, string kon)
        {
            try
            {
                int inc = 0;
                DataTable adh, ho, comptype, dtState, dtDist;
                comptype = samp.getcompotypes(kon);

                dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                dtDist = _data.getddlist("District", kon);

                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                adh = log.getadh(statecd, distcd, kon);

                DataRow[] adhRows = adh.Select($"adh_code = '{adhcd}'");
                var adhInfo = adhRows.Select(row => new { OfficerCode = row["adh_code"], officer_name = row["officer_name"], }).ToList();

                ho = samp.gethos(statecd, distcd, adhcd, kon);

                DataRow[] HoRows = ho.Select($"ho_code = '{ho_code}'");
                var hoInfo = HoRows.Select(row => new { ho_Code = row["ho_code"], ho_name = row["ho_name"], }).ToList();

                chkdata = target.checkdisttargets(statecd, distcd, adhcd, ho_code, s1, kon);
                tabname = cxt.tabnameforws_by_regno(benRegno);
                DataTable data = file.getbenidetails(benRegno, tabname, comptypecd, compcd, subcompcd, citem, kon);


                data.Rows[inc]["component_type_code"] = file.getcomponenttypename(comptypecd, kon);
                data.Rows[inc]["component_code"] = file.getcomponetname(comptypecd, compcd, kon);
                data.Rows[inc]["sub_component_code"] = file.gesubcompname(comptypecd, compcd, subcompcd, kon);
                data.Rows[inc]["crop_item_code"] = file.getcropname(comptypecd, compcd, subcompcd, citem, kon);


                var resp = new
                {
                    StateInfo = stateInfo,
                    DistrictInfo = districtInfo,
                    AdhInfo = adhInfo,
                    HoInfo = hoInfo,
                    dt = StaticFunctions.ConvertDataTableToList(data)
                };

                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Hos_WP_IPPA_Calculate")]
        public IActionResult Hos_WP_IPPA_Calculate(string regno, string comptypecd, string compcd, string subcomp, string citem, string selectedyear, string landApproved, string topUpShare, string kon)
        {
            try
            {
                DataTable subs = null, cdata = null;
                string topuptext = "", subsidy = "";
                tabname = cxt.tabnameforws_by_regno(regno);
                try
                {

                    try
                    {
                        decimal tpup = 0;
                        subs = samp.getsubsidycrop(comptypecd, compcd, subcomp, citem, selectedyear, kon);
                        decimal sub = Convert.ToDecimal(subs.Rows[0]["subsidy_allowed"].ToString());
                        decimal sub1 = Convert.ToDecimal(landApproved);
                        decimal sub2 = sub * sub1;
                        subsidy = Math.Round(sub2, 2).ToString();
                        try
                        {
                            topuptext = Math.Round((Convert.ToDecimal(topUpShare) * Convert.ToDecimal(sub1)), 2).ToString();
                        }
                        catch
                        { }
                    }
                    catch
                    {

                    }

                    cdata = mdata.getinputproductgroupexist(comptypecd, compcd, subcomp, citem, selectedyear, kon);

                    if (cdata.Rows.Count > 0)
                    {
                        var resp = new
                        {
                            data1 = StaticFunctions.ConvertDataTableToList(cdata),
                            data2 = StaticFunctions.ConvertDataTableToList(subs),
                            subsidyval = subsidy,
                            topupval = topuptext,
                        };
                        return Ok(resp);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Data is Available" });
                    }
                }
                catch
                {
                    return BadRequest(new { Message = "Problem with data" });
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Hos_WP_IPPA_Save")]
        public IActionResult Hos_WP_IPPA_Save([FromBody] InputRequestModel request)
        {
            try
            {
                DataTable coh = new DataTable();
                DataTable icomp = new DataTable(); // Assuming you fetch this from some source

                // Fetch cohver data
                coh = cnts.cohver(request.StateCode, $"{request.CurrentYear}{Convert.ToInt32(request.CurrentYear) + 1}",
                    request.RegNo, request.ComponentType, request.Component, request.SubComponent, request.Crop, request.StateCode);

                if (coh.Rows.Count >= 0)
                {
                    int cnt = 0;
                    string FyrPmA, SyrPmA, TyrPmA, Spacing, No_Plants;
                    string tabname = cxt.tabnameforws_by_regno(request.RegNo);

                    DataTable bdata = file.getbenidetails(request.RegNo, tabname, request.StateCode);
                    string adata = file.getinputsubsidystatus(request.RegNo, request.CurrentYear, request.StateCode);

                    if (bdata.Rows.Count > 0)
                    {
                        string User = request.UserId;
                        foreach (var item in request.RepeaterItems)
                        {
                            foreach (var childItem in item.ChildRepeaterItems)
                            {
                                FyrPmA = childItem.FyrPmA;
                                SyrPmA = childItem.SyrPmA;
                                TyrPmA = childItem.TyrPmA;

                                Spacing = request.Spacing;
                                No_Plants = request.NoPlants;

                                DataTable beninputdata = file.getbeninputdetails(
                                    request.RegNo, request.ComponentType, request.Component, request.SubComponent, request.Crop,
                                    icomp.Rows[cnt]["product_group_code"].ToString(),
                                    icomp.Rows[cnt]["product_code"].ToString(), request.StateCode, request.CurrentYear);

                                if (beninputdata.Rows.Count > 0)
                                {
                                    // Update existing input details
                                    //file.Setupdateinputdetailsho_n_top(
                                    //    request.RegNo, request.ComponentType, request.Component, request.SubComponent, request.Crop,
                                    //    icomp.Rows[cnt]["product_group_code"].ToString(),
                                    //    icomp.Rows[cnt]["product_code"].ToString(), FyrPmA, SyrPmA, TyrPmA,
                                    //    beninputdata.Rows[0]["fyr_assistance"].ToString(), beninputdata.Rows[0]["syr_assistance"].ToString(),
                                    //    beninputdata.Rows[0]["tyr_assistance"].ToString(), request.StateCode, request.Esub, request.TopUp);
                                }
                                else
                                {
                                    // Insert new input details
                                    file.SetInputho_top(
                                        request.StateCode, request.RegNo, request.ComponentType, request.Component, request.SubComponent,
                                        request.Crop, icomp.Rows[cnt]["product_group_code"].ToString(),
                                        icomp.Rows[cnt]["product_code"].ToString(), FyrPmA, SyrPmA, TyrPmA, Spacing, No_Plants,
                                        User, request.CurrentYear, request.Esub, request.TopUp);
                                }

                                cnt++;
                            }
                        }

                        return Ok(new { message = "Data Inserted Successfully" });
                    }
                    else
                    {
                        return Ok(new { message = "Input Package Generated Previously" });
                    }
                }
                else
                {
                    return BadRequest(new { message = "Under Release of Funds. You Are Not Allowed to Change" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal Server Error", error = ex.Message });
            }
        }

        [HttpPost("Hos_WP_AppworkStage")]
        public IActionResult btn_appstage_Click(string regno, string selectedyearcd, string comptypecd, string comp, string subcomp, string citem, string syno, string kon)
        {

            string table = cxt.tablename_by_regno(regno);
            string BenAccNo = bendetails.CheckBenAccNo(table, regno, kon);
            int AccNoLength = Convert.ToInt32(BenAccNo.Length.ToString());
            if (BenAccNo == "")
            {
                return BadRequest(new { Message = "Please Update the Bank Account Number" });
            }
            else if (BenAccNo == null)
            {
                return BadRequest(new { Message = "Please Update the Bank Account Number" });
            }
            else if (AccNoLength <= 5)
            {
                return BadRequest(new { Message = "Your Account Number is Incorrect Please Check it " });
            }
            else
            {

                string yeare = selectedyearcd + (Convert.ToInt32(selectedyearcd) + 1);

                aregno = regno;
                string ctype = comptypecd;
                string scomp = subcomp;
                //citem = Session["citem"].ToString();
                string sno = syno;
                //string Land = Session["Land"].ToString();
                //DataTable dtts = (DataTable)Session["dtts"];
                int Gdct = 0;

                for (int count1 = 0; count1 < 1; count1++)
                {
                    //if ((((CheckBox)grd2.Rows[count1].FindControl("chk_ws")).Checked && ((CheckBox)grd2.Rows[count1].FindControl("chk_ws")).Enabled == true) || ((CheckBox)grd2.Rows[count1].FindControl("chk_ws2")).Checked && ((CheckBox)grd2.Rows[count1].FindControl("chk_ws2")).Enabled == true)
                    //{
                    //    Gdct = Gdct + 1;

                    //    int l, l1;
                    //    FileUpload file1 = (FileUpload)grd2.Rows[count1].FindControl("FileUpload1");
                    //    FileUpload file2 = (FileUpload)grd2.Rows[count1].FindControl("FileUpload2");
                    //    string stage = grd2.Rows[count1].Cells[0].Text.ToString();
                    //    string tabname = tablenamews();
                    //    try
                    //    {

                    //        bool s, s1;

                    //        if (((CheckBox)grd2.Rows[count1].FindControl("chk_ws")).Checked)
                    //        {
                    //            s = true;
                    //        }
                    //        else
                    //        {
                    //            s = false;
                    //        }
                    //        if (((CheckBox)grd2.Rows[count1].FindControl("chk_ws2")).Checked)
                    //        {
                    //            s1 = true;
                    //        }
                    //        else
                    //        {
                    //            s1 = false;
                    //        }

                    //        file.insertStage(aregno, ctype, comp, scomp, citem, sno, stage, s, s1, Land, ddlyear.SelectedValue, kon);

                    //        file.updateStage(aregno, ctype, comp, scomp, citem, sno, stage, s, s1, Land, ddlyear.SelectedValue, kon);

                    //        Panel3.Visible = true;
                    //        btnUpdate.Visible = true;
                    //    }
                    //    catch
                    //    {
                    //    }

                    //}
                    //else if ((((CheckBox)grd2.Rows[count1].FindControl("chk_ws")).Checked && ((CheckBox)grd2.Rows[count1].FindControl("chk_ws")).Enabled == false) || ((CheckBox)grd2.Rows[count1].FindControl("chk_ws2")).Checked && ((CheckBox)grd2.Rows[count1].FindControl("chk_ws2")).Enabled == false)
                    //{
                    //    Gdct = Gdct + 1;
                    //}

                }
                return Ok();
            }
        }

        [HttpGet("Hos_UpdateBenDetails_any_PageLoad")]
        public IActionResult Hos_UpdateBenDetails_any_PageLoad(string kon)
        {
            try
            {
                string yearQ = "select year_code,year_desc from year_master where year_code>='23'";
                object dt = file.getdataany(yearQ, kon);

                if (dt == null)
                {
                    return BadRequest(new { Message = "Something Went Wrong, Try again Later." });
                }

                return Ok(dt);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured." });
            }
        }

        [HttpGet("Hos_UBDA_GetDetails")]
        public IActionResult Hos_UBDA_GetDetails(string BenRegno, string SelectedId, string selectedYearcd, string kon)
        {
            if (BenRegno == "")
            {
                return BadRequest(new { Message = "Enter Valid Benificiary Id" });
            }
            string TextId = "";

            string distcd = BenRegno.Substring(5, 2);
            s1 = string.IsNullOrWhiteSpace(selectedYearcd) ? s1 : selectedYearcd;
            string yearcd = s1 + ((Convert.ToInt32(s1) + 1).ToString());
            string benid = BenRegno.ToString();
            if (SelectedId == "1")
            {
                string idquery = "select Uniqueid2 from ap" + distcd + "_bm" + yearcd + "_npb where appl_reg_no='" + benid + "'";
                DataTable dt = file.getdataany(idquery, kon);
                if (dt.Rows.Count > 0)
                {
                    TextId = dt.Rows[0]["Uniqueid2"].ToString();
                }
            }
            else if (SelectedId == "2")
            {

                string idquery = "select Aadhaar_no from ap" + distcd + "_bm" + yearcd + "_npb where appl_reg_no='" + benid + "'";
                DataTable dt = file.getdataany(idquery, kon);
                if (dt.Rows.Count > 0)
                {
                    TextId = dt.Rows[0]["Aadhaar_no"].ToString();

                }
            }
            else if (SelectedId == "3")
            {

                string idquery = "select Ration_no from ap" + distcd + "_bm" + yearcd + "_npb where appl_reg_no='" + benid + "'";
                DataTable dt = file.getdataany(idquery, kon);
                if (dt.Rows.Count > 0)
                {
                    TextId = dt.Rows[0]["Ration_no"].ToString();

                }
            }
            else if (SelectedId == "4")
            {

                string idquery = "select pan_card_no from ap" + distcd + "_bm" + yearcd + "_npb where appl_reg_no='" + benid + "'";
                DataTable dt = file.getdataany(idquery, kon);
                if (dt.Rows.Count > 0)
                {
                    TextId = dt.Rows[0]["pan_card_no"].ToString();

                }
            }
            else if (SelectedId == "5")
            {

                string idquery = "select Ellection_no from ap" + distcd + "_bm" + yearcd + "_npb where appl_reg_no='" + benid + "'";
                DataTable dt = file.getdataany(idquery, kon);
                if (dt.Rows.Count > 0)
                {
                    TextId = dt.Rows[0]["Ellection_no"].ToString();
                }
            }
            else if (SelectedId == "6")
            {

                string idquery = "select Kissan_card_no from ap" + distcd + "_bm" + yearcd + "_npb where appl_reg_no='" + benid + "'";
                DataTable dt = file.getdataany(idquery, kon);
                if (dt.Rows.Count > 0)
                {
                    TextId = dt.Rows[0]["Kissan_card_no"].ToString();

                }
            }
            else if (SelectedId == "7")
            {

                string idquery = "select Uniqueid1 from ap" + distcd + "_bm" + yearcd + "_npb where appl_reg_no='" + benid + "'";
                DataTable dt = file.getdataany(idquery, kon);
                if (dt.Rows.Count > 0)
                {
                    TextId = dt.Rows[0]["Uniqueid1"].ToString();
                }
            }
            else
            {
                return BadRequest(new { Message = "Enter Select Valid Id" });
            }

            return Ok(new { Id = TextId });
        }

        [HttpGet("Hos_UBDA_UpdateDetails")]
        public IActionResult Hos_UBDA_UpdateDetails(string BenRegno, string SelectedId, string selectedIdText, string selectedYearcd, string kon)
        {
            try
            {

                string distcd = BenRegno.Substring(5, 2);
                s1 = string.IsNullOrWhiteSpace(selectedYearcd) ? s1 : selectedYearcd;
                string yearcd = s1 + ((Convert.ToInt32(s1) + 1).ToString());
                string benid = BenRegno.ToString();

                if (SelectedId == "1")
                {
                    string updquery = "update ap" + distcd + "_bm" + yearcd + "_npb set Uniqueid2='" + selectedIdText + "' where appl_reg_no= '" + benid + "'";
                    DataTable dt = file.getdataany(updquery, kon);

                }
                else if (SelectedId == "2")
                {
                    string updquery = "update ap" + distcd + "_bm" + yearcd + "_npb set Aadhaar_no='" + selectedIdText + "' where appl_reg_no= '" + benid + "'";
                    DataTable dt = file.getdataany(updquery, kon);
                }
                else if (SelectedId == "3")
                {
                    string updquery = "update ap" + distcd + "_bm" + yearcd + "_npb set Ration_no='" + selectedIdText + "' where appl_reg_no= '" + benid + "'";
                    DataTable dt = file.getdataany(updquery, kon);
                }
                else if (SelectedId == "4")
                {
                    string updquery = "update ap" + distcd + "_bm" + yearcd + "_npb set pan_card_no='" + selectedIdText + "' where appl_reg_no= '" + benid + "'";
                    DataTable dt = file.getdataany(updquery, kon);
                }
                else if (SelectedId == "5")
                {
                    string updquery = "update ap" + distcd + "_bm" + yearcd + "_npb set Ellection_no='" + selectedIdText + "' where appl_reg_no= '" + benid + "'";
                    DataTable dt = file.getdataany(updquery, kon);
                }
                else if (SelectedId == "6")
                {
                    string updquery = "update ap" + distcd + "_bm" + yearcd + "_npb set Kissan_card_no='" + selectedIdText + "' where appl_reg_no= '" + benid + "'";
                    DataTable dt = file.getdataany(updquery, kon);
                }
                else if (SelectedId == "7")
                {
                    string updquery = "update ap" + distcd + "_bm" + yearcd + "_npb set Uniqueid1='" + selectedIdText + "' where appl_reg_no= '" + benid + "'";
                    DataTable dt = file.getdataany(updquery, kon);
                }
                else
                {
                    return BadRequest(new { Message = "Please Select Valid Id" });
                }

                return Ok(new { Message = "Details Updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        //Farmer Share payment
        [HttpGet("Hos_FSP_FarmD_npb_Rej_Farmer_PageLoad")]
        public IActionResult Hos_FSP_FarmD_npb_Rej_Farmer_PageLoad(string statecd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                var response = new
                {
                    StateInfo = stateInfo,
                    DistrictInfo = DistrictName,
                    Years = StaticFunctions.ConvertDataTableToList(year)
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        //Farmer Share payment
        [HttpGet("Hos_FSP_FarmD_npb_Rej_Farmer_ShowDetails")]
        public IActionResult Hos_FSP_FarmD_npb_Rej_Farmer_ShowDetails(string statecd, string distcd, string adhcd, string ho_code, string benName, string benRegNo, string selectedYear, string kon)
        {
            try
            {
                int la = 0;
                int lap = 0;
                int ls = 0;

                string lbllandarea = "";
                string Label26 = "";
                string query = "";
                string queryS = "";
                queryS = "Details of Rejected Applications ";

                if (string.IsNullOrWhiteSpace(ho_code))
                {
                    string mand, mandals;
                    string[] mandls;
                    mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                    mandls = mand.Split(',');
                    mandals = String.Empty;
                    for (int i = 0; i <= mandls.Length - 1; i++)
                    {
                        mandals = "ben.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                    }

                    mandals = mandals.Substring(0, mandals.Length - 3);

                    query += "(" + mandals + ") and ";
                }

                if (!string.IsNullOrWhiteSpace(benName))
                {
                    query += "ben.applicant_name LIKE '" + benName + "' and ";
                    queryS += "Beneficiary Name-" + benName + ",";
                }
                if (!string.IsNullOrEmpty(benRegNo))
                {
                    query += "ben.appl_reg_no ='" + benRegNo + "' and ";
                    queryS += "Beneficiary ID-" + benRegNo + ",";
                }

                query += "ben.panchayat_code =vill.panchayat_code and ";

                string year = selectedYear + (Convert.ToInt32(selectedYear) + 1).ToString();

                string query1 = "";
                query1 = "select Distinct ben.appl_reg_no,bnk.ftr_no,cos.component_type_code,cos.component_code,cos.sub_component_code,cos.crop_item_code,ben.date_appl,ben.applicant_name,ben.swdh_name,vill.village_name,mndl.mandal_name,bk.bank_name,br.branch_name,ben.bank_code,ben.branch_code,ben.branch_ECS_code,ben.account_no,ben.mobile_no,ben.survey_no,ws.land_area_sanctioned,cos.component_name,cos.sub_component_name,cos.crop_item_name,bnk.tranamt,dist.district_name,ben.district_code,bnk.TransDate,bnk.Remarks from " + "UIHis" + distcd + "_ws" + year + " as ws INNER JOIN BankTransactionDetails_pfms as bnk ON ws.appl_reg_no=bnk.appl_reg_no and ws.component_type_code=bnk.component_type_code and ws.component_code=bnk.component_code and ws.sub_component_code=bnk.sub_component_code and ws.crop_item_code=bnk.crop_item_code INNER JOIN " + "UIHis" + distcd + "_bm" + year + " as ben ON ben.appl_reg_no=bnk.appl_reg_no INNER JOIN Components as cos ON bnk.component_type_code = cos.component_type_code AND bnk.component_code = cos.component_code AND bnk.sub_component_code = cos.sub_component_code AND bnk.crop_item_code = cos.crop_item_code FULL OUTER JOIN bank_master as bk ON ben.bank_code=bk.bank_code FULL OUTER JOIN branch_master as br ON ben.bank_code=br.bank_code and ben.district_code=br.district_code and ben.branch_code=br.branch_code INNER JOIN mandal_master as mndl ON ben.district_code=mndl.district_code and ben.mandal_code=mndl.mandal_code INNER JOIN village_master as vill ON ben.district_code=vill.district_code and ben.mandal_code=vill.mandal_code and ben.village_code=vill.village_code INNER JOIN district_master as dist ON ben.district_code=dist.district_code  where " + query + " bnk.status='R' and bnk.ho_offier_fwd_status is null and bnk.ftr_no like 'N%' GROUP BY ben.appl_reg_no,ben.date_appl,ben.applicant_name,ben.swdh_name,vill.village_name,mndl.mandal_name,bk.bank_name,br.branch_name,ben.branch_ECS_code,ben.account_no,ben.mobile_no,ben.survey_no,ws.land_area_sanctioned,cos.component_name,cos.sub_component_name,cos.crop_item_name,bnk.tranamt,cos.component_type_code,cos.component_code,cos.sub_component_code,cos.crop_item_code,dist.district_name,ben.district_code,bnk.ftr_no,bnk.TransDate,bnk.Remarks,ben.bank_code,ben.branch_code,ben.mandal_code Union select Distinct ben.appl_reg_no,bnk.ftr_no,cos.component_type_code,cos.component_code,cos.sub_component_code,cos.crop_item_code,ben.date_appl,ben.applicant_name,ben.swdh_name,vill.village_name,mndl.mandal_name,bk.bank_name,br.branch_name,ben.bank_code,ben.branch_code,ben.branch_ECS_code,ben.account_no,ben.mobile_no,ben.survey_no,ws.land_area_sanctioned,cos.component_name,cos.sub_component_name,cos.crop_item_name,bnk.tranamt,dist.district_name,ben.district_code,bnk.TransDate,bnk.Remarks from " + "UIHis" + distcd + "_ws" + year + " as ws INNER JOIN BankTransactionDetails_pfms_verf as bnk ON ws.appl_reg_no=bnk.appl_reg_no and ws.component_type_code=bnk.component_type_code and ws.component_code=bnk.component_code and ws.sub_component_code=bnk.sub_component_code and ws.crop_item_code=bnk.crop_item_code INNER JOIN " + "UIHis" + distcd + "_bm" + year + " as ben ON ben.appl_reg_no=bnk.appl_reg_no INNER JOIN Components as cos ON bnk.component_type_code = cos.component_type_code AND bnk.component_code = cos.component_code AND bnk.sub_component_code = cos.sub_component_code AND bnk.crop_item_code = cos.crop_item_code FULL OUTER JOIN bank_master as bk ON ben.bank_code=bk.bank_code FULL OUTER JOIN branch_master as br ON ben.bank_code=br.bank_code and ben.district_code=br.district_code and ben.branch_code=br.branch_code INNER JOIN mandal_master as mndl ON ben.district_code=mndl.district_code and ben.mandal_code=mndl.mandal_code INNER JOIN village_master as vill ON ben.district_code=vill.district_code and ben.mandal_code=vill.mandal_code and ben.village_code=vill.village_code INNER JOIN district_master as dist ON ben.district_code=dist.district_code  where " + query + " bnk.status='R' and bnk.ho_offier_fwd_status is null and bnk.ftr_no like 'N%' GROUP BY ben.appl_reg_no,ben.date_appl,ben.applicant_name,ben.swdh_name,vill.village_name,mndl.mandal_name,bk.bank_name,br.branch_name,ben.branch_ECS_code,ben.account_no,ben.mobile_no,ben.survey_no,ws.land_area_sanctioned,cos.component_name,cos.sub_component_name,cos.crop_item_name,bnk.tranamt,cos.component_type_code,cos.component_code,cos.sub_component_code,cos.crop_item_code,dist.district_name,ben.district_code,bnk.ftr_no,bnk.TransDate,bnk.Remarks,ben.bank_code,ben.branch_code,ben.mandal_code";
                dt = file.getdataany(query1, kon);


                if (dt != null)
                {
                    //lblbenno.Text = dt.Rows.Count.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        return Ok(StaticFunctions.ConvertDataTableToList(dt));
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Forward to ED" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "Data not Available for this Year" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        //Agency Share payment
        [HttpGet("Hos_ASP_FarmD_npb_Rej_Farmer_PageLoad")]
        public IActionResult Hos_ASP_FarmD_npb_Rej_Farmer_PageLoad(string statecd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                var response = new
                {
                    StateInfo = stateInfo,
                    DistrictInfo = DistrictName,
                    Years = StaticFunctions.ConvertDataTableToList(year)
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        //Agency Share payment
        [HttpGet("Hos_ASP_FarmD_npb_Rej_Farmer_ShowDetails")]
        public IActionResult Hos_ASP_FarmD_npb_Rej_Farmer_ShowDetails(string statecd, string distcd, string adhcd, string ho_code, string benName, string benRegNo, string selectedYear, string kon)
        {
            try
            {
                int la = 0;
                int lap = 0;
                int ls = 0;

                string lbllandarea = "";
                string Label26 = "";
                string query = "";
                string queryS = "";
                queryS = "Details of Rejected Applications ";

                if (string.IsNullOrWhiteSpace(ho_code))
                {
                    query += "ben.ho_code ='" + ho_code + "' and ";
                }

                //if (txt_date.Text != "")
                //{
                //    query += "ben.Aadhaar_no ='" + txt_date.Text + "' and ";
                //    queryS += "Aadhaar-" + txt_date.Text + ",";
                //}

                if (!string.IsNullOrWhiteSpace(benName))
                {
                    query += "ben.applicant_name LIKE '" + benName + "' and ";
                    queryS += "Beneficiary Name-" + benName + ",";
                }
                if (!string.IsNullOrEmpty(benRegNo))
                {
                    query += "ben.appl_reg_no ='" + benRegNo + "' and ";
                    queryS += "Beneficiary ID-" + benRegNo + ",";
                }

                query += "ben.panchayat_code =vill.panchayat_code and ";

                string year = selectedYear + (Convert.ToInt32(selectedYear) + 1).ToString();

                dt = blog.getbenbankrejlistagencyho(statecd, distcd, query, year, kon);

                if (dt != null)
                {
                    //lblbenno.Text = dt.Rows.Count.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        return Ok(StaticFunctions.ConvertDataTableToList(dt));
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Forward to ED" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "Data not Available for this Year" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        //REJECTED HDA LIST
        [HttpGet("Hos_ASP_FarmD_npb_Rej_HDA_PageLoad")]
        public IActionResult Hos_ASP_FarmD_npb_Rej_HDA_PageLoad(string statecd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                var response = new
                {
                    StateInfo = stateInfo,
                    DistrictInfo = DistrictName,
                    Years = StaticFunctions.ConvertDataTableToList(year)
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        //REJECTED HDA LIST
        [HttpGet("Hos_ASP_FarmD_npb_Rej_HDA_ShowDetails")]
        public IActionResult Hos_ASP_FarmD_npb_Rej_HDA_ShowDetails(string statecd, string distcd, string adhcd, string ho_code, string benName, string benRegNo, string selectedYear, string kon)
        {
            try
            {
                int la = 0;
                int lap = 0;
                int ls = 0;

                string lbllandarea = "";
                string Label26 = "";
                string query = "";
                string queryS = "";
                queryS = "Details of Rejected Applications ";

                if (string.IsNullOrWhiteSpace(ho_code))
                {
                    query += "ben.ho_code ='" + ho_code + "' and ";
                }

                //if (txt_date.Text != "")
                //{
                //    query += "ben.Aadhaar_no ='" + txt_date.Text + "' and ";
                //    queryS += "Aadhaar-" + txt_date.Text + ",";
                //}

                if (!string.IsNullOrWhiteSpace(benName))
                {
                    query += "ben.applicant_name LIKE '" + benName + "' and ";
                    queryS += "Beneficiary Name-" + benName + ",";
                }
                if (!string.IsNullOrEmpty(benRegNo))
                {
                    query += "ben.appl_reg_no ='" + benRegNo + "' and ";
                    queryS += "Beneficiary ID-" + benRegNo + ",";
                }

                query += "ben.panchayat_code =vill.panchayat_code and ";

                string year = selectedYear + (Convert.ToInt32(selectedYear) + 1).ToString();

                string query1 = "";
                query1 = "select Distinct ben.appl_reg_no,bnk.ftr_no,cos.component_type_code,cos.component_code,cos.sub_component_code,cos.crop_item_code,ben.date_appl,ben.applicant_name,ben.swdh_name,vill.village_name,mndl.mandal_name,ben.mobile_no,ben.survey_no,ws.land_area_sanctioned,cos.component_name,cos.sub_component_name,cos.crop_item_name,bnk.hdaamt,dist.district_name,ben.district_code,bnk.TransDate,bnk.Remarks,sp.hda_bank_code,sp.hda_account_no,sp.hda_branch_code,sp.hda_ifsc,abk.bank_name,abr.branch_name from " + "UIHis" + distcd + "_ws" + year + " as ws INNER JOIN BankTransactionDetails as bnk ON ws.appl_reg_no=bnk.appl_reg_no and ws.component_type_code=bnk.component_type_code and ws.component_code=bnk.component_code and ws.sub_component_code=bnk.sub_component_code and ws.crop_item_code=bnk.crop_item_code INNER JOIN " + "UIHis" + "_StageInspec" + year + " as sp ON sp.appl_reg_no=bnk.appl_reg_no and sp.component_code=bnk.component_code and sp.sub_component_code=bnk.sub_component_code and sp.crop_item_code=bnk.crop_item_code INNER JOIN " + "UIHis" + distcd + "_bm" + year + " as ben ON ben.appl_reg_no=bnk.appl_reg_no INNER JOIN Components as cos ON bnk.component_type_code = cos.component_type_code AND bnk.component_code = cos.component_code AND bnk.sub_component_code = cos.sub_component_code AND bnk.crop_item_code = cos.crop_item_code FULL OUTER JOIN bank_master as abk ON sp.hda_bank_code=abk.bank_code FULL OUTER JOIN branch_master as abr ON sp.hda_bank_code=abr.bank_code and ben.district_code=abr.district_code and sp.hda_branch_code=abr.branch_code INNER JOIN mandal_master as mndl ON ben.district_code=mndl.district_code and ben.mandal_code=mndl.mandal_code INNER JOIN village_master as vill ON ben.district_code=vill.district_code and ben.mandal_code=vill.mandal_code and ben.village_code=vill.village_code and ben.panchayat_code=vill.panchayat_code INNER JOIN district_master as dist ON ben.district_code=dist.district_code  where " + query + " bnk.status='R' and bnk.ho_offier_fwd_status is null and bnk.ftr_no like 'H%' GROUP BY ben.appl_reg_no,bnk.ftr_no,cos.component_type_code,cos.component_code,cos.sub_component_code,cos.crop_item_code,ben.date_appl,ben.applicant_name,ben.swdh_name,vill.village_name,mndl.mandal_name,ben.mobile_no,ben.survey_no,ws.land_area_sanctioned,cos.component_name,cos.sub_component_name,cos.crop_item_name,bnk.hdaamt,dist.district_name,ben.district_code,bnk.TransDate,bnk.Remarks,sp.hda_bank_code,sp.hda_account_no,sp.hda_branch_code,sp.hda_ifsc,abk.bank_name,abr.branch_name";
                dt = file.getdataany(query1, kon);

                if (dt != null)
                {
                    //lblbenno.Text = dt.Rows.Count.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        return Ok(StaticFunctions.ConvertDataTableToList(dt));
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Forward to ED" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "Data not Available for this Year" });
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_App_Status_PageLoad")]
        public IActionResult Hos_App_Status_PageLoad(string kon)
        {
            try
            {
                string yearQ = "select year_code,year_desc from year_master where year_code>='23'";
                object dt = file.getdataany(yearQ, kon);

                if (dt == null)
                {
                    return BadRequest(new { Message = "Something Went Wrong, Try again Later." });
                }

                return Ok(dt);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured." });
            }
        }

        [HttpGet("Hos_App_Status_SubmitClick")]
        public IActionResult Hos_App_Status_SubmitClick(string benRegno, string selectedYearcd, string kon)
        {
            if (string.IsNullOrWhiteSpace(benRegno))
            {
                return BadRequest(new { Message = "Please Enter Correct Beneficiary No" });
            }
            string yearcd, statecd, distcd, year1, year2, year;
            DataTable dt1 = new DataTable();

            yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            statecd = benRegno.Substring(3, 2);
            distcd = benRegno.Substring(5, 2);
            string finYear = cxt.GetFinYear(selectedYearcd, kon);
            yearcd = finYear;
            year1 = yearcd.Substring(2, 2);
            year2 = yearcd.Substring(7, 2);
            year = year1 + year2;
            string query;
            if (benRegno.Substring(0, 1) == "N")
            {
                try
                {
                    query = "select distinct bm.applicant_name,bm.swdh_name,bm.caste_code,bm.category_code,bm.bank_code,bm.branch_code,bm.appli_status_ac,bm.appli_status_bc,bm.adh_approval,ws.adh_work_approve,ws.approval_status,bm.land_area_own,sch.land_area,ws.land_area_sanctioned,ds.district_name,ds.mandal_name,ds.panchayat_name,ds.village_name,ws.component_type_code,ws.component_code,ws.sub_component_code,ws.crop_item_code,cs.component_type_name,cs.component_name,cs.sub_component_name,cs.crop_item_name,bm.counsel_status,bm.appli_status_bc,bm.Attended_Not,bm.appli_status_ac,ws.est_proced_farmer_ho,ws.est_proced_farmer,ws.ho_work_approve,bm.adh_approval,ws.adh_work_approve,sp.Installment_no_approved,sp.findhmapproval,sp.findhmapproval2,sp.findhmapproval3,sp.AdhtoEd,sp.AdhtoEd2,sp.AdhtoEd3,sp.EdtoCoh,sp.EdtoCoh2,sp.EdtoCoh3,sp.CohApproval,sp.CohApproval2,sp.CohApproval3,sp.Edpaymentpaid,sp.Edpaymentpaid2,sp.Edpaymentpaid3,bm.remarks2,bm.remarks1,FORMAT (CONVERT(date,bm.counsel_date,111), 'dd/MM/yyyy') as counsel_date,FORMAT (Cast(bm.adh_approved_date as date), 'dd/MM/yyyy') as approved_date,FORMAT (Cast(ws.Date as Date), 'dd/MM/yyyy') as counselling,Case when [objection_check]='Y' then 'Objected' else '' End as objection_check      ,[objection_remarks]      ,[objection_date]      ,Case when [counsel_status_blk]='Y' then 'Approved'  when  [counsel_status_blk]='R' then 'Rejected' else '' end as counsel_status_blk     ,[counsel_date_blk]      ,[counsel_rmk_blk]      ,Case when [counsel_status_dis]='Y' then 'Approved'  when  [counsel_status_dis]='R' then 'Rejected' else '' end as counsel_status_dis      ,[counsel_date_dis]      ,[counsel_rmk_dis] ,case when [counsel_status_blk]='R' then 'Rejected at block' when [counsel_status_dis]='R' then 'Rejected at district' else NULL end as Rej ,(Select distinct 'photo' from FileUploadPhoto as fp where appl_reg_no=bm.appl_reg_no) as farmer_photo,(Select distinct 'mfmb' from FileUploadDisplay as fd where appl_reg_no=bm.appl_reg_no) as farmer_mfmb,(Select distinct 'bank' from FileUploadbank as fb where appl_reg_no=bm.appl_reg_no) as farmer_bank,(Select distinct 'ppp' from FileUploadPPP as fpp where appl_reg_no=bm.appl_reg_no) as farmer_ppp,(Select distinct 'anex2' from FileUploadAnex2 as anex2 where appl_reg_no=bm.appl_reg_no and sch.component_type_code=anex2.component_type_code and sch.component_code=anex2.component_code and sch.sub_component_code=anex2.sub_component_code and sch.crop_item_code=anex2.crop_item_code) as farmer_anx2 from ap" + distcd + "_bm" + year + " as bm FULL OUTER JOIN UIHis_Sch" + year + " as sch ON sch.appl_reg_no=bm.appl_reg_no FULL OUTER JOIN ap" + distcd + "_ws" + year + " as ws ON bm.appl_reg_no=ws.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code  FULL OUTER JOIN UIHis_StageInspec" + year + " as sp ON sch.appl_reg_no=sp.appl_reg_no and sp.component_type_code=sch.component_type_code and sp.component_code=sch.component_code and sp.sub_component_code=sch.sub_component_code and sp.crop_item_code=sch.crop_item_code FULL Outer JOIN location as ds ON ds.state_code=bm.state_code and ds.district_code=bm.district_code and ds.mandal_code=bm.mandal_code and ds.panchayat_code=bm.panchayat_code and ds.village_code=bm.village_code FULL OUTER JOIN Components as cs ON cs.component_type_code=sch.component_type_code and cs.component_code=sch.component_code and cs.sub_component_code=sch.sub_component_code and cs.crop_item_code=sch.crop_item_code  where bm.appl_reg_no='" + benRegno + "'";
                    dt = filing.getdataany(query, kon);
                }
                catch
                {
                    return BadRequest(new { Message = "No Data Available.Plz Check Beneficiary ID" });
                }

                try
                {
                    query = "select distinct (CASE WHEN  bm.adh_approval ='1' then 'Approved' when bm.adh_approval ='0'  then  'Rejected' else    'Application to be Approved' end ) as adh_approve, bm.applicant_name,bm.swdh_name,bm.caste_code,bm.land_area_own,bm.category_code,bm.bank_code,bm.branch_code,bm.appli_status_ac,(CASE WHEN  sch.pb_componetcode is not null then 'Scheme Filed' else 'Scheme Not Filed' end ) as Attended_Not,bm.appli_status_bc,bm.adh_approval,bm.land_area_own,ds.district_name,ds.mandal_name,ds.panchayat_name,ds.village_name,sch.component_type_code,sch.component_code,sch.sub_component_code,sch.crop_item_code,cs.component_type_name,cs.component_name,cs.sub_component_name,cs.crop_item_name,bm.counsel_status,bm.appli_status_bc,bm.appli_status_ac,bm.adh_approval,od.dpr_status,(CASE WHEN  od.dpr_status='y' then 'Application Under Process' else 'Application Not accepted' end ) as applstatus from ap" + distcd + "_bm" + year + " as bm FULL OUTER JOIN pb_schemefilingdetails as sch ON sch.appl_reg_no=bm.appl_reg_no FULL OUTER JOIN UIHis_od_pb as od ON sch.appl_reg_no=od.appl_reg_no and sch.pb_componetcode=od.Project_cd INNER JOIN location as ds ON ds.state_code=bm.state_code and ds.district_code=bm.district_code and ds.mandal_code=bm.mandal_code and ds.panchayat_code=bm.panchayat_code and ds.village_code=bm.village_code FULL OUTER JOIN Components as cs ON cs.component_type_code=sch.component_type_code and cs.component_code=sch.component_code and cs.sub_component_code=sch.sub_component_code and cs.crop_item_code=sch.crop_item_code  where bm.appl_reg_no='" + benRegno + "'";
                    dt1 = filing.getdataany(query, kon);
                }
                catch
                {

                }

            }
            else if (benRegno.Substring(0, 1) == "P")
            {
                query = "select distinct (CASE WHEN  bm.adh_approval ='1' then 'Approved' when bm.adh_approval ='0'  then  'Rejected' else    'Application to be Approved' end ) as adh_approve, bm.applicant_name,bm.swdh_name,bm.caste_code,bm.land_area,bm.category_code,bm.bank_code,bm.branch_code,bm.appli_status_ac,(CASE WHEN  bm.pb_componetcode is not null then 'Scheme Filed' else 'Scheme Not Filed' end ) as Attended_Not,bm.appli_status_bc,bm.adh_approval,bm.land_area_own,ds.district_name,ds.mandal_name,ds.panchayat_name,ds.village_name,bm.component_type_code,bm.component_code,bm.sub_component_code,bm.crop_item_code,cs.component_type_name,cs.component_name,cs.sub_component_name,cs.crop_item_name,bm.counsel_status,bm.appli_status_bc,bm.appli_status_ac,bm.adh_approval,sche.dpr_status,(CASE WHEN  sche.dpr_status='y' then 'Application Under Process' else 'Application Not accepted' end ) as applstatus from UIHis_bm_pb as bm  INNER JOIN location as ds ON ds.state_code=bm.state_code and ds.district_code=bm.district_code and ds.mandal_code=bm.mandal_code and ds.panchayat_code=bm.panchayat_code and ds.village_code=bm.village_code FULL OUTER JOIN Components as cs ON cs.component_type_code=bm.component_type_code and cs.component_code=bm.component_code and cs.sub_component_code=bm.sub_component_code and cs.crop_item_code=bm.crop_item_code full outer join UIHis_od_pb sche on sche.appl_reg_no=bm.appl_reg_no where  bm.appl_reg_no='" + benRegno + "'";
                dt = filing.getdataany(query, kon);
            }
            else if (benRegno.Substring(0, 1) == "H")
            {
                query = "";
            }

            if (dt != null && dt.Rows.Count != 0)
            {
                object data = null;
                object data1 = null;
                object Pdata = null;
                if (benRegno.Substring(0, 1) == "N")
                {
                    data = StaticFunctions.ConvertDataTableToList(dt);
                    try
                    {
                        if (dt1.Rows.Count > 0)
                        {
                            data1 = StaticFunctions.ConvertDataTableToList(dt1);
                        }
                    }
                    catch { }
                }
                else if (benRegno.Substring(0, 1) == "P")
                {
                    Pdata = StaticFunctions.ConvertDataTableToList(dt);
                }
                var resp = new
                {
                    data = data,
                    data1 = data1,
                    PbData = Pdata
                };
                return Ok(resp);
            }
            else
            {
                return BadRequest(new { Message = "No Data Available. Please Check Beneficiary ID" });
            }
        }

        [HttpGet("Hos_Rej_App_Verification_PageLoad")]
        public IActionResult Hos_Rej_App_Verification_PageLoad(string statecd, string distcd, string adhcd, string ho_code, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                dt = GetBen.getbendatahovrej(distcd, adhcd, ho_code, finYear, kon);

                object data;
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        data = StaticFunctions.ConvertDataTableToList(dt);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Approval" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Approval" });
                }

                var response = new
                {
                    StateInfo = stateInfo,
                    DistrictInfo = DistrictName,
                    Years = StaticFunctions.ConvertDataTableToList(year),
                    data = data
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_Rej_App_Verification_obj_PageLoad")]
        public IActionResult Hos_Rej_App_Verification_obj_PageLoad(string statecd, string distcd, string adhcd, string ho_code, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                dt = GetBen.getbendatahovrej_obj(distcd, adhcd, ho_code, finYear, kon);

                object data;
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        data = StaticFunctions.ConvertDataTableToList(dt);
                    }
                    else
                    {
                        return BadRequest(new { Message = "No Records For Approval" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "No Records For Approval" });
                }

                var response = new
                {
                    StateInfo = stateInfo,
                    DistrictInfo = DistrictName,
                    Years = StaticFunctions.ConvertDataTableToList(year),
                    data = data
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_Benificiary_Entry_PostLink_out_MAHA")]
        public IActionResult Hos_Benificiary_Entry_PostLink_out_MAHA(string BenRegNo, string kon)
        {
            int docCount = 0;
            NewUser user = new(_configuration);

            if (string.IsNullOrWhiteSpace(BenRegNo))
                return BadRequest(new { Message = "Please Enter Correct Beneficiary Id" });


            string stype = BenRegNo.Substring(0, 1);
            string statecd = BenRegNo.Substring(3, 2);
            string s1 = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            string Yearcds = s1 + (Convert.ToInt32(s1) + 1);
            string distcd = BenRegNo.Substring(5, 2);
            string finyear = cxt.GetFinYear(s1, kon);
            try
            {
                if (stype != "N" && stype != "n")
                {
                    return BadRequest("Please Enter Correct Beneficiary Reg.No.");
                }

                DataTable dtdepts = getdata.getddlist("Dept", kon);
                object depts = StaticFunctions.ConvertDataTableToList(dtdepts);
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();


                DataTable dtSoilType = _data.getddlist("Soiltype", kon);
                object dtSoilTypeobj = StaticFunctions.ConvertDataTableToList(dtSoilType);
                DataTable dtLandType = _data.getddlist("Landtype", kon);
                object dtLandTypeobj = StaticFunctions.ConvertDataTableToList(dtLandType);

                DataTable dtIrrigation = _data.getddlist("Irrigation", kon);
                object dtIrrigationobj = StaticFunctions.ConvertDataTableToList(dtIrrigation);


                string tabname = GetBen.tablesname(kon, distcd, Yearcds);

                if (Convert.ToInt32((((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString()) < Convert.ToInt32(s1))
                {

                    try
                    {
                        string tabexit = bal.createtablenpb_any(statecd, BenRegNo.Substring(5, 2), finyear, kon);
                    }
                    catch
                    {
                    }
                    try
                    {

                        string table = cxt.tablename(statecd, distcd, finyear);
                        string table0 = cxt.tablename0(statecd, distcd, finyear);

                        string insert = "Insert into " + table0 + " (state_code ,district_code,division_code ,mandal_code ,panchayat_code ,village_code ,habitation_code ,appl_reg_no ,date_appl ,appl_type ,applicant_name ,applicant_sirname ,so_wo_do_ho ,gender ,swdh_name ,relation_applicant ,h_no ,street_location ,email_id ,pin_code ,mobile_no ,std_code ,phone_resi ,fax_no ,Ration_no ,Ellection_no ,Aadhaar_no ,Profession ,income ,applicant_age ,caste_code ,category_code ,qualification_code ,dept_code ,scheme_code ,year_code ,survey_no ,land_area_own ,ll_state_code ,ll_district_code ,ll_mandal_code ,ll_panchayat_code ,ll_village_code ,ll_habitation_code ,pan_card_no ,Kissan_card_no ,unit_code ,	appli_status_bc ,appli_status_ac ,adh_approval ,approved_date ,pre_counsel_date ,counsel_time ,counsel_place ,counsel_docs ,counsel_status ,bank_code ,branch_code ,branch_ECS_code ,account_no ,adh_code ,ho_code ,ppb_no ,khatha_no ,photo_id  ,ror_id ,ror_type ,Passbook_id ,docs_upload_status ,remarks1 ,remarks2 ,Loc_name ,Loc_relation ,Loc_location ,agency_code ,agency_regno ,year_main ,Attended_Not ,Attended_Not_no ,Attended_Not_Date ,IsDeleted ,UserName ,IPAddress ,Date ,Time) Select distinct '" + kon + "' ,bm.district_code ,bm.division_code ,bm.mandal_code ,bm.panchayat_code ,bm.village_code ,bm.habitation_code ,bm.appl_reg_no ,Convert(Date, bm.date_appl,103) ,bm.appl_type ,bm.applicant_name ,bm.applicant_sirname ,bm.so_wo_do_ho ,bm.gender ,bm.swdh_name ,bm.relation_applicant ,bm.h_no ,bm.street_location ,bm.email_id ,bm.pin_code ,bm.mobile_no ,bm.std_code ,bm.phone_resi ,bm.fax_no ,bm.Ration_no ,bm.Ellection_no ,bm.Aadhaar_no ,bm.Profession ,bm.income ,bm.applicant_age ,bm.caste_code ,bm.category_code ,bm.qualification_code ,bm.dept_code ,'' ,'" + s1 + "' ,bm.survey_no ,bm.land_area_own ,bm.ll_state_code ,bm.ll_district_code ,bm.ll_mandal_code ,bm.ll_panchayat_code ,bm.ll_village_code ,bm.ll_habitation_code ,bm.pan_card_no ,bm.Kissan_card_no ,bm.unit_code ,	bm.appli_status_bc ,bm.appli_status_ac ,bm.adh_approval ,bm.adh_approved_date ,bm.counsel_date ,bm.counsel_time ,bm.counsel_place ,bm.counsel_docs ,bm.counsel_status ,bm.bank_code ,bm.branch_code ,bm.branch_ECS_code ,bm.account_no ,bm.adh_code ,bm.ho_code ,bm.ppb_no ,bm.khatha_no ,bm.photo_id  ,bm.ror_id ,bm.ror_type ,bm.Passbook_id ,bm.docs_upload_status ,bm.remarks1 ,bm.remarks2 ,bm.Loc_name ,bm.Loc_relation ,bm.Loc_location ,bm.agency_code ,bm.agency_regno ,bm.year_main ,bm.Attended_Not ,bm.Attended_Not_no ,bm.Attended_Not_Date ,bm.IsDeleted ,bm.UserName ,bm.IPAddress ,bm.Date ,bm.Time  from " + table + " as bm where bm.appl_reg_no='" + BenRegNo + "' and bm.appl_reg_no NOT IN ( SELECT appl_reg_no from " + table0 + ")";
                        objecs.inserttargets(insert, kon);


                        string tablep = cxt.tablenamephotos(BenRegNo);
                        string table0p = cxt.tablename0photos(BenRegNo, finyear);

                        string insert1 = "Insert into " + table0p + " ([appl_reg_no],[photo_id],[photo],[photo_type]) Select appl_reg_no,photo_id,photo,photo_type from " + tablep + " as bm where bm.appl_reg_no='" + BenRegNo + "'  and bm.appl_reg_no NOT IN ( SELECT appl_reg_no from " + table0p + ")";
                        objecs.inserttargets(insert1, kon);
                    }
                    catch { }
                }

                DataTable dtror, dtfar, dtppd, dtbank, dtadhar, dtcast;
                int FnYear = Convert.ToInt32(s1);
                if (FnYear >= 18)
                {
                    try
                    {
                        dtfar = user.getphotofarmer(distcd, Yearcds, BenRegNo.Trim().ToString(), kon);
                        if (dtfar != null)
                        {
                            if (dtfar.Rows.Count > 0)
                            {
                                docCount++;
                            }
                        }
                    }
                    catch
                    { }
                    try
                    {
                        dtror = user.getphotosror(distcd, Yearcds, BenRegNo.Trim().ToString(), kon);
                        if (dtror != null)
                        {
                            if (dtror.Rows.Count > 0)
                            {
                                docCount++;
                            }
                        }
                    }
                    catch
                    { }
                    try
                    {
                        dtppd = user.getphotosppd(distcd, Yearcds, BenRegNo.Trim().ToString(), kon);
                        if (dtppd != null)
                        {
                            if (dtppd.Rows.Count > 0)
                            {
                                docCount++;
                            }
                        }
                    }
                    catch
                    { }
                    try
                    {
                        dtbank = user.getphotosbank(distcd, Yearcds, BenRegNo.Trim().ToString(), kon);
                        if (dtbank != null)
                        {
                            if (dtbank.Rows.Count > 0)
                            {
                                docCount++;
                            }
                        }
                    }
                    catch
                    { }
                    try
                    {
                        dtadhar = user.getphotosadhar(distcd, Yearcds, BenRegNo.Trim().ToString(), kon);
                        if (dtadhar != null)
                        {
                            if (dtadhar.Rows.Count > 0)
                            {
                                docCount++;
                            }
                        }
                    }
                    catch
                    { }
                    try
                    {
                        dtcast = user.getphotoscastDocs(distcd, Yearcds, BenRegNo.Trim().ToString(), kon);
                        if (dtcast != null)
                        {
                            if (dtcast.Rows.Count > 0)
                            {
                                docCount++;
                            }
                        }
                    }
                    catch
                    { }
                    string regno = BenRegNo.Trim().ToString();
                    string tbname = cxt.tabnameforbm(statecd, distcd, s1);
                    DataTable schdt = new DataTable();
                    schdt = objBenFun.GetNPBSchemedetailsbyRegno(tbname, regno, kon);
                    var castcode = schdt.Rows[0][30];
                    if (castcode.ToString() == "01" || castcode.ToString() == "02")
                    {
                        if (docCount == 6)
                        {
                            //Button1.Enabled = true;
                        }
                        else
                        {
                            //Button1.Enabled = false;
                        }

                    }
                    else
                    {
                        if (docCount == 5)
                        {
                            //Button1.Enabled = true;
                        }
                        else
                        {
                            //Button1.Enabled = false;
                        }

                    }
                }
                else
                {
                    //Labelmsg.Visible = false;
                    //Button2.Visible = false;
                    //Button1.Enabled = true;
                }
                tabname = GetBen.tablesname(kon, distcd, Yearcds);

                bdt = objBenFun.GetBenificiarys(BenRegNo, tabname, kon);

                if (bdt.Rows.Count == 0)
                    return BadRequest(new { Message = "No Data found for " + BenRegNo });

                _data.Departmentcode = bdt.Rows[0]["dept_code"].ToString();
                _data.Statellcode = kon;

                DataTable Sche = _data.getddlist("Scheme", kon);
                object Scheobj = StaticFunctions.ConvertDataTableToList(Sche);

                DataTable dtDist_ll = _data.getddlist("Districtll", kon);

                _data.Districtllcode = bdt.Rows[0]["ll_district_code"].ToString();

                DataRow[] lldistrictRows = dtDist_ll.Select($"district_code = '{_data.Districtllcode}'");
                var lldistrictInfo = lldistrictRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                _data.Mandalllcode = bdt.Rows[0]["ll_mandal_code"].ToString();
                _data.Panchayatllcode = bdt.Rows[0]["ll_panchayat_code"].ToString();
                _data.Villagellcode = bdt.Rows[0]["ll_village_code"].ToString();

                DataTable dtMandal_LL = _data.getddlist("Mandalll", kon);

                DataRow[] llMandalRows = dtMandal_LL.Select($"mandal_code = '{getdata.Mandalllcode}'");
                var ll_MandalInfo = llMandalRows.Select(row => new { ll_mandal_code = row["mandal_code"], ll_mandal_name = row["mandal_name"], }).ToList();

                DataTable dtPanchatll = getdata.getddlist("Panchayatll", kon);
                object panchayatllList = StaticFunctions.ConvertDataTableToList(dtPanchatll);

                DataTable dtVillage_ll = getdata.getddlist("Villagell", kon);
                object dtVillage_llobj = StaticFunctions.ConvertDataTableToList(dtVillage_ll);

                DataTable dtHabitationll = null;
                try
                {
                    dtHabitationll = _data.getddlist("Habitationll", kon);
                    _data.Habitationllcode = bdt.Rows[0]["ll_habitation_code"].ToString();

                }
                catch
                {
                }
                object dtHabitationllobj = StaticFunctions.ConvertDataTableToList(dtHabitationll);

                object dtbenCropobj = null;
                try
                {
                    string yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
                    string tname = "UIHis_Sch" + yearcd;
                    DataTable dtbencrop = objBenFun.getBenCrops(BenRegNo.ToString(), (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(), tname, kon);
                    dtbenCropobj = StaticFunctions.ConvertDataTableToList(dtbencrop);
                }
                catch
                {
                }

                var resp = new
                {
                    Departments = depts,
                    StateInfo = stateInfo,
                    DistrictInfo = districtInfo,
                    SoilType = dtSoilTypeobj,
                    IrrigationType = dtIrrigationobj,
                    LandType = dtLandTypeobj,
                    bdt = StaticFunctions.ConvertDataTableToList(bdt),
                    schemes = Scheobj,
                    llDistrictInfo = lldistrictInfo,
                    llMandalInfo = ll_MandalInfo,
                    llPanchayatInfo = panchayatllList,
                    llVillageInfo = dtVillage_llobj,
                    llHabitationInfo = dtHabitationllobj,
                    CropInfo = dtbenCropobj,
                };

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }

        [HttpGet("Hos_BEPLO_OnSchemeChange")]
        public IActionResult Hos_BEPLO_OnSchemeChange(string Scheme_code, string DepartmentCode, string kon)
        {
            try
            {
                DataTable ComponentType = cxt.bindComponentType(kon, DepartmentCode, Scheme_code);
                var data = StaticFunctions.ConvertDataTableToList(ComponentType);
                if (data == null)
                {
                    return BadRequest(new { Message = "No Component Type Found" });
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }

        [HttpGet("Hos_BEPLO_OnCompTypeChange")]
        public IActionResult Hos_BEPLO_OnCompTypeChange(string CompTypeCd, string kon)
        {
            try
            {
                DataTable Components = cxt.GetComponent(kon, CompTypeCd);
                var data = StaticFunctions.ConvertDataTableToList(Components);

                if (data == null)
                {
                    return BadRequest(new { Message = "No Component Type Found" });
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Something Went Wrong" });
            }
        }

        [HttpGet("Hos_BEPLO_OnCompChange")]
        public IActionResult Hos_BEPLO_OnCompChange(string CompTypeCd, string compcd, string kon)
        {
            try
            {
                _data.Comptype = CompTypeCd;
                _data.Comp = compcd;

                DataTable dtSubcomp = _data.getddlist("Subcomp", kon);
                return Ok(StaticFunctions.ConvertDataTableToList(dtSubcomp));
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_BEPLO_OnSubCompChange")]
        public IActionResult Hos_BEPLO_OnSubCompChange(string subCompcd, string compcd, string compTypecd, string kon)
        {
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;

                DataTable dtCrop = _data.getddlist("Crop", kon);

                if (dtCrop.Rows.Count > 0)
                {
                    var resp1 = new
                    {
                        CropItems = dtCrop,
                    };
                    return Ok(resp1);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_BEPLO_OnCropItemChange")]
        public IActionResult Hos_BEPLO_OnCropItemChange(string BenRegNo, string subCompcd, string compcd, string compTypecd, string cropItemcd, string kon)
        {
            try
            {
                string s1 = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
                string set1 = compTypecd + "," + compcd + "," + subCompcd + "," + cropItemcd;
                DataTable sub = bal.GetCropSubDet(compTypecd, compcd, subCompcd, cropItemcd, s1, kon);

                if ((sub != null) && (sub.Rows.Count != 0))
                {
                    if (sub.Rows[0]["pb_npb"].ToString() == "n")
                    {
                        return Ok(sub.Rows[0]["unit_code"].ToString());
                    }
                    else
                    {
                        return BadRequest(new { Message = "This is Project Based Scheme. Please Select Non Project Based Schemes" });
                    }
                }
                else
                {
                    return BadRequest(new { Message = "Subsidy is not Assigned for this Scheme" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_BEPLO_ForwardScheme")]
        public IActionResult btnSubmit0_Click(string BenRegNo, string kon)
        {
            try
            {
                string s1 = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();

                string year1, year2, dataava, tabexist, result, total1;
                string ptablebm, ptablews, ptablesch, pyear, cyear;
                string cmpt, cmp, bmtable, schtable, wstable;


                string yearcd;
                yearcd = s1;
                //cyear
                year1 = yearcd.Substring(2, 2);
                //cyear
                year2 = yearcd.Substring(7, 2);

                cyear = s1 + (Convert.ToInt32(s1) + 1).ToString();
                pyear = year1.ToString() + year2.ToString();

                //pyear
                ptablebm = "UIHis" + BenRegNo.Substring(5, 2) + "_bm" + pyear;
                ptablesch = "UIHis_Sch" + pyear;
                ptablews = "UIHis" + BenRegNo.Substring(5, 2) + "_ws" + pyear;

                //cyear
                bmtable = "UIHis" + BenRegNo.Substring(5, 2) + "_bm" + cyear;
                wstable = "UIHis" + BenRegNo.Substring(5, 2) + "_ws" + cyear;
                schtable = "UIHis_Sch" + cyear;


                tabexist = bendetails.checktable(bmtable, kon);

                if (tabexist == "0")
                {
                    bendetails.createtableMaintance23(kon, BenRegNo.Substring(5, 2), cyear, kon);
                }
                result = bendetails.updatetables23(ptablebm, ptablews, ptablesch, bmtable, wstable, schtable, kon, BenRegNo, s1);

                if (result == "success")
                {
                    return Ok(new { Message = "Beneficiary Transferred TO Selected Year" });
                }
                else
                {
                    return BadRequest(new { Message = "Data Not Updated" });
                }

            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_UpdateBenComponents_PageLoad")]
        public IActionResult Hos_UpdateBenComponents_LoadScheme(string distcd, string kon)
        {
            try
            {
                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var districtInfo = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                object Yearsobj = StaticFunctions.ConvertDataTableToList(year);

                var resp = new
                {
                    DistrictInfo = districtInfo,
                    Years = Yearsobj
                };

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_UBC_ShowClick")]
        public IActionResult Hos_UpdateBenComponents_ShowClick(string BenRegNo, string distcd, string selectedYearcd, string kon)
        {
            try
            {
                string finYear = cxt.GetFinYear(selectedYearcd, kon);
                string year = finYear.Substring(2, 2) + finYear.Substring(7, 2);

                string tabname = "UIHis_Sch" + year;
                string tabname1 = "UIHis" + distcd + "_ws" + year;
                DataTable sch = null, ws = null;
                try
                {
                    sch = samp.getSCH(BenRegNo, tabname, kon);

                    ws = samp.getWS(BenRegNo, tabname1, kon);
                }
                catch
                { }

                var resp = new
                {
                    Sch = StaticFunctions.ConvertDataTableToList(sch),
                    Ws = StaticFunctions.ConvertDataTableToList(ws)
                };

                return Ok(resp);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        //reqmodel 1 refers to grid view 1 and req model 2 refers to grid view 2.
        [HttpPost("Hos_UBC_Deleteclick")]
        public IActionResult Hos_UpdateBenComponents_Deleteclick(string distcd, string selectedYearcd, [FromBody] List<UpdateBenComponentsReq> reqModel1, string kon)
        {
            try
            {
                string finYear = cxt.GetFinYear(selectedYearcd, kon);
                string year = finYear.Substring(2, 2) + finYear.Substring(7, 2);
                string tabname = "UIHis_Sch" + year;
                string tabname1 = "UIHis" + distcd + "_ws" + year;

                int count = 0;
                string insert;
                foreach (var req in reqModel1)
                {
                    try
                    {
                        string appl = req.BenId;
                        string ctype = req.ctype;
                        string comp = req.comp;
                        string scomp = req.scomp;
                        string citem = req.citem;
                        string syno = req.syno;
                        string landa = req.landa;
                        insert = "Update " + tabname + " set appl_reg_no='O'+ appl_reg_no where appl_reg_no='" + appl + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + scomp + "' and crop_item_code='" + citem + "' and survey_no='" + syno + "' and land_area='" + landa + "'  ";

                        file.insertFilling(insert, kon);
                        count++;

                    }
                    catch (Exception)
                    {
                        return BadRequest(new { Message = "Something Went Wrong While deleteing records." });
                    }
                }
                if (count == 0)
                    return BadRequest(new { Message = "No records Effected" });


                return Ok(new { Message = "Record Deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Hos_UBC_ChangelandBeforeCounsilling")]
        public IActionResult Hos_UBC_ChangelandBeforeCounsilling(string landareatxt, string selectedYearcd, [FromBody] List<UpdateBenComponentsReq> reqModel, string kon)
        {
            try
            {
                string finYear = cxt.GetFinYear(selectedYearcd, kon);
                string year = finYear.Substring(2, 2) + finYear.Substring(7, 2);
                string tabname = "UIHis_Sch" + year;

                int count = 0;
                string insert;
                foreach (var req in reqModel)
                {
                    try
                    {
                        string appl = req.BenId;
                        string ctype = req.ctype;
                        string comp = req.comp;
                        string scomp = req.scomp;
                        string citem = req.citem;
                        string syno = req.syno;
                        string landa = req.landa;
                        insert = "Update " + tabname + " set land_area='" + landareatxt + "' where appl_reg_no='" + appl + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + scomp + "' and crop_item_code='" + citem + "' and survey_no='" + syno + "'  ";

                        file.insertFilling(insert, kon);
                        count++;

                    }
                    catch (Exception)
                    {
                        return BadRequest(new { Message = "Something Went Wrong While deleteing records." });
                    }
                }
                if (count == 0)
                    return BadRequest(new { Message = "No records Effected" });


                return Ok(new { Message = "Records Updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Hos_UBC_SwapScheme")]
        public IActionResult Hos_UBC_ChangelandBeforeCounsilling([FromQuery] string distcd, [FromQuery] string landareatxt, [FromQuery] string selectedYearcd, [FromBody] RequestModel reqModel, [FromQuery] string kon)
        {
            try
            {
                string finYear = cxt.GetFinYear(selectedYearcd, kon);
                string year = finYear.Substring(2, 2) + finYear.Substring(7, 2);
                string tabname = "UIHis_Sch" + year;
                string tabname1 = "UIHis" + distcd + "_ws" + year;

                int count = 0;
                string insert;
                foreach (var req1 in reqModel.reqModel2)
                {

                    foreach (var req in reqModel.reqModel1)
                    {
                        try
                        {
                            string appl = req.BenId;
                            string ctype = req.ctype;
                            string comp = req.comp;
                            string scomp = req.scomp;
                            string citem = req.citem;
                            string syno = req.syno;
                            string landa = req.landa;

                            string appl1 = req1.BenId;
                            string ctype1 = req1.ctype;
                            string comp1 = req1.comp;
                            string scomp1 = req1.scomp;
                            string citem1 = req1.citem;
                            string syno1 = req1.syno;
                            string landa1 = req1.landa;
                            insert = "Update " + tabname1 + " set component_type_code='" + ctype + "' ,component_code='" + comp + "' ,sub_component_code='" + scomp + "' , crop_item_code='" + citem + "' , survey_no='" + syno + "' , land_area_applied='" + landa + "',land_area_sanctioned='" + landa + "' where appl_reg_no='" + appl1 + "' and component_type_code='" + ctype1 + "' and component_code='" + comp1 + "' and sub_component_code='" + scomp1 + "' and crop_item_code='" + citem1 + "' and survey_no='" + syno1 + "' and land_area_applied='" + landa1 + "'  ";

                            file.insertFilling(insert, kon);
                            count++;

                        }
                        catch (Exception)
                        {
                            return BadRequest(new { Message = "Something Went Wrong While deleteing records." });
                        }
                    }
                }

                if (count == 0)
                    return BadRequest(new { Message = "No records Effected" });


                return Ok(new { Message = "Records Updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Hos_UBC_ChangeLandAfterCounsilling")]
        public IActionResult Hos_UBC_ChangeLandAfterCounsilling(string distcd, string landareatxt, string selectedYearcd, [FromBody] List<UpdateBenComponentsReq> reqModel2, string kon)
        {
            try
            {
                string finYear = cxt.GetFinYear(selectedYearcd, kon);
                string year = finYear.Substring(2, 2) + finYear.Substring(7, 2);
                string tabname1 = "UIHis" + distcd + "_ws" + year;
                string tabname2 = "UIHis_StageInspec" + year;

                int count = 0;
                string insert;
                foreach (var req1 in reqModel2)
                {
                    try
                    {
                        string appl1 = req1.BenId;
                        string ctype1 = req1.ctype;
                        string comp1 = req1.comp;
                        string scomp1 = req1.scomp;
                        string citem1 = req1.citem;
                        string syno1 = req1.syno;
                        string landa1 = req1.landa;
                        insert = "Update " + tabname1 + " set land_area_sanctioned='" + landareatxt + "',land_area_applied='" + landareatxt + "' where appl_reg_no='" + appl1 + "' and component_type_code='" + ctype1 + "' and component_code='" + comp1 + "' and sub_component_code='" + scomp1 + "' and crop_item_code='" + citem1 + "' and survey_no='" + syno1 + "'  ";

                        file.insertFilling(insert, kon);

                        try
                        {
                            insert = "Update " + tabname2 + " set land_area_approved='" + landareatxt + "' where appl_reg_no='" + appl1 + "' and component_type_code='" + ctype1 + "' and component_code='" + comp1 + "' and sub_component_code='" + scomp1 + "' and crop_item_code='" + citem1 + "' and survey_no='" + syno1 + "'  ";
                            file.insertFilling(insert, kon);
                        }
                        catch
                        {

                        }
                        count++;

                    }
                    catch (Exception)
                    {
                        return BadRequest(new { Message = "Something Went Wrong While deleteing records." });
                    }
                }

                if (count == 0)
                    return BadRequest(new { Message = "No records Effected" });


                return Ok(new { Message = "Records Updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Hos_UBC_DeleteClickAfterCounsilling")]
        public IActionResult Hos_UBC_DeleteClickAfterCounsilling(string BenRegNo, string distcd, string landareatxt, string selectedYearcd, [FromBody] List<UpdateBenComponentsReq> reqModel2, string kon)
        {
            try
            {
                string finYear = cxt.GetFinYear(selectedYearcd, kon);
                string year = finYear.Substring(2, 2) + finYear.Substring(7, 2);
                string tabname = "UIHis_Sch" + year;
                string tabname1 = "UIHis" + distcd + "_ws" + year;

                int count = 0;
                string insert;
                foreach (var req1 in reqModel2)
                {
                    try
                    {
                        string appl1 = req1.BenId;
                        string ctype1 = req1.ctype;
                        string comp1 = req1.comp;
                        string scomp1 = req1.scomp;
                        string citem1 = req1.citem;
                        string syno1 = req1.syno;
                        string landa1 = req1.landa;


                        DataTable nod = new DataTable();

                        nod = samp.getWSd(BenRegNo, tabname1, ctype1, comp1, scomp1, citem1, kon);
                        if (nod.Rows.Count > 0)
                        {
                            return BadRequest(new { Message = "Cannot Delete Record Approved by District Officer" });
                        }
                        else
                        {
                            insert = "Update " + tabname1 + " set appl_reg_no='O'+ appl_reg_no where appl_reg_no='" + appl1 + "' and component_type_code='" + ctype1 + "' and component_code='" + comp1 + "' and sub_component_code='" + scomp1 + "' and crop_item_code='" + citem1 + "' and survey_no='" + syno1 + "' and land_area_sanctioned='" + landa1 + "'  ";

                            file.insertFilling(insert, kon);
                            count++;
                        }
                    }
                    catch (Exception)
                    {
                        return BadRequest(new { Message = "Something Went Wrong While deleteing records." });
                    }
                }

                if (count == 0)
                    return BadRequest(new { Message = "No records Effected" });


                return Ok(new { Message = "Records Deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("Hos_UBC_changeSurveyno")]
        public IActionResult Hos_UBC_changeSurveyno(string BenRegNo, string distcd, string SurveyNotxt, string selectedYearcd, [FromBody] List<UpdateBenComponentsReq> reqModel2, string kon)
        {
            try
            {
                string finYear = cxt.GetFinYear(selectedYearcd, kon);
                string year = finYear.Substring(2, 2) + finYear.Substring(7, 2);
                string tabname1 = "UIHis" + distcd + "_ws" + year;
                string tabname2 = "UIHis_StageInspec" + year;
                string tabname3 = "UIHis" + distcd + "_bm" + year;
                string tabname4 = "UIHis_Sch" + year;

                int count = 0;
                string insert;
                foreach (var req1 in reqModel2)
                {
                    try
                    {
                        string appl1 = req1.BenId;
                        string ctype1 = req1.ctype;
                        string comp1 = req1.comp;
                        string scomp1 = req1.scomp;
                        string citem1 = req1.citem;
                        string syno1 = req1.syno;
                        string landa1 = req1.landa;
                        // string clientIp = (Request.ServerVariables["HTTP_X_FORWARDED_FOR"] ??
                        //Request.ServerVariables["REMOTE_ADDR"]).Split(',')[0].Trim();
                        string clientIp = "";
                        DateTime date = DateTime.Now;

                        insert = "Update " + tabname3 + " set survey_no='" + SurveyNotxt + "' where appl_reg_no='" + appl1 + "' and survey_no='" + syno1 + "'  ";

                        file.insertFilling(insert, kon);

                        insert = "Update " + tabname4 + " set changesdone=changesdone+','+syno1,changesip=changesip+','+'" + clientIp + "',changesdate=changesdate+','+'" + date + "', survey_no='" + SurveyNotxt + "' where appl_reg_no='" + appl1 + "' and component_type_code='" + ctype1 + "' and component_code='" + comp1 + "' and sub_component_code='" + scomp1 + "' and crop_item_code='" + citem1 + "' and survey_no='" + syno1 + "'  ";

                        file.insertFilling(insert, kon);

                        insert = "Update " + tabname1 + " set survey_no='" + SurveyNotxt + "' where appl_reg_no='" + appl1 + "' and component_type_code='" + ctype1 + "' and component_code='" + comp1 + "' and sub_component_code='" + scomp1 + "' and crop_item_code='" + citem1 + "' and survey_no='" + syno1 + "'  ";

                        file.insertFilling(insert, kon);

                        try
                        {
                            insert = "Update " + tabname2 + " set survey_no='" + SurveyNotxt + "' where appl_reg_no='" + appl1 + "' and component_type_code='" + ctype1 + "' and component_code='" + comp1 + "' and sub_component_code='" + scomp1 + "' and crop_item_code='" + citem1 + "' and survey_no='" + syno1 + "'  ";

                            file.insertFilling(insert, kon);
                        }
                        catch
                        {

                        }
                        count++;
                    }
                    catch (Exception)
                    {
                        return BadRequest(new { Message = "Something Went Wrong While deleteing records." });
                    }
                }

                if (count == 0)
                    return BadRequest(new { Message = "No records Effected" });


                return Ok(new { Message = "Records Updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("Hos_Scheme_Scandocs_others_Upload_SR")]
        public IActionResult Hos_Scheme_Scandocs_others_SR(string BenRegNo, string comp, string kon)
        {
            try
            {
                string ApplicantName = "";
                List<DynamicControl> controls = null;

                year = samp.getyears(kon);

                // string yearcd = cxt.GetYearCodeByRegno(BenRegNo);
                string yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;
                DataRow[] YearRows = year.Select($"year_code = '{yearcd}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();


                tabname = cxt.tablename_by_regno(BenRegNo);
                string tabnamesch = cxt.tableSchname_by_regno(BenRegNo);

                bdt = bdata.getbenidatasch(BenRegNo, tabname, tabnamesch, kon);

                DataTable dt1 = bdata.getackdatacomp(BenRegNo, tabnamesch, yearcd, kon);


                if (bdt.Rows.Count > 0)
                {
                    ApplicantName = bdt.Rows[0]["applicant_name"].ToString();
                    try
                    {
                        string compCd = comp;
                        controls = cxt.CreateDynamicControlsSR(BenRegNo, yearcd, compCd, kon);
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


        [HttpGet("Hos_Scheme_Scandocs_others_Upload_PL")]
        public IActionResult Hos_Scheme_Scandocs_others_PL(string BenRegNo, string comp, string kon)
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


                tabname = cxt.tablename_by_regno(BenRegNo);
                string tabnamesch = cxt.tableSchname_by_regno(BenRegNo);

                bdt = bdata.getbenidatasch(BenRegNo, tabname, tabnamesch, kon);

                DataTable dt1 = bdata.getackdatacomp(BenRegNo, tabnamesch, yearcd, kon);


                if (bdt.Rows.Count > 0)
                {
                    ApplicantName = bdt.Rows[0]["applicant_name"].ToString();
                    try
                    {
                        string compCd = comp;
                        controls = cxt.CreateDynamicControls(BenRegNo, yearcd, compCd, kon);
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



        [HttpGet("Hos_Scheme_Scandocs_others_Upload_PLCL")]
        public IActionResult Hos_Scheme_Scandocs_others_PLCL(string BenRegNo,string comp, string kon)
        {
            try
            {
                string ApplicantName = "";
                List<DynamicControl> controls = null;

                year = samp.getyears(kon);

                // string yearcd = cxt.GetYearCodeByRegno(BenRegNo);
                string yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;
                DataRow[] YearRows = year.Select($"year_code = '{yearcd}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();


                tabname = cxt.tablename_by_regno(BenRegNo);
                string tabnamesch = cxt.tableSchname_by_regno(BenRegNo);

                bdt = bdata.getbenidatasch(BenRegNo, tabname, tabnamesch, kon);

                DataTable dt1 = bdata.getackdatacomp(BenRegNo, tabnamesch, yearcd, kon);


                if (bdt.Rows.Count > 0)
                {
                    ApplicantName = bdt.Rows[0]["applicant_name"].ToString();
                    try
                    {
                        string compCd = dt1.Rows[0]["comp"].ToString();
                        controls = cxt.CreateDynamicControlscl(BenRegNo, yearcd, comp, kon);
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



        [HttpGet("Hos_Scheme_Scandocs_others_Upload_getschdetails")]
        public IActionResult Hos_Scheme_Scandocs_others_getschdetails(string BenRegNo, string dcomp, string kon)
        {
            try
            {
               // string yearcd = cxt.GetYearCodeByRegno(BenRegNo);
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

        [HttpPost("Hos_Scheme_Scandocs_others_Upload_uploadAllDocuments")]
        public async Task<IActionResult> UploadFiles([FromForm] List<IFormFile> files, [FromForm] List<string> fileIds, [FromForm] string regno, [FromForm] string statecd, [FromForm] string distcd, [FromForm] string dcomp, [FromForm] string kon)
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

                        bool result = cxt.updateImage_insert_all(statecd, distcd, regno, imgBinaryData, imgContentType, kon, fileId, yearcd, dcomp, "");

                        if (!result)
                        {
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

        [HttpPost("Hos_Scheme_Scandocs_others_Upload_uploadAllDocuments_Mobile")]
        public IActionResult UploadFilesMobile([FromBody] UploadRequestDto request)
        {
            const long MaxFileSize1 = 2000000; // 2 MB
            const long MaxFileSize2 = 500000;  // 500 KB

            string message = "";
            string yearcd = cxt.GetYearCodeByRegno(request.RegNo);

            foreach (var fileDto in request.Files)
            {
                if (string.IsNullOrEmpty(fileDto.Base64Data))
                {
                    message += $"{fileDto.FileName}: No data provided.\n";
                    continue;
                }

                byte[] fileData;
                try
                {
                    fileData = Convert.FromBase64String(fileDto.Base64Data);
                }
                catch
                {
                    message += $"{fileDto.FileName}: Invalid base64 data.\n";
                    continue;
                }

                long maxSize = string.IsNullOrEmpty(fileDto.FileId) ? MaxFileSize1 : MaxFileSize2;

                if (fileData.Length <= maxSize)
                {
                    bool result = cxt.updateImage_insert_all(
                        request.StateCd,
                        request.DistCd,
                        request.RegNo,
                        fileData,
                        fileDto.ContentType,
                        request.Kon,
                        fileDto.FileId,
                        yearcd,
                        request.DComp,
                        ""
                    );

                    if (!result)
                    {
                        message += $"{fileDto.FileName}: Upload failed.\n";
                    }
                }
                else
                {
                    message += $"{fileDto.FileName}: Upload images should be less than or equal to {(maxSize / 1000)} KB.\n";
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

        public class FileUploadDto
        {
            public string FileName { get; set; }
            public string ContentType { get; set; }
            public string FileId { get; set; } // Can be empty string
            public string Base64Data { get; set; } // Base64 encoded file data
        }

        public class UploadRequestDto
        {
            public List<FileUploadDto> Files { get; set; }
            public string RegNo { get; set; }
            public string StateCd { get; set; }
            public string DistCd { get; set; }
            public string DComp { get; set; }
            public string Kon { get; set; }
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyears(string kon, string applicantName, string swdhName, string distcd, string mandalcd)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);

                    using (SqlCommand cmd = new SqlCommand(
    $"SELECT bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,sch.year_code,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp,ws.land_area_sanctioned FROM UIHis_bm" + years + @" as bm Inner Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Inner Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code=sch.year_code
     WHERE bm.applicant_name LIKE @applicant_name 
     AND bm.swdh_name LIKE @swdh_name 
     AND bm.ll_district_code = @ll_district_code 
     AND bm.ll_mandal_code = @ll_mandal_code order by bm.appl_reg_no,sch.year_code", cons))
                    {
                        try
                        {

                            cmd.Parameters.AddWithValue("@applicant_name", "%" + applicantName + "%");
                            cmd.Parameters.AddWithValue("@swdh_name", "%" + swdhName + "%");
                            cmd.Parameters.AddWithValue("@ll_district_code", distcd);
                            cmd.Parameters.AddWithValue("@ll_mandal_code", mandalcd);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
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
                                    farmer.land_area_own = reader["land_area_sanctioned"].ToString();


                                    existingApplications.Add(farmer);

                                }

                            }
                        }
                        catch { }
                    }
                }
            }
            return existingApplications;
        }

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<FarmerRegistration1_comp> GetExistingApplications_allyearsdist(string kon, string applicantName, string swdhName, string distcd)
        {
            var existingApplications = new List<FarmerRegistration1_comp>();

            ConnectionOpen(kon);
            cons.Open();

            year = samp.getyears(kon);

            if (year.Rows.Count != 0)
            {
                for (int i = 0; i < year.Rows.Count; i++)
                {
                    int yr1 = Convert.ToInt32(year.Rows[i]["year_code"]);
                    int yr2 = yr1 + 1;
                    string years = Convert.ToString(yr1) + Convert.ToString(yr2);

                    using (SqlCommand cmd = new SqlCommand(
    $"SELECT bm.appl_reg_no,bm.applicant_name,swdh_name,so_wo_do_ho,bm.ll_state_code,bm.ll_district_code,bm.ll_mandal_code,bm.ll_panchayat_code,bm.ll_village_code,sch.year_code,c.component_type_name+'/'+c.component_name+'/'+c.sub_component_name+'/'+c.crop_item_name as comp,ws.land_area_sanctioned FROM UIHis_bm" + years + @" as bm Inner Join UIHis_sch" + years + @" as sch on  sch.appl_reg_no=bm.appl_reg_no FULL Outer Join UIHis_ws" + years + @" as ws on  ws.appl_reg_no=bm.appl_reg_no and ws.component_type_code=sch.component_type_code and ws.component_code=sch.component_code and ws.sub_component_code=sch.sub_component_code and ws.crop_item_code=sch.crop_item_code Inner Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code=sch.year_code
     WHERE bm.applicant_name LIKE @applicant_name 
     AND bm.swdh_name LIKE @swdh_name 
     AND bm.ll_district_code = @ll_district_code 
      order by bm.appl_reg_no,sch.year_code", cons))
                    {
                        try
                        {

                            cmd.Parameters.AddWithValue("@applicant_name", "%" + applicantName + "%");
                            cmd.Parameters.AddWithValue("@swdh_name", "%" + swdhName + "%");
                            cmd.Parameters.AddWithValue("@ll_district_code", distcd);


                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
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
                                    farmer.land_area_own = reader["land_area_sanctioned"].ToString();


                                    existingApplications.Add(farmer);

                                }

                            }
                        }
                        catch { }
                    }
                }
            }
            return existingApplications;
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
            {
                if (s1 >= 25)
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

        [HttpGet]
        [Route("[action]")]
        public IEnumerable<AddDistrictmaster> GetDistrictmasters(string kon, string statecd)
        {

            var inputs = new Dictionary<string, string>();
            inputs.Add("kon", kon);
            inputs.Add("statecd", statecd);



            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                // Return a bad request response or handle the validation error accordingly
                return (IEnumerable<AddDistrictmaster>)BadRequest("Invalid registration inputs");
            }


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



        [HttpGet("Hos_Scheme_Filing_pageLoad_ibdc")]
        public IActionResult Hos_Scheme_Filing_pageLoad_ibdc(string statecd, string distcd, string where, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();


                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = "01";
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes("01", kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = "01";
                _data.Scheme = "0";
                DataTable dtCompType = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;


                tabname = cxt.tablename(statecd, distcd, finYear);
                string tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                string strwhere = "(((sch.component_type_code+sch.component_code='5611' or sch.component_type_code+sch.component_code='E211')) and ((sch.component_type_code+sch.component_code+sch.sub_component_code!='561107' or sch.component_type_code+sch.component_code+sch.sub_component_code!='E21107')) )  and npb.adh_approval ='1' ";
                strwhere = strwhere + where;

                dt = councildata.gethoaccepted_new_ibdc_new(statecd, distcd, tabname, tabsch, strwhere, kon);
                if (dt != null)
                {

                    string mandal_c = "";

                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,


                        };
                        return Ok(response);
                    }
                    else
                    {

                        return Ok(null);
                    }
                }
                else
                {

                    return Ok(null);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }



        //New Senority List

        [HttpGet("Hos_Appverification_PageLoadS")]
        public IActionResult AppVerificationS(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("deptcd", deptcd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = new DataTable();
                dtCompType = _data.getddlist("Comptype", kon);
                if (dtCompType.Rows.Count > 0)
                {
                    //ddlcomptype.DataSource = dtCompType;
                }


                int s2 = Convert.ToInt32(s1) + 1;
                //Session["yearcds"] = SelectedYear.ToString() + s2.ToString();

                dt = GetBen.getbendatahov(distcd, adhcd, ho_code, finYear, kon);

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        if (kon == "08" || kon == "34")
                        {

                            //foreach (GridViewRow row in GridView1.Rows)
                            //    row.Enabled = false;
                            //GridView1.Rows[0].Enabled = true;
                        }

                        if (kon == "02")
                        {
                            //txtdocs.Text = "ROR Copy,Pattadar Passbook, Bank Passbook, Aadhar Card";
                        }
                        var response = new
                        {
                            dt1 = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year)
                        };

                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            dt1 = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Approval"
                        };

                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        dt1 = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        StateInfo = stateInfo,
                        DistrictInfo = DistrictName,
                        Years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Approval"
                    };

                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }


        [HttpGet("AV_SubScheme_SelectedIndexChangedS")]
        public IActionResult SubScheme_SelectedIndexChangedS(string statecd, string distcd, string adhcd, string ho_code, string selectedSubSchemecd, string SelectedYear, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {

                DataTable dtCompType = new DataTable();

                dtCompType = objBenFun.GetComponentType(kon);


                dtCompType = samp.getcompstypesstate("01", selectedSubSchemecd, SelectedYear, kon);

                if (dtCompType.Rows.Count > 0)
                {
                    object ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType);

                    DataTable dt = cxt.load_AppVerification_dataS("", statecd, distcd, adhcd, ho_code, selectedSubSchemecd, "", "", "", "", SelectedYear, kon);

                    object objData = Empty;

                    if (dt.Rows.Count > 0)
                    {
                        objData = StaticFunctions.ConvertDataTableToList(dt);
                    }

                    var resp = new
                    {
                        CompType = ComponentType,
                        dt = objData
                    };
                    return Ok(resp);
                }

                return BadRequest(new { Message = "No Components Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }



        [HttpGet("AV_Component_SelectedIndexChangedS")]
        public IActionResult AV_Component_SelectedIndexChangedS(string statecd, string distcd, string adhcd, string ho_code, string subschemcd, string compcd, string compTypecd, string selectedYearcd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;

                DataTable dtSubcomp = _data.getddlist("Subcomp", kon);

                if (dtSubcomp.Rows.Count > 0)
                {
                    object dtSubcompj = StaticFunctions.ConvertDataTableToList(dtSubcomp);
                    DataTable dt = cxt.load_AppVerification_dataS("", statecd, distcd, adhcd, ho_code, subschemcd, compTypecd, compcd, "", "", selectedYearcd, kon);

                    if (dt == null)
                    {
                        var resp2 = new
                        {
                            subcomponents = dtSubcompj,
                            dt = Empty
                        };
                        return Ok(resp2);
                    }


                    if (dt.Rows.Count > 0)
                    {
                        object data = StaticFunctions.ConvertDataTableToList(dt);
                        var resp1 = new
                        {
                            subcomponents = dtSubcompj,
                            dt = data
                        };
                        return Ok(resp1);
                    }

                    var resp = new
                    {
                        subcomponents = dtSubcompj,
                        dt = Empty
                    };
                    return Ok(resp);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Sub_Component_SelectedIndexChangedS")]
        public IActionResult AV_Sub_Component_SelectedIndexChangedS(string statecd, string distcd, string adhcd, string ho_code, string subschemcd, string subCompcd, string compcd, string compTypecd, string selectedYearcd, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("subcompcd", subCompcd);
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;

                DataTable dtCrop = _data.getddlist("Crop", kon);

                if (dtCrop.Rows.Count > 0)
                {
                    object dtCropobj = StaticFunctions.ConvertDataTableToList(dtCrop);
                    DataTable dt = cxt.load_AppVerification_dataS("", statecd, distcd, adhcd, ho_code, subschemcd, compTypecd, compcd, subCompcd, "", selectedYearcd, kon);

                    if (dt == null)
                    {
                        var resp2 = new
                        {
                            CropItems = dtCropobj,
                            dt = Empty
                        };
                        return Ok(resp2);
                    }


                    if (dt.Rows.Count > 0)
                    {
                        object data = StaticFunctions.ConvertDataTableToList(dt);
                        var resp1 = new
                        {
                            CropItems = dtCropobj,
                            dt = data
                        };
                        return Ok(resp1);
                    }

                    var resp = new
                    {
                        CropItems = dtCropobj,
                        dt = Empty
                    };
                    return Ok(resp);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Crop_Item_SelectedIndexChangedS")]
        public IActionResult AV_Crop_Item_SelectedIndexChangedS(string statecd, string distcd, string adhcd, string ho_code, string subschemcd, string subCompcd, string compcd, string compTypecd, string cropItemcd, string selectedYearcd, string kon)
        {

            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("subcompcd", subCompcd);
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("cropcd", cropItemcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;


                DataTable dt = cxt.load_AppVerification_dataS("", statecd, distcd, adhcd, ho_code, subschemcd, compTypecd, compcd, subCompcd, cropItemcd, selectedYearcd, kon);

                if (dt == null)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp = new
                    {
                        dt = data
                    };
                    return Ok(resp);
                }

                if (dt.Rows.Count > 0)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp1 = new
                    {
                        dt = data
                    };
                    return Ok(resp1);
                }

                return BadRequest(new { Message = "No Records Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_year_SelectedIndexChangedS")]
        public IActionResult AV_year_SelectedIndexChangedS(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            //var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {

                DataTable dt = cxt.load_AppVerification_dataS("", statecd, distcd, adhcd, ho_code, "", "", "", "", "", selectedYear, kon);

                if (dt.Rows.Count > 0)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp1 = new
                    {
                        dt = data
                    };
                    return Ok(resp1);
                }

                return BadRequest(new { Message = "No Records Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }



        [HttpPost("SaveEstimate")]
        public IActionResult SaveEstimate(string kon, [FromBody] SaveEstimateRequest request)
        {

            string regno = request.RegistrationNo;
            string year = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;
            string s1 = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;

            try
            {

                if (request == null || request.Estimates == null || request.Estimates.Count == 0)
                {
                    return BadRequest(new { status = "error", message = "Invalid request data" });
                }

                string tabname = tablename(request.RegistrationNo);

                string returns = "";
                int cnt = 0;

                // Equivalent to: bdata = file.getbenidetailss(...)
                var bdata = file.getbenidetailss(
                    request.RegistrationNo,
                    tabname,
                    request.ComponentTypeCode,
                    request.ComponentCode,
                    request.SubComponentCode,
                    request.CropItemCode,
                    request.StateCode
                );


                // Equivalent to: file.getsubsidystatus(...)
                //var subsidyStatus = _fileService.GetSubsidyStatus(
                //    request.RegNo,
                //    DateTime.Today.Year.ToString(), // or Session["cyear"]
                //    request.StateCode
                //);
                string adata = file.getsubsidystatus(regno, year, kon);


                if (bdata != null && bdata.Rows.Count > 0)
                {
                    foreach (var est in request.Estimates)
                    {
                        returns = estint.SetEstimatenew(
                         request.StateCode,
                         request.RegistrationNo,
                         request.ComponentTypeCode,
                         request.ComponentCode,
                         request.SubComponentCode,
                         request.CropItemCode,
                         est.EstimateComponentCode,
                         est.EstimateSubComponentCode,
                         est.FyrPmA,
                         est.SyrPmA,
                         est.TyrPmA,
                         est.Spacing,
                         est.NoOfPlants,
                         request.UserId,
                         s1,
                         request.TopUpAmount
                     );

                        cnt++;
                    }
                }

                if (returns == "0")
                    return Ok(new { status = "warning", message = "Estimate Generated Previously" });

                return Ok(new { status = "success", message = "Data Inserted Successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }

        }

        private string tablename(string regno)
        {
            string stname, year, yearcd, statecd, distcd;

            yearcd = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString();
            statecd = regno.Substring(3, 2);
            distcd = regno.Substring(5, 2);

            int yr1 = Convert.ToInt32(yearcd);
            int yr2 = yr1 + 1;

            if (statecd == "02")
            {
                stname = "ap";
            }
            else
            {
                stname = "ap";
            }


            year = Convert.ToString(yr1) + Convert.ToString(yr2);

            return "UIHis_ws" + year;
        }

        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<IEnumerable<Agency>>> GetAgencymaster(string comptypecd, string compcd, string subcompcd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("kon", kon);
            inputs.Add("comptypecd", comptypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("subcompcd", subcompcd);

            ConnectionOpen(kon);

            var Agency = new List<Agency>();
            try
            {
                cons.Open();
                SqlCommand command = new SqlCommand("select distinct agreg_code,nameof_company from agency_registration ", cons);
                SqlDataReader rdr = command.ExecuteReader();

                while (rdr.Read())
                {
                    Agency Agencys = new Agency();

                    Agencys.agreg_code = rdr["agreg_code"].ToString();
                    Agencys.nameof_company = rdr["nameof_company"].ToString();

                    Agency.Add(Agencys);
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

            return Ok(Agency);
        }



        [HttpPost("Ho_BE_Pre_Counselling_AgencyScheme")]
        public IActionResult Ho_BE_Pre_Counselling_AgencyScheme(string benRegno, string ctype, string comp, string subcomp, string citem, string surveyNo, string kon, string agency)
        {
            tabname = cxt.tabnameforws_by_regno(benRegno);
            string tsch = cxt.tableSchname_by_regno(benRegno);
            string squery = "Select appl_reg_no from " + tabname + " where appl_reg_no='" + benRegno + "' and  component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'";
            DataTable dt = file.getdataany(squery, kon);
            string msg = "";
            if (dt.Rows.Count > 0)
            {
                msg = "Beneficiary Already Approved";
            }
            else
            {

                //ccode, sccode, cicode,surveyno;
                string insert, returns = "0";
                string tabsch = cxt.tableSchname_by_regno(benRegno);

                insert = "Update " + tabsch + " set Agency_ppo='" + agency + "' where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'   ";

                //returns = file.insertFilling(insert, kon);

                //insert = "Delete from " + tabsch + " where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and survey_no='" + surveyNo + "'  ";

                returns = file.insertFilling(insert, kon);
                if (returns == "1")
                {
                    msg = "Agency Updated";
                }
                else
                {
                    msg = "Could not be Updated";
                }
            }
            return Ok(new { Message = msg });
        }







        [HttpGet("Hos_Scheme_Filing_pageLoadwp")]
        public IActionResult Hos_Scheme_Filing_pageLoadwp(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();


                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;

                mand = log.getmandals(statecd, distcd, adhcd, ho_code, kon);

                mandls = mand.Split(',');
                mandals = String.Empty;
                for (int i = 0; i <= mandls.Length - 1; i++)
                {
                    mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
                }

                mandals = mandals.Substring(0, mandals.Length - 3);

                tabname = cxt.tablename(statecd, distcd, finYear);
                string tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                dt = councildata.getapprovedappsforcounsil_newwp(statecd, distcd, mandals, tabname, tabsch, tabnamews, kon);
                if (dt != null)
                {

                    string mandal_c = "";
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        mandal_c = dt.Rows[i]["mandal_code"].ToString();
                        dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                        dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                    }
                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,
                            mandalcd = mandal_c,

                        };
                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            data = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Counselling",
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,
                        };
                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        data = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Counselling",
                        StateDetails = stateInfo,
                        DistrictDetails = DistrictName,
                    };
                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("SaveInput")]
        public IActionResult SaveInput(string kon, [FromBody]  SaveInputRequest request)
        {

            string regno = request.RegistrationNo;
            string year = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;
            string s1 = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;

            try
            {

                if (request == null || request.InputItem == null || request.InputItem.Count == 0)
                {
                    return BadRequest(new { status = "error", message = "Invalid request data" });
                }

                string tabname = tablename(request.RegistrationNo);

                string returns = "";
                int cnt = 0;

                // Equivalent to: bdata = file.getbenidetailss(...)
                var bdata = file.getbenidetailss(
                    request.RegistrationNo,
                    tabname,
                    request.ComponentTypeCode,
                    request.ComponentCode,
                    request.SubComponentCode,
                    request.CropItemCode,
                    request.StateCode
                );


                // Equivalent to: file.getsubsidystatus(...)
                //var subsidyStatus = _fileService.GetSubsidyStatus(
                //    request.RegNo,
                //    DateTime.Today.Year.ToString(), // or Session["cyear"]
                //    request.StateCode
                //);
                string adata = file.getsubsidystatus(regno, year, kon);


                if (bdata != null && bdata.Rows.Count > 0)
                {
                    foreach (var est in request.InputItem)
                    {
                        returns = estint.SetInputsnew(
                         request.StateCode,
                         request.RegistrationNo,
                         request.ComponentTypeCode,
                         request.ComponentCode,
                         request.SubComponentCode,
                         request.CropItemCode,
                         est.inputComponentCode,
                         est.inputSubComponentCode,
                         est.FyrPmA,
                         est.SyrPmA,
                         est.TyrPmA,
                         est.total,
                         est.Spacing,
                         est.NoOfPlants,
                         request.UserId,
                         s1,
                         request.TopUpAmount
                     );

                        cnt++;
                    }
                }

                if (returns == "0")
                    return Ok(new { status = "warning", message = "Input Generated Previously" });

                return Ok(new { status = "success", message = "Data Inserted Successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }

        }


        [HttpPost("Ho_BE_Pre_Counselling_USchemeWP")]
        public IActionResult Ho_BE_Pre_Counselling_USchemeWP(string benRegno, string distcd, string ho_code, string ctype, string comp, string subcomp, string citem, string surveyNo, string land, string kon)
        {
            tabname = cxt.tabnameforws_by_regno(benRegno);
            string tsch = cxt.tableSchname_by_regno(benRegno);

       
                //ccode, sccode, cicode,surveyno;
                string insert, returns = "0";
                string tablen = cxt.tabnameforws_by_regno(benRegno);
                string tabsch = cxt.tableSchname_by_regno(benRegno);

                insert = "Update " + tabname + " set land_area_sanctioned=" + land + " where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'   ";

                //returns = file.insertFilling(insert, kon);

                //insert = "Delete from " + tabsch + " where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and survey_no='" + surveyNo + "'  ";

                returns = file.insertFilling(insert, kon);
                if (returns == "1")
                {
                    msg = "Record Updated";
                }
                else
                {
                    msg = "Could not Drop Record";
                }
       
            
            return Ok(new { Message = msg });
        }


        [HttpPost("Ho_BE_Pre_Counselling_ASchemeWS")]
        public IActionResult Ho_BE_Pre_Counselling_ASchemeWS(string benRegno, string distcd, string ho_code, string ctype, string comp, string subcomp, string citem, string surveyNo, string kon)
        {
            tabname = cxt.tabnameforws_by_regno(benRegno);
            string tsch = cxt.tableSchname_by_regno(benRegno);

            string s1 = (((DateTime.Now.Month <= 3 ? DateTime.Now.Year - 1 : DateTime.Now.Year) % 100)).ToString(); ;
            string input = "Ben_input_Details";

            //DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
            string sdt = file.checkuserexitwp(input, benRegno, ctype, comp, subcomp, citem, s1, kon); //bdata.getbenidataSch(regno, Session["ctcode"].ToString(), Session["ccode"].ToString(), Session["scode"].ToString(), Session["cicode"].ToString(), year,tsch, kon);

            string est = "Ben_subsidy_Details";

            //DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
            string ests = file.checkuserexitwp(est, benRegno, ctype, comp, subcomp, citem, s1, kon);


            if (Convert.ToInt32(sdt) <= 0 || Convert.ToInt32(ests) <= 0)
            {
                msg = "Update Inputs and Estimates";
            }
            else
            {

                //ccode, sccode, cicode,surveyno;
                string insert, returns = "0";
                string tablen = cxt.tabnameforws_by_regno(benRegno);
                // string tabsch = cxt.tableSchname_by_regno(benRegno);

                insert = "Update " + tablen + " set ho_work_approve='1',stage_code='01',work_status='V' where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'   ";


                returns = file.insertFilling(insert, kon);
                if (returns == "1")
                {
                    msg = "Record Forwarded";
                }
                else
                {
                    msg = "Could not be Approved";
                }
            }
          
            return Ok(new { Message = msg });
        }


        [HttpGet("ViewDoc_SearchBenIdHO")]
        public IActionResult ViewDoc_SearchBenIdHO(string statecd, string distcd, string mandalcd, string adhcd, string ho_codeho, string query, string selectedYear, string kon)
        {


            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            //string mand = log.getmandals(statecd, distcd, adhcd, ho_codeho, kon);
            string mand = mandalcd;
            mandls = mand.Split(',');
            for (int i = 0; i <= mandls.Length - 1; i++)
            {
                //  mdt = log.getmandal(statecd, distcd,mandls [i].ToString ());
                mandals = "npb.mandal_code ='" + mandls[i].ToString() + "'" + " or " + mandals;
            }
            mandals = mandals.Substring(0, mandals.Length - 3);
            year = samp.getyears(kon);
            s1 = !string.IsNullOrEmpty(selectedYear) ? selectedYear : s1;

            DataRow[] YearRows = year.Select($"year_code = '{s1}'");
            var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

            string finYear = SelYear[0].YearValue.ToString();

            tabname = cxt.tablename(statecd, distcd, finYear);
            tabnamews = cxt.tablenamews(statecd, distcd, finYear);


            //dt = councildata.getreportdatas(statecd, distcd, mandals, tabname, BenRegno, kon);
            dt = councildata.getapprovedappsforcounsilbenid(statecd, distcd, mandals, tabname, query, kon);
            if (dt != null)
            {
                for (int i = 0; i <= dt.Rows.Count - 1; i++)
                {
                    dt.Rows[i]["bank_code"] = samp.getbankname(statecd, distcd, dt.Rows[i]["bank_code"].ToString(), kon);
                    dt.Rows[i]["mandal_code"] = samp.getmandnm(statecd, distcd, dt.Rows[i]["mandal_code"].ToString(), kon);
                }
                if (dt.Rows.Count <= 0)
                {
                    return BadRequest(new { Message = "No Records For Upload Documents" });

                }
            }
            else
            {
                return BadRequest(new { Message = "No Records For Upload Documents" });

            }
            object data = StaticFunctions.ConvertDataTableToList(dt);

            return Ok(data);
        }




        [HttpGet("ViewDoc_PageLoadHo")]
        public IActionResult ViewDoc_PageLoadHo(string statecd, string distcd, string mandalcd, string adhdcode, string ho_codeho, string deptcd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhdcode);
            inputs.Add("deptcd", deptcd);
            inputs.Add("ho_code", ho_codeho);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {
                ViewDoc_Page_Load_Resp resp = cxt.View_doc_PageLoadnew11(statecd, distcd, mandalcd, adhdcode, ho_codeho, deptcd, kon);

                if (!resp.Success)
                    return BadRequest(new { Message = !string.IsNullOrWhiteSpace(resp.Message) ? resp.Message : "Something Went Wrong" });

                return Ok(resp);
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }


        [HttpPost("ViewDoc_SearchBenIdHO11")]
        public IActionResult ViewDoc_SearchBenIdHO11([FromBody] Viewdocbysearch request)
        {
            dt = new DataTable();

            var inputs = new Dictionary<string, string>
    {
        { "statecd", request.Statecd },
        { "distcd", request.Distcd },
        { "adhcd", request.Adhcd },
        { "kon", request.Kon }
    };

            var validator = new RegistrationValidator();
            if (!validator.ValidateRegistrationInputs(inputs))
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }

            // Build mandals
            mandls = request.Mandalcd.Split(',');
            for (int i = 0; i < mandls.Length; i++)
            {
                mandals = "npb.mandal_code ='" + mandls[i] + "'" + " or " + mandals;
            }
            mandals = mandals.Substring(0, mandals.Length - 3);

            // Year setup
            year = samp.getyears(request.Kon);
            s1 = !string.IsNullOrEmpty(request.SelectedYear) ? request.SelectedYear : s1;
            DataRow[] YearRows = year.Select($"year_code = '{s1}'");
            var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();
            string finYear = SelYear[0].YearValue.ToString();

            tabname = cxt.tablename(request.Statecd, request.Distcd, finYear);
            tabnamews = cxt.tablenamews(request.Statecd, request.Distcd, finYear);

            // Build conditions dynamically
            List<string> conditions = new List<string>();

            if (!string.IsNullOrEmpty(request.BenId))
            {
                conditions.Add($"npb.appl_reg_no = '{request.BenId}'");
            }
            else if (!string.IsNullOrEmpty(request.BenName))
            {
                conditions.Add($"npb.applicant_name ='{request.BenName}'");
            }
            else if (!string.IsNullOrEmpty(request.MobileNo))
            {
                conditions.Add($"npb.mobile_no = '{request.MobileNo}'");
            }
            else if (!string.IsNullOrEmpty(request.MfmbNo))
            {
                conditions.Add($"npb.mfmb_no = '{request.MfmbNo}'");
            }
            else if (!string.IsNullOrEmpty(request.AadharNo))
            {
                conditions.Add($"npb.Aadhaar_no = '{request.AadharNo}'");
            }



            string searchCondition = conditions.Count > 0 ? string.Join(" and ", conditions) : null;


            // Pass condition to data layer
             dt = councildata.getapprovedappsforcounsilbenid(request.Statecd, request.Distcd, mandals, tabname, searchCondition, request.Kon);

            if (dt != null && dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["bank_code"] = samp.getbankname(request.Statecd, request.Distcd, dt.Rows[i]["bank_code"].ToString(), request.Kon);
                    dt.Rows[i]["mandal_code"] = samp.getmandnm(request.Statecd, request.Distcd, dt.Rows[i]["mandal_code"].ToString(), request.Kon);
                }
            }
            else
            {
                return BadRequest(new { Message = "No Records For Upload Documents" });
            }

            object data = StaticFunctions.ConvertDataTableToList(dt);
            return Ok(data);
        }



        [HttpGet("Hos_Scheme_Filing_pageLoadssadmin")]
        public IActionResult Hos_Scheme_Filing_pageLoadssadmin(string statecd, string distcd, string where, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();


                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = "01";
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes("01", kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = "01";
                _data.Scheme = "0";
                DataTable dtCompType = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;


                tabname = cxt.tablename(statecd, distcd, finYear);
                string tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                string strwhere = " and npb.adh_approval ='1' ";
                strwhere = strwhere + where;

                dt = councildata.gethoaccepted_new_ssadmin_new(statecd, distcd, tabname, tabsch, strwhere, kon);
                if (dt != null)
                {

                    string mandal_c = "";

                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,


                        };
                        return Ok(response);
                    }
                    else
                    {

                        return Ok(null);
                    }
                }
                else
                {

                    return Ok(null);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }


        [HttpGet("Hos_Appverification_PageLoad_schemestatus")]
        public IActionResult AppVerification_scheme(string statecd, string ho_code, string deptcd, string distcd, string applregno, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("deptcd", deptcd);
            inputs.Add("distcd", distcd);
            //inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = new DataTable();
                dtCompType = _data.getddlist("Comptype", kon);
                if (dtCompType.Rows.Count > 0)
                {
                    //ddlcomptype.DataSource = dtCompType;
                }


                int s2 = Convert.ToInt32(s1) + 1;
                //Session["yearcds"] = SelectedYear.ToString() + s2.ToString();

                dt = GetBen.getbendatahov_scheme(distcd, ho_code, finYear, applregno, kon);

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        if (kon == "08" || kon == "34")
                        {

                            //foreach (GridViewRow row in GridView1.Rows)
                            //    row.Enabled = false;
                            //GridView1.Rows[0].Enabled = true;
                        }

                        if (kon == "02")
                        {
                            //txtdocs.Text = "ROR Copy,Pattadar Passbook, Bank Passbook, Aadhar Card";
                        }
                        var response = new
                        {
                            dt1 = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year)
                        };

                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            dt1 = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Approval"
                        };

                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        dt1 = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        StateInfo = stateInfo,
                        DistrictInfo = DistrictName,
                        Years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Approval"
                    };

                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

















        [HttpGet("AV_year_SelectedIndexChangedScheme_status")]
        public IActionResult AV_year_SelectedIndexChangedScheme_status(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string applregno, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);

            inputs.Add("kon", kon);
            //var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {

                DataTable dt = cxt.load_AppVerification_dataScheme_status("", statecd, distcd, adhcd, ho_code, "", "", "", "", "", selectedYear, applregno, kon);

                if (dt.Rows.Count > 0)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp1 = new
                    {
                        dt = data
                    };
                    return Ok(resp1);
                }

                return BadRequest(new { Message = "No Records Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }



        //SSO

        [HttpGet("Hos_Scheme_Filing_pageLoad_sso")]
        public IActionResult Hos_Scheme_Filing_pageLoad_sso(string statecd, string distcd, string where, string kon)
        {
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();


                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = "01";
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes("01", kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = "01";
                _data.Scheme = "0";
                DataTable dtCompType = _data.getddlist("Comptype", kon);

                int s2 = Convert.ToInt32(s1) + 1;


                tabname = cxt.tablename(statecd, distcd, finYear);
                string tabsch = cxt.tablenamesch(statecd, distcd, finYear);
                tabnamews = cxt.tablenamews(statecd, distcd, finYear);

                //string strwhere = "(((sch.component_type_code+sch.component_code='5611' or sch.component_type_code+sch.component_code='E211')) and ((sch.component_type_code+sch.component_code+sch.sub_component_code!='561107' or sch.component_type_code+sch.component_code+sch.sub_component_code!='E21107')) )  and npb.adh_approval ='1' ";
                string strwhere = "(sch.component_type_code='C2' )  and npb.adh_approval ='1' ";
                strwhere = strwhere + where;

                dt = councildata.gethoaccepted_new_sso_new(statecd, distcd, tabname, tabsch, strwhere, kon);
                if (dt != null)
                {

                    string mandal_c = "";

                    if (dt.Rows.Count > 0)
                    {
                        var response = new
                        {
                            data = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            years = StaticFunctions.ConvertDataTableToList(year),
                            StateDetails = stateInfo,
                            DistrictDetails = DistrictName,


                        };
                        return Ok(response);
                    }
                    else
                    {

                        return Ok(null);
                    }
                }
                else
                {

                    return Ok(null);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }



        [HttpPost("Ho_BE_Pre_Counselling_ASchemesso")]
        public IActionResult Ho_BE_Pre_Counselling_ASchemesso(string benRegno, string distcd, string ho_code, string ctype, string comp, string subcomp, string citem, string surveyNo, string kon)
        {
            tabname = cxt.tabnameforws_by_regno(benRegno);
            string tsch = cxt.tableSchname_by_regno(benRegno);
            string squery = "Select appl_reg_no from " + tsch + " where appl_reg_no='" + benRegno + "' and  component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and SSO_Approval is NULL";
            DataTable dt = file.getdataany(squery, kon);
            string msg = "";
            if (dt.Rows.Count == 0)
            {
                msg = "Beneficiary Already Approved";
            }
            else
            {
                DataTable bdt = bdata.getbenidata(benRegno, tabname, kon);
                DataTable sdt = councildata.getapprovedappsforcounsilben(kon, distcd, tsch, ctype, comp, subcomp, citem, benRegno, kon); //bdata.getbenidataSch(regno, Session["ctcode"].ToString(), Session["ccode"].ToString(), Session["scode"].ToString(), Session["cicode"].ToString(), year,tsch, kon);

                //ccode, sccode, cicode,surveyno;
                string insert, returns = "0";
                string tablen = cxt.tabnameforws_by_regno(benRegno);
                string tabsch = cxt.tableSchname_by_regno(benRegno);

                insert = "Update " + tabsch + " set SSO_Approval='1',SSO_Approval_date=getdate() where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "'   ";

                //returns = file.insertFilling(insert, kon);

                //insert = "Delete from " + tabsch + " where appl_reg_no='" + benRegno + "' and component_type_code='" + ctype + "' and component_code='" + comp + "' and sub_component_code='" + subcomp + "' and crop_item_code='" + citem + "' and survey_no='" + surveyNo + "'  ";

                returns = file.insertFilling(insert, kon);
                if (returns == "1")
                {
                    msg = "Record Droped";
                }
                else
                {
                    msg = "Could not Drop Approved";
                }
            }
            return Ok(new { Message = msg });
        }


        [HttpPost("Hos_LFE_Reject_For_RecounsillingTA")]
        public IActionResult Hos_LFE_Reject_For_RecounsillingTA([FromBody] List<LFE_ForwardTocounsilling> req, [FromQuery] string kon, string remarks)
        {
            try
            {
                if (req.Count == 0)
                {
                    return BadRequest(new { Message = "Try again Later." });
                }

                foreach (var item in req)
                {
                    string wstab = cxt.tabnameforws_by_regno(item.benRegno);

                    string stm = "UPDATE " + wstab + " SET est_proced_farmer_ho=NULL,est_proced_farmer=NULL,adh_work_approve=NULL,Land_area_sanctioned=NULL WHERE appl_reg_no='" + item.benRegno + "' and component_type_code='"+item.component_type_code+"' and component_code='"+item.component_code+"' and sub_component_code='"+item.sub_component_code+"' and crop_item_code='"+item.crop_item_code+"'  ";
                    file.updateFillingep(stm, kon);

                }
                return Ok(new { Message = "Forwarded" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error occured" });
            }
        }



        [HttpGet("Hos_Appverification_PageLoadrej")]
        public IActionResult AppVerificationrej(string statecd, string adhcd, string ho_code, string deptcd, string distcd, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("deptcd", deptcd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                DataTable dtState = _data.getddlist("State", kon);

                DataRow[] StateRows = dtState.Select($"state_code = '{statecd}'");
                var stateInfo = StateRows.Select(row => new { StateCode = row["state_code"], StateName = row["state_name"], }).ToList();

                _data.Statecode = statecd;

                DataTable dtDist = _data.getddlist("District", kon);
                DataRow[] districtRows = dtDist.Select($"district_code = '{distcd}'");
                var DistrictName = districtRows.Select(row => new { DistCode = row["district_code"], DistrictName = row["district_name"], }).ToList();

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{s1}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                _data.Departmentcode = deptcd;
                //sch
                DataTable SSche = new DataTable();
                SSche = objBenFun.GetSSchemes(deptcd, kon);

                string ddl_scheme0_SelectedValue = "01";

                //sche1 = subscheme
                DataTable Sche1 = new DataTable();
                Sche1 = objBenFun.GetSchemesset(ddl_scheme0_SelectedValue, kon);
                Sche1.DefaultView.Sort = Sche1.Columns[1].ColumnName.ToString();



                _data.Departmentcode = deptcd;
                _data.Scheme = "0";
                DataTable dtCompType = new DataTable();
                dtCompType = _data.getddlist("Comptype", kon);
                if (dtCompType.Rows.Count > 0)
                {
                    //ddlcomptype.DataSource = dtCompType;
                }


                int s2 = Convert.ToInt32(s1) + 1;
                //Session["yearcds"] = SelectedYear.ToString() + s2.ToString();

                dt = GetBen.getbendatahovrejall(distcd, adhcd, ho_code, finYear, kon);

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        if (kon == "08" || kon == "34")
                        {

                            //foreach (GridViewRow row in GridView1.Rows)
                            //    row.Enabled = false;
                            //GridView1.Rows[0].Enabled = true;
                        }

                        if (kon == "02")
                        {
                            //txtdocs.Text = "ROR Copy,Pattadar Passbook, Bank Passbook, Aadhar Card";
                        }
                        var response = new
                        {
                            dt1 = StaticFunctions.ConvertDataTableToList(dt),
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year)
                        };

                        return Ok(response);
                    }
                    else
                    {
                        var response = new
                        {
                            dt1 = Empty,
                            Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                            SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                            ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                            StateInfo = stateInfo,
                            DistrictInfo = DistrictName,
                            Years = StaticFunctions.ConvertDataTableToList(year),
                            Message = "No Records For Approval"
                        };

                        return Ok(response);
                    }
                }
                else
                {
                    var response = new
                    {
                        dt1 = Empty,
                        Schemes = StaticFunctions.ConvertDataTableToList(SSche),
                        SubSchemes = StaticFunctions.ConvertDataTableToList(Sche1),
                        ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType),
                        StateInfo = stateInfo,
                        DistrictInfo = DistrictName,
                        Years = StaticFunctions.ConvertDataTableToList(year),
                        Message = "No Records For Approval"
                    };

                    return Ok(response);
                }
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }



        //Rej

        [HttpGet("AV_SubScheme_SelectedIndexChangedrej")]
        public IActionResult SubScheme_SelectedIndexChangedrej(string statecd, string distcd, string adhcd, string ho_code, string selectedSubSchemecd, string SelectedYear, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            bool isValid = validator.ValidateRegistrationInputs(inputs);

            if (!isValid)
            {
                return BadRequest(new { Message = "Invalid inputs" });
            }
            try
            {

                DataTable dtCompType = new DataTable();

                dtCompType = objBenFun.GetComponentType(kon);


                dtCompType = samp.getcompstypesstate("01", selectedSubSchemecd, SelectedYear, kon);

                if (dtCompType.Rows.Count > 0)
                {
                    object ComponentType = StaticFunctions.ConvertDataTableToList(dtCompType);

                    DataTable dt = cxt.load_AppVerification_datarej("", statecd, distcd, adhcd, ho_code, selectedSubSchemecd, "", "", "", "", SelectedYear, kon);

                    object objData = Empty;

                    if (dt.Rows.Count > 0)
                    {
                        objData = StaticFunctions.ConvertDataTableToList(dt);
                    }

                    var resp = new
                    {
                        CompType = ComponentType,
                        dt = objData
                    };
                    return Ok(resp);
                }

                return BadRequest(new { Message = "No Components Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Comptype_SelectedIndexChangedrej")]
        public IActionResult AV_Comptype_SelectedIndexChangedrej(string compTypecd, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                DataTable dtComponent = new DataTable();

                dtComponent = _data.getddlist("Comp", kon);

                var resp = new
                {
                    Componenets = StaticFunctions.ConvertDataTableToList(dtComponent),
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Component_SelectedIndexChangedrej")]
        public IActionResult AV_Component_SelectedIndexChangedrej(string compcd, string compTypecd, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;

                DataTable dtSubcomp = _data.getddlist("Subcomp", kon);

                var resp = new
                {
                    Subcomponents = StaticFunctions.ConvertDataTableToList(dtSubcomp)
                };
                return Ok(resp);

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Sub_Component_SelectedIndexChangedrej")]
        public IActionResult AV_Sub_Component_SelectedIndexChangedrej(string statecd, string distcd, string adhcd, string ho_code, string subschemcd, string subCompcd, string compcd, string compTypecd, string selectedYearcd, string kon)
        {
            dt = new DataTable();
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("subcompcd", subCompcd);
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;

                DataTable dtCrop = _data.getddlist("Crop", kon);

                if (dtCrop.Rows.Count > 0)
                {
                    object dtCropobj = StaticFunctions.ConvertDataTableToList(dtCrop);
                    DataTable dt = cxt.load_AppVerification_datarej("", statecd, distcd, adhcd, ho_code, subschemcd, compTypecd, compcd, subCompcd, "", selectedYearcd, kon);

                    if (dt == null)
                    {
                        var resp2 = new
                        {
                            CropItems = dtCropobj,
                            dt = Empty
                        };
                        return Ok(resp2);
                    }


                    if (dt.Rows.Count > 0)
                    {
                        object data = StaticFunctions.ConvertDataTableToList(dt);
                        var resp1 = new
                        {
                            CropItems = dtCropobj,
                            dt = data
                        };
                        return Ok(resp1);
                    }

                    var resp = new
                    {
                        CropItems = dtCropobj,
                        dt = Empty
                    };
                    return Ok(resp);
                }
                else
                {
                    return BadRequest(new { Message = "No crops Found" });
                }

            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_Crop_Item_SelectedIndexChangedrej")]
        public IActionResult AV_Crop_Item_SelectedIndexChangedrej(string statecd, string distcd, string adhcd, string ho_code, string subschemcd, string subCompcd, string compcd, string compTypecd, string cropItemcd, string selectedYearcd, string kon)
        {

            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("subcompcd", subCompcd);
            inputs.Add("comptypcd", compTypecd);
            inputs.Add("compcd", compcd);
            inputs.Add("cropcd", cropItemcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {
                _data.Comptype = compTypecd;
                _data.Comp = compcd;
                _data.Subcomp = subCompcd;


                DataTable dt = cxt.load_AppVerification_datarej("", statecd, distcd, adhcd, ho_code, subschemcd, compTypecd, compcd, subCompcd, cropItemcd, selectedYearcd, kon);

                if (dt == null)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp = new
                    {
                        dt = data
                    };
                    return Ok(resp);
                }

                if (dt.Rows.Count > 0)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp1 = new
                    {
                        dt = data
                    };
                    return Ok(resp1);
                }

                return BadRequest(new { Message = "No Records Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpGet("AV_year_SelectedIndexChangedrej")]
        public IActionResult AV_year_SelectedIndexChangedrej(string statecd, string distcd, string adhcd, string ho_code, string selectedYear, string kon)
        {
            var inputs = new Dictionary<string, string>();
            inputs.Add("statecd", statecd);
            inputs.Add("distcd", distcd);
            inputs.Add("adhcd", adhcd);
            inputs.Add("ho_code", ho_code);
            inputs.Add("kon", kon);
            var validator = new RegistrationValidator();
            //bool isValid = validator.ValidateRegistrationInputs(inputs);

            //if (!isValid)
            //{
            //    return BadRequest(new { Message = "Invalid inputs" });
            //}
            try
            {

                DataTable dt = cxt.load_AppVerification_datarej("", statecd, distcd, adhcd, ho_code, "", "", "", "", "", selectedYear, kon);

                if (dt.Rows.Count > 0)
                {
                    object data = StaticFunctions.ConvertDataTableToList(dt);
                    var resp1 = new
                    {
                        dt = data
                    };
                    return Ok(resp1);
                }

                return BadRequest(new { Message = "No Records Found" });
            }
            catch (Exception)
            {
                return BadRequest(new { Message = "Internal Error Occured" });
            }
        }

        [HttpPost("AV_Search_Beneficiaryrej")]
        public IActionResult AV_Search_Beneficiaryrej([FromBody] AV_Search_Ben_Req req, [FromQuery] string kon)
        {
            try
            {
                char delimiter = req.Date_of_Applications.Contains("-") ? '-' : '/';
                string[] dates = req.Date_of_Applications.Split(delimiter);
                string strwhere = "";

                year = samp.getyears(kon);

                DataRow[] YearRows = year.Select($"year_code = '{req.Selectedyearcd}'");
                var SelYear = YearRows.Select(row => new { YearValue = row["year_desc"] }).ToList();

                string finYear = SelYear[0].YearValue.ToString();

                if (!string.IsNullOrWhiteSpace(req.statecd))
                {
                    strwhere = strwhere + "npb.state_code='" + req.statecd + "' and ";

                }
                if (!string.IsNullOrWhiteSpace(req.Name_Of_Beneficiary))
                {

                    strwhere = strwhere + "(npb.applicant_name LIKE '%" + req.Name_Of_Beneficiary + "%')  and ";
                }

                if (!string.IsNullOrWhiteSpace(req.Beneficiary_ID))
                {

                    strwhere = strwhere + "npb.appl_reg_no= '" + req.Beneficiary_ID + "'  and ";
                }

                if (!string.IsNullOrWhiteSpace(req.Date_of_Applications))
                {
                    try
                    {
                        strwhere = strwhere + "((npb.date_appl = '" + dates[0].TrimStart('0') + "/" + dates[1].TrimStart('0') + "/" + dates[2] + "' or npb.date_appl = '" + dates[1].TrimStart('0') + "/" + dates[0].TrimStart('0') + "/" + dates[2] + "') or (npb.date_appl='" + req.Date_of_Applications + "')) and ";
                    }
                    catch
                    {
                        string[] dates1 = req.Date_of_Applications.Split('-');
                        strwhere = strwhere + "((npb.date_appl = '" + dates1[0].TrimStart('0') + "-" + dates1[1].TrimStart('0') + "-" + dates1[2] + "' or npb.date_appl = '" + dates1[1].TrimStart('0') + "-" + dates1[0].TrimStart('0') + "-" + dates1[2] + "') or (npb.date_appl='" + req.Date_of_Applications + "')) and ";

                    }
                }
                if (!string.IsNullOrWhiteSpace(req.Date_Applications_Filed))
                {
                    strwhere = strwhere + "npb.Date = '" + req.Date_Applications_Filed + "' and ";
                }
                if (!string.IsNullOrWhiteSpace(req.from_Time) && !string.IsNullOrWhiteSpace(req.to_Time))
                {
                    // Assuming from_Time and to_Time are in the format "HH:mm"
                    string fromTime = req.from_Time + ":00"; // Add seconds
                    string toTime = req.to_Time + ":00";     // Add seconds

                    strwhere += $"(npb.Time BETWEEN '{fromTime}' AND '{toTime}') AND ";
                }
                else if (!string.IsNullOrWhiteSpace(req.from_Time))
                {
                    string fromTime = req.from_Time + ":00"; // Add seconds
                    strwhere += $"npb.Time = '{fromTime}' AND ";
                }

                try
                {
                    strwhere = strwhere.Substring(0, strwhere.Length - 4);
                }
                catch
                {
                }

                dt = GetBen.getbendatahovcrej(req.distcd, req.adhcd, req.ho_code, strwhere, finYear, kon);

                if (dt == null)
                    return BadRequest(new { Message = "No Records found" });

                object data = StaticFunctions.ConvertDataTableToList(dt);

                if (data == null)
                    return BadRequest(new { Message = "No Records found" });

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = "Internal Error Occured", Error = ex.Message });
            }
        }





    }

}
