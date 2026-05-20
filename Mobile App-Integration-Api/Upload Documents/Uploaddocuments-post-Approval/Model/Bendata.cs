using Microsoft.Data.SqlClient;
using System.Data;
using System.Configuration;
using Microsoft.Extensions.Configuration;
namespace UIHisApi.Areas.Farmer_User.Models
{
    public class Bendata
    {
        private IConfiguration _configuration;
        public Bendata(IConfiguration configuration)
        {
            _configuration = configuration;
            ds = new DataSet();

        }
        SqlConnection cn;
        SqlDataAdapter da, dam, dabadd, da1, da2, dabdata;
        SqlCommandBuilder bldr, bldrm;
        SqlCommand cmd;
        SqlDataReader dr;
        DataTable dt;
        DataSet ds, dsstate, usrtype;
        DataRow rec;
        DataRow[] re;
        String bcode;

        int sno;
        string bsname, vcode, comsgrp1, comsgrp2, comsgrp3, scode, mcode, habitationcode, ecscd, castcode, qualicode, stdcode, catcode, dcode, age, bfname, blname, unit, year, crop, syno, appdate, soiltype, btypecode, irrigation, fname, gender, hscno, strtloc, pan, email, larea, ltype, fax, remarks1, remarks2, bank, branch, acno, subcompo, compo, mobile, ph, pin, dripirr, borewel, apmip, vermi;
        public int Sno
        {
            get { return sno; }
            set { sno = value; }
        }
        public String Unit
        {
            get { return unit; }
            set { unit = value; }
        }

        public String Comsgrp1
        {
            get { return comsgrp1; }
            set { comsgrp1 = value; }
        }
        public String Comsgrp2
        {
            get { return comsgrp2; }
            set { comsgrp2 = value; }
        }
        public String Comsgrp3
        {
            get { return comsgrp3; }
            set { comsgrp3 = value; }
        }
        public String ECSCD
        {
            get { return ecscd; }
            set { ecscd = value; }
        }

        public String Bsname
        {
            get { return bsname; }
            set { bsname = value; }
        }
        public String Bfname
        {
            get { return bfname; }
            set { bfname = value; }
        }
        public String Blname
        {
            get { return blname; }
            set { blname = value; }
        }

        public String Component
        {
            get { return compo; }
            set { compo = value; }
        }
        public String Crop
        {
            get { return crop; }
            set { crop = value; }
        }

        public String SubComponent
        {
            get { return subcompo; }
            set { subcompo = value; }
        }

        public String Fname
        {
            get { return fname; }
            set { fname = value; }
        }

        public String Bank
        {
            get { return bank; }
            set { bank = value; }
        }
        public String Branch
        {
            get { return branch; }
            set { branch = value; }
        }
        public String Acno
        {
            get { return acno; }
            set { acno = value; }
        }
        public String Gender
        {
            get { return gender; }
            set { gender = value; }
        }
        public String HScno
        {
            get { return hscno; }
            set { hscno = value; }
        }

        public String Strtloc
        {
            get { return strtloc; }
            set { strtloc = value; }
        }
        public String Pan
        {
            get { return pan; }
            set { pan = value; }
        }

        public String Bcode
        {
            get { return bcode; }
            set { bcode = value; }
        }

        public String Email
        {
            get { return email; }
            set { email = value; }
        }
        public String Larea
        {
            get { return larea; }
            set { larea = value; }
        }

        public String Ltype
        {
            get { return ltype; }
            set { ltype = value; }
        }
        public String Remarks1
        {
            get { return remarks1; }
            set { remarks1 = value; }
        }
        public String Remarks2
        {
            get { return remarks2; }
            set { remarks2 = value; }
        }

        public String Vcode
        {
            get { return vcode; }
            set { vcode = value; }
        }
        public String Btypecode
        {
            get { return btypecode; }
            set { btypecode = value; }
        }

        public String Mcode
        {
            get { return mcode; }
            set { mcode = value; }
        }

        public String Dcode
        {
            get { return dcode; }
            set { dcode = value; }
        }

        public String Scode
        {
            get { return scode; }
            set { scode = value; }
        }

        public String Castcode
        {
            get { return castcode; }
            set { castcode = value; }
        }

        public String Catcode
        {
            get { return catcode; }
            set { catcode = value; }
        }

        public String Qualicode
        {
            get { return qualicode; }
            set { qualicode = value; }
        }

        public String Age
        {
            get { return age; }
            set { age = value; }
        }

        public String Stdcode
        {
            get { return stdcode; }
            set { stdcode = value; }
        }
        public String Ph
        {
            get { return ph; }
            set { ph = value; }
        }
        public String Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

        public String Fax
        {
            get { return fax; }
            set { fax = value; }
        }
        public String Year
        {
            get { return year; }
            set { year = value; }
        }
        public String Irrigation
        {
            get { return irrigation; }
            set { irrigation = value; }
        }
        public String Dripirr
        {
            get { return dripirr; }
            set { dripirr = value; }
        }
        public String Vermi
        {
            get { return vermi; }
            set { vermi = value; }
        }
        public String Apmip
        {
            get { return apmip; }
            set { apmip = value; }
        }
        public String Borewell
        {
            get { return borewel; }
            set { borewel = value; }
        }
        public String Soiltype
        {
            get { return soiltype; }
            set { soiltype = value; }
        }
        public String Appdate
        {
            get { return appdate; }
            set { appdate = value; }
        }
        public String Pin
        {
            get { return pin; }
            set { pin = value; }
        }

        public String Syno
        {
            get { return syno; }
            set { syno = value; }
        }
        public String HabitationCode
        {
            get { return habitationcode; }
            set { habitationcode = value; }
        }





        public string Addbenficiary(string kon)
        {
            ConnectionOpen(kon);
            dabadd = new SqlDataAdapter("select * from npb_beneficiary_master", cn);
            dabadd.Fill(ds, "Bendetails");
            bldr = new SqlCommandBuilder(dabadd);

            rec = ds.Tables["Bendetails"].NewRow();

            string regno = Convert.ToString(Scode) + Convert.ToString(Dcode) + Convert.ToString(Mcode);
            string benno = getregno(regno, Year, kon);
            if (benno != "")
            {
                int bcd = Convert.ToInt32(benno);
                bcd = bcd + 1;
                if (Scode == "01" || Scode == "02" || Scode == "03" || Scode == "04" || Scode == "05" || Scode == "06" || Scode == "07" || Scode == "08" || Scode == "09")
                    Bcode = "0" + Convert.ToString(bcd);
                else
                    Bcode = Convert.ToString(bcd);
            }
            else
            {
                Bcode = regno + "001";
            }

            // Bcode =regno + bcode;
            rec["appl_reg_no"] = Bcode;
            //  rec["applicant_sname"] = Bsname;
            rec["applicant_fname"] = Bfname;
            //  rec["applicant_lname"] = Blname;
            rec["gender"] = Gender;
            rec["fathers_name"] = Fname;
            //   rec["relation_applicant"] = Relationapp;
            rec["date_appl"] = Appdate;

            rec["h_no"] = HScno;
            rec["street_location"] = Strtloc;
            rec["village_code"] = Vcode;
            rec["mandal_code"] = Mcode;
            rec["district_code"] = Dcode;
            rec["state_code"] = Scode;
            //  rec["panchayat_code"] = Panchayatcode;

            rec["applicant_age"] = Age;
            rec["appl_type"] = Btypecode;
            rec["applicant_category"] = Catcode;
            rec["applicant_caste"] = Castcode;
            rec["edu_qual_code"] = Qualicode;

            rec["component_code"] = Component;
            rec["sub_component_code"] = SubComponent;
            rec["crop_item_code"] = Crop;
            rec["year_code"] = Year;

            rec["components_group1"] = Comsgrp1;
            rec["components_group2"] = Comsgrp2;
            rec["components_group3"] = Comsgrp3;

            rec["irrigation_source_code"] = Irrigation;


            rec["drip_irrigation"] = Dripirr;
            rec["applied_apmip"] = Apmip;
            rec["bore_well"] = Borewell;
            rec["vermi_compost"] = Vermi;

            rec["landtype_code"] = Ltype;
            rec["land_area"] = Larea;
            rec["soil_type_code"] = Soiltype;
            rec["unit"] = Unit;

            rec["std_code"] = Stdcode;
            rec["phone_resi"] = Ph;
            rec["pin_code"] = Pin;
            rec["mobile_no"] = Mobile;
            rec["fax_no"] = Fax;
            rec["pan_no"] = Pan;
            rec["email_id"] = Email;
            rec["sy_no"] = Syno;

            rec["bank_code"] = Bank;
            rec["branch_code"] = Branch;
            rec["account_no"] = Acno;
            rec["branch_ECS_code"] = ECSCD;

            //   rec["remarks1"] = Remarks1;
            //   rec["remarks2"] = Remarks2;

            ds.Tables["Bendetails"].Rows.Add(rec);
            dabadd.Update(ds, "Bendetails");

            return Bcode;

        }

        private string getregno(string regno, string year, string kon)
        {
            ConnectionOpen(kon);

            string reg = "";
            string sqlstr = "select max(appl_reg_no) as MAXNUM from npb_beneficiary_master where appl_reg_no like '" + regno + "%' and year_code='" + year + "'";
            cn.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                reg = dr[0].ToString().Trim();
            }
            cn.Close();
            return reg;
        }

        /*  private void addadmin(string Lcode)
          {
              DataRow rec = getlabRec(Lcode) ;
              usr = new users();
              usr.Unam = "Admin";
              usr.Pwd = rec["Password"].ToString();
              usr.Type = "Admin";
              usr.Stlcd = Lcode;
              usr.addusr();  

          }*/
        public DataTable getstate()
        {
            return dsstate.Tables["lstate"];
        }
        public DataTable getlabdata()
        {
            return ds.Tables["lab"];
        }

        public bool validate(String u, String p)
        {
            re = ds.Tables["lab"].Select("Lab_name='" + u + "'and " + "Password='" + p + "'");
            if (re.Length > 0)
                return true;
            else
                return false;
        }

        public DataRow getrow(String u, String p)
        {
            re = ds.Tables["lab"].Select("Lab_name='" + u + "'and " + "Password='" + p + "'");
            return re[0];
        }

        public string getlabstate(String stlno)
        {
            re = ds.Tables["lab"].Select("Lab_Code='" + stlno + "'");
            return re[0]["stcode"].ToString();
        }

        public void updatsen(String Stlno, int k, string kon)
        {
            ConnectionOpen(kon);
            String sqlstr = "Update Master_Count set Sen_Cnt=" + k + " where STLno='" + Stlno + "'";
            cn.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cn);
            cmd.ExecuteNonQuery();
            cn.Close();

        }

        public long getVistno(string kon)
        {
            ConnectionOpen(kon);
            long cnt;
            string sqlstr = "Select Counter from Vist_Counter";
            cn.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cn);
            cnt = Convert.ToInt64(cmd.ExecuteScalar());
            cn.Close();
            return cnt;
        }

        public void UpdateVistno(long cnt, string kon)
        {
            ConnectionOpen(kon);

            string sqlstr = "update Vist_Counter set Counter=" + cnt;
            cn.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cn);
            cmd.ExecuteNonQuery();
            cn.Close();
        }

        public string getstatus(int sno, string kon)
        {
            ConnectionOpen(kon);
            string state = "";
            string sqlstr = "select Astatus from Templab where Sno=" + sno;
            cn.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                state = dr[0].ToString().Trim();
            }
            cn.Close();
            return state;
        }

        public string lastrow(string labcd, string year, string kon)
        {
            ConnectionOpen(kon);

            string roc = "";
            string sqlstr = "select Roc_no from reglot where Roc_no=(select Max(roc_no) from reglot where Stlno='" + labcd + "'and Year='" + year + "') and Stlno='" + labcd + "'";
            cn.Open();
            SqlCommand cmd = new SqlCommand(sqlstr, cn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                roc = dr[0].ToString().Trim();
            }
            cn.Close();
            return roc;
        }

        public bool validate(string stcode, string u, string uname, string pwd)
        {
            re = ds.Tables["lab"].Select(" stcode='" + stcode + "'and Uname='" + uname + "'and Lab_name='" + u + "'and Pwd='" + pwd + "'");
            if (re.Length > 0)
                return true;
            else
                return false;
        }

        public DataRow getrow(string stcode, string u, string uname, string pwd)
        {
            re = ds.Tables["lab"].Select(" stcode='" + stcode + "'and Uname='" + uname + "'and Lab_name='" + u + "'and Pwd='" + pwd + "'");
            return re[0];
        }

        public DataTable getusertype()
        {
            return usrtype.Tables["utype"];
        }

        public string geturl(string p)
        {
            int uid = Convert.ToInt32(p);
            re = usrtype.Tables["utype"].Select(" Ucode=" + uid);
            return re[0]["Url"].ToString();
        }

        public DataTable getbendata(string p, string kon)
        {
            ConnectionOpen(kon);
            dabdata = new SqlDataAdapter("select * from App_Status where appl_reg_no='" + p + "'", cn);
            dabdata.Fill(ds, "benfdetials");
            return ds.Tables["benfdetials"];
        }
        public string getmandal(string p, string kon)
        {
            ConnectionOpen(kon);
            dabdata = new SqlDataAdapter("select mandal_name from mandal_master where mandal_code='" + p + "'", cn);
            dabdata.Fill(ds, "benmand");
            return ds.Tables["benmand"].Rows[0]["mandal_name"].ToString(); ;
        }

        public string getpanchayat(string p, string kon)
        {
            ConnectionOpen(kon);
            dabdata = new SqlDataAdapter("select panchayat_name from panchayat_master where panchayat_code='" + p + "'", cn);
            dabdata.Fill(ds, "benpan");
            return ds.Tables["benpan"].Rows[0]["panchayat_name"].ToString(); ;
        }


        public DataTable getackdata(string regno, string kon)
        {
            ConnectionOpen(kon);
            dabdata = new SqlDataAdapter("select appl_reg_no,applicant_name,swdh_name,relation_applicant,h_no,street_location,pin_code,mobile_no,crop_item_code,std_code,appl_type,category_code,components_group1,components_group2,components_group3,component_code,sub_component_code,landtype_code,land_area,caste_code,unit_code from npb_beneficiary_master where appl_reg_no='" + regno + "'", cn);
            dabdata.Fill(ds, "benackdet");
            return ds.Tables["benackdet"];
        }

        public string getcategory(string catecd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select category_name from category_master where category_code='" + catecd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public string getlandtype(string ltypecd, string kon)
        {
            ConnectionOpen(kon);

            string name = "";
            cmd = new SqlCommand("select landtype_name from landtype_master where landtype_code='" + ltypecd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public string getcaste(string castcd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select caste_name from caste_master where caste_code='" + castcd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public string getsoil(string soilcd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select soiltype_name from soiltype_master where soiltype_code='" + soilcd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }
        public string getsoi(string soccd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select source_name from source_irrigation_master where source_code='" + soccd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public string gesubcomp(string comptypecd, string compcd, string subcompcd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select sub_component_name from sub_component_master where component_type_code='" + comptypecd + "' and component_code='" + compcd + "'and sub_component_code='" + subcompcd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }
        public string gesubcomp(string compcd, string subcompcd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select sub_component_name from sub_component_master where component_code='" + compcd + "'and sub_component_code='" + subcompcd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public string getcomponet(string comptypecd, string compcd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select component_name from component_master where component_code='" + compcd + "'and component_type_code='" + comptypecd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public string getcomponet(string compcd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select component_name from component_master where component_code='" + compcd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public string getcrop(string comptypecd, string compcd, string subcompcd, string cropcd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select crop_item_name from crop_item_master where component_type_code='" + comptypecd + "' and component_code='" + compcd + "' and sub_component_code='" + subcompcd + "' and crop_item_code='" + cropcd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public string getcrop(string compcd, string subcompcd, string cropcd, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select crop_item_name from crop_item_master where component_code='" + compcd + "' and sub_component_code='" + subcompcd + "' and crop_item_code='" + cropcd + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        public void updatebendetails(string appno, string kon)
        {
            ConnectionOpen(kon);
            DataRow[] re;
            re = ds.Tables["Bendetails"].Select("appl_reg_no='" + appno + "'");
            rec = assign(re[0]);
            dabadd.Update(ds, "Bendetails");

        }

        private DataRow assign(DataRow mrec)
        {
            mrec["applicant_fname"] = Bfname;
            //  rec["applicant_lname"] = Blname;
            //  rec["gender"] = Gender;
            mrec["fathers_name"] = Fname;


            mrec["applicant_age"] = Age;

            mrec["unit"] = Unit;

            mrec["std_code"] = Stdcode;
            mrec["phone_resi"] = Ph;
            // mrec["pin_code"] = Pin;
            mrec["mobile_no"] = Mobile;
            mrec["fax_no"] = Fax;
            mrec["pan_no"] = Pan;
            mrec["email_id"] = Email;
            mrec["sy_no"] = Syno;

            //   rec["bank_code"] = Bank;
            //   rec["branch_code"] = Branch;
            mrec["account_no"] = Acno;
            return mrec;
        }

        public DataTable getbencodes(string stcd, string distcd, string kon)
        {
            ConnectionOpen(kon);
            da = new SqlDataAdapter("select appl_reg_no from npb_beneficiary_master where state_code='" + stcd + "' and district_code='" + distcd + "' order by appl_reg_no", cn);
            da.Fill(ds, "bencode");
            return ds.Tables["bencode"];

        }

        public DataTable getackpbdata(string regno, string kon)
        {
            ConnectionOpen(kon);
            DataSet ds1 = new DataSet();
            dabdata = new SqlDataAdapter("select appl_reg_no,applicant_name,swdh_name,relation_applicant,h_no,street_location,pin_code,mobile_no,std_code,appl_type,category_code,Project_code,land_area,caste_code,unit_code from pb_beneficiary_master where appl_reg_no='" + regno + "'", cn);
            dabdata.Fill(ds, "benackpbdet");
            return ds.Tables["benackpbdet"];

        }

        public string getpbcomponet(string compcd, string kon)
        {
            ConnectionOpen(kon);
            DataSet dss = new DataSet();
            da = new SqlDataAdapter("select pbcomponent_name from pbcomponent_master where pbcomponent_code='" + compcd + "' order by pbcomponent_code", cn);
            da.Fill(dss, "pbencode");
            return dss.Tables["pbencode"].Rows[0]["pbcomponent_name"].ToString();
        }


        public string getdistrictcd(string distcd, string kon)
        {
            ConnectionOpen(kon);
            DataSet dss = new DataSet();
            da = new SqlDataAdapter("select district_name from district_master where district_code='" + distcd + "'", cn);
            da.Fill(dss, "distcd");
            return dss.Tables["distcd"].Rows[0]["district_name"].ToString();
        }

        public DataTable getpbcomponetcode(string compcd, string kon)
        {
            ConnectionOpen(kon);
            da = new SqlDataAdapter("select * from pbcomponent_master where pbcomponent_name='" + compcd + "'", cn);
            da.Fill(ds, "pbencode");
            return ds.Tables["pbencode"];
        }


        public string getpbfundcode(string fundcd, string kon)
        {
            ConnectionOpen(kon);
            da = new SqlDataAdapter("select Funding_Agency_code from Funding_Agencies_master where Funding_Agency_name='" + fundcd + "'", cn);
            da.Fill(ds, "pbencode");
            return ds.Tables["pbencode"].Rows[0]["Funding_Agency_code"].ToString();
        }

        public string getpbbankcode(string bankcd, string stacd, string distcd, string kon)
        {
            ConnectionOpen(kon);
            da = new SqlDataAdapter("select bank_name from bank_master where bank_code='" + bankcd + "' and state_code='" + stacd + "' ", cn);
            da.Fill(ds, "pbencode");
            return ds.Tables["pbencode"].Rows[0]["bank_name"].ToString();
        }


        public DataTable getbendata(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select * from " + tabname + " where appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benfdetial");
                return ds.Tables["benfdetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        //Replace Function - 12th Oct., 2021

        public DataTable getbenidata(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select appl_reg_no,mandal_code,land_area_own,applicant_name,relation_applicant,swdh_name,h_no,street_location,pin_code,mobile_no,std_code,bank_code,branch_code,branch_ECS_code,account_no,phone_resi,Aadhaar_no from " + tabname + " where appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benidetial");
                return ds.Tables["benidetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        //public DataTable getbenidata(string regno, string tabname, string kon)
        //{
        //    ConnectionOpen(kon);
        //    try
        //    {
        //        dabdata = new SqlDataAdapter("select appl_reg_no,mandal_code,land_area_own,applicant_name,relation_applicant,swdh_name,h_no,street_location,pin_code,mobile_no,std_code,bank_code,branch_code,branch_ECS_code,account_no,phone_resi from " + tabname + " where appl_reg_no='" + regno + "'", cn);
        //        dabdata.Fill(ds, "benidetial");
        //        return ds.Tables["benidetial"];
        //    }
        //    catch (Exception)
        //    {
        //        return ds.Tables["failed"];
        //    }
        //}

        public DataTable getbenidataSch(string regno, string ctcode, string ccode, string scode, string cicode, string year, string tname, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select appl_reg_no,land_area,dept_code,scheme_code,component_type_code,component_code,sub_component_code,crop_item_code,survey_no from " + tname + " where appl_reg_no='" + regno + "' and year_code='" + year + "'and component_type_code='" + ctcode + "'and component_type_code='" + ctcode + "'and sub_component_code='" + scode + "'and crop_item_code='" + cicode + "' ", cn);
                dabdata.Fill(ds, "benscheme");
                return ds.Tables["benscheme"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public DataTable getackdata(string rno, string tablename, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select * from " + tablename + " where appl_reg_no='" + rno + "'", cn);
                dabdata.Fill(ds, "benack");
                return ds.Tables["benack"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }
        public DataTable getackdataws(string rno, string tablename, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select appl_reg_no,crop_item_code,component_code,sub_component_code,component_type_code,land_area_sanctioned from " + tablename + " where appl_reg_no='" + rno + "'", cn);
                dabdata.Fill(ds, "benack1");
                return ds.Tables["benack1"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }
        public DataTable getackpbdata(string regno, string tablename, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                DataSet ds1 = new DataSet();
                dabdata = new SqlDataAdapter("select appl_reg_no,applicant_name,swdh_name,relation_applicant,h_no,street_location,pin_code,mobile_no,std_code,appl_type,category_code,land_area,caste_code,unit_code,component_code,photo_id from " + tablename + " where appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benackpbdet");
                return ds.Tables["benackpbdet"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public DataTable getbendatafarmer(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select * from " + tabname + " where appl_reg_no='" + regno + "' and adh_approval is null", cn);
                dabdata.Fill(ds, "benfdetial");
                return ds.Tables["benfdetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }


        public DataTable getbendatamandalwise(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select * from " + tabname + " where appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benfdetial");
                return ds.Tables["benfdetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public DataTable getfarackdata(string rno, string tablename, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select appl_reg_no,applicant_name,gender,photo,swdh_name,h_no,street_location,category_code,pin_code,mobile_no,phone_resi,Date,std_code,appl_type,caste_code,land_area1,land_area2,land_area3,survey_no1,survey_no2,survey_no3,photo,irrigation_source_code1,irrigation_source_code2,irrigation_source_code3,gender,email_id,land_type1,land_type2,land_type3,soiltype_code1,soiltype_code2,soiltype_code3 from " + tablename + " where appl_reg_no='" + rno + "'", cn);
                dabdata.Fill(ds, "benack");
                return ds.Tables["benack"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public DataTable getfarackdataws(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            //dabdata = new SqlDataAdapter("select appl_reg_no,applicant_name,gender,photo,swdh_name,h_no,street_location,category_code,pin_code,mobile_no,std_code,appl_type,caste_code,land_area,survey_no1,survey_no2,survey_no3,photo,irrigation_source_code,gender from UIHis_farmer_reg where appl_reg_no='" + regno + "'", cn);
            dabdata = new SqlDataAdapter("select * from UIHis_farmer_reg where appl_reg_no='" + regno + "'", cn);
            dabdata.Fill(ds, "benackdet");
            return ds.Tables["benackdet"];
        }

        public DataTable nomenclature(string fcode, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select * from FormNomenclature where FormL_id='" + fcode + "'", cn);
                dabdata.Fill(ds, "nom");
                return ds.Tables["nom"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }
        public DataTable getpbcomponetcode(string cropname, string comptype, string compcd, string subcode, string cropcode, string kon)
        {
            ConnectionOpen(kon);
            da = new SqlDataAdapter("select * from pbcomponent_master where pbcomponent_name='" + cropname + "' and" +
                " component_Type_code='" + comptype + "' and component_code='" + compcd + "' and Sub_component_code='" + subcode + "' and crop_item_code='" + cropcode + "'", cn);
            //   da = new SqlDataAdapter("select * from pbcomponent_master where pbcomponent_name ='" + compcd + "' and Sub_component_code='" + subcode + "' and crop_item_code='" + cropcode + "'", cn);
            da.Fill(ds, "pbencode");
            return ds.Tables["pbencode"];
        }
        public DataTable get_pbcomponetcode(string pbcomponent_code, string comptype, string compcd, string subcode, string cropcode, string kon)
        {
            ConnectionOpen(kon);
            da = new SqlDataAdapter("select * from pbcomponent_master where pbcomponent_code='" + pbcomponent_code + "' and" +
                " component_Type_code='" + comptype + "' and component_code='" + compcd + "' and Sub_component_code='" + subcode + "' and crop_item_code='" + cropcode + "'", cn);
            //   da = new SqlDataAdapter("select * from pbcomponent_master where pbcomponent_name ='" + compcd + "' and Sub_component_code='" + subcode + "' and crop_item_code='" + cropcode + "'", cn);
            da.Fill(ds, "pbencode");
            return ds.Tables["pbencode"];
        }
        public DataTable getackpbdatanew(string regno, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                DataSet ds1 = new DataSet();
                dabdata = new SqlDataAdapter("select appl_reg_no,applicant_name,swdh_name,relation_applicant,h_no,street_location,pin_code,mobile_no,std_code,appl_type,category_code,land_area,caste_code,unit_code,component_code ,pb_componetcode from UIHis_bm_pb where appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benackpbdet");
                return ds.Tables["benackpbdet"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public async Task<byte[]> GetFarmerIdImageAsync(string regno, string kon)
        {
            string tabname = getImgPathtablename(regno);
            ConnectionOpen(kon);
            string query = "SELECT photo, photo_type FROM " + tabname + " WHERE appl_reg_no = @ImageID";

            string contentType = "";

            using (SqlCommand cmd = new SqlCommand(query, cn))
            {
                cmd.Parameters.AddWithValue("@ImageID", regno);

                try
                {
                    await cn.OpenAsync();
                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            contentType = reader["photo_type"].ToString();
                            return (byte[])reader["photo"];
                        }
                        else
                        {
                            throw new Exception("Image not found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the exception as needed
                    throw new Exception("Error retrieving image", ex);
                }
            }
        }

        private string getImgPathtablename(string regno)
        {

            string stname, year, yearcd, statecd, distcd;


            yearcd = regno.Substring(1, 2).ToString();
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

            //   year1 = yearcd.Substring(2, 2);
            //   year2 = yearcd.Substring(7, 2);
            year = Convert.ToString(yr1) + Convert.ToString(yr2);

            return stname + "_bm" + year + "_npb_photos";
        }
        public DataTable getackpbdatastg(string regno, string tablename, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                DataSet ds1 = new DataSet();
                dabdata = new SqlDataAdapter("select appl_reg_no from " + tablename + " where appl_reg_no='" + regno + "' and AdhtoEd='y'", cn);
                dabdata.Fill(ds, "benackpbdetstg");
                return ds.Tables["benackpbdetstg"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        //New - 04/10/2019 - UIHis Farmer-ID Card

        public DataTable getackdatawsid(string rno, string tablename, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select appl_reg_no,crop_item_code,component_code,sub_component_code,component_type_code,land_area_sanctioned from " + tablename + " where appl_reg_no='" + rno + "' and adh_work_approve='y'", cn);
                dabdata.Fill(ds, "benack1");
                return ds.Tables["benack1"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        // Upload Docs Function - SHM, Haryana - 20-June-2022

        //public DataTable getbenidatasch(string regno, string tabname, string tabsch, string kon)
        //{
        //    ConnectionOpen(kon);
        //    try
        //    {
        //        dabdata = new SqlDataAdapter("select ben.appl_reg_no,ben.mandal_code,ben.land_area_own,ben.applicant_name,ben.relation_applicant,ben.Uniqueid1,ben.Uniqueid2,component_type_code,component_code,sub_component_code from " + tabname + " as ben Inner Join " + tabsch + " as sch on sch.appl_reg_no=ben.appl_reg_no where ben.appl_reg_no='" + regno + "'", cn);
        //        dabdata.Fill(ds, "benidetial");
        //        return ds.Tables["benidetial"];
        //    }
        //    catch (Exception)
        //    {
        //        return ds.Tables["failed"];
        //    }
        //}

        ////new - SCSP & HDI Schemes Upload Docs - 20-June-2022

        //public DataTable getbenidatasch(string regno, string tabname, string kon)
        //{
        //    ConnectionOpen(kon);
        //    try
        //    {
        //        dabdata = new SqlDataAdapter("select ben.appl_reg_no,ben.mandal_code,ben.land_area_own,ben.applicant_name,ben.relation_applicant,ben.Uniqueid1,ben.Uniqueid2,'00' as component_type_code,'00' as component_code,'00' as sub_component_code from " + tabname + " as ben where ben.appl_reg_no='" + regno + "'", cn);
        //        dabdata.Fill(ds, "benidetial");
        //        return ds.Tables["benidetial"];
        //    }
        //    catch (Exception)
        //    {
        //        return ds.Tables["failed"];
        //    }
        //}

        //Replace - 27-June-2022

        public DataTable getbenidatasch(string regno, string tabname, string tabsch, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select ben.appl_reg_no,ben.mandal_code,ben.land_area_own,ben.applicant_name,ben.relation_applicant,ben.Uniqueid1,ben.Uniqueid2,component_type_code,component_code,sub_component_code,sch.survey_no from " + tabname + " as ben Inner Join " + tabsch + " as sch on sch.appl_reg_no=ben.appl_reg_no where ben.appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benidetial");
                return ds.Tables["benidetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public DataTable getbenidatasch(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select ben.appl_reg_no,ben.mandal_code,ben.land_area_own,ben.applicant_name,ben.relation_applicant,ben.Uniqueid1,ben.Uniqueid2,'00' as component_type_code,'00' as component_code,'00' as sub_component_code,ben.survey_no from " + tabname + " as ben where ben.appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benidetial");
                return ds.Tables["benidetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public DataTable getackdatacomp(string rno, string tablename, string year, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select distinct appl_reg_no,(sch.component_type_code+sch.component_code+sch.sub_component_code+sch.crop_item_code+ISNULL(sch.counsel_status_blk,'N')) as comp,(s.scheme_name+'-'+c.component_name+'-'+c.crop_item_name) as compn,land_area from " + tablename + " as sch Inner Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code='" + year + "' Inner Join scheme_master as s on s.scheme_code=c.scheme_code  where appl_reg_no='" + rno + "'", cn);
                dabdata.Fill(ds, "benack1");
                return ds.Tables["benack1"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public DataTable getackdatacompsig(string rno, string tablename, string year,string comp, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select distinct appl_reg_no,(sch.component_type_code+sch.component_code+sch.sub_component_code+sch.crop_item_code+ISNULL(sch.counsel_status_blk,'N')) as comp,(s.scheme_name+'-'+c.component_name+'-'+c.crop_item_name) as compn,land_area from " + tablename + " as sch Inner Join components as c on c.component_type_code=sch.component_type_code and c.component_code=sch.component_code and c.sub_component_code=sch.sub_component_code and c.crop_item_code=sch.crop_item_code and c.year_code='" + year + "' Inner Join scheme_master as s on s.scheme_code=c.scheme_code  where appl_reg_no='" + rno + "' and (sch.component_type_code+sch.component_code+sch.sub_component_code+sch.crop_item_code)='"+comp+"'", cn);
                dabdata.Fill(ds, "benack1");
                return ds.Tables["benack1"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        //new Functions - 14-July-2022

        public DataTable getbenidataschbee(string regno, string tabname, string tabsch, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select ben.appl_reg_no,ben.aadhaar_no,ben.mandal_code,ben.land_area_own,ben.applicant_name,ben.relation_applicant,ben.Uniqueid1,ben.Uniqueid2,component_type_code,component_code,sub_component_code,sch.survey_no from " + tabname + " as ben Inner Join " + tabsch + " as sch on sch.appl_reg_no=ben.appl_reg_no where ben.appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benidetial");
                return ds.Tables["benidetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        public DataTable getbenidataschbee(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select ben.appl_reg_no,ben.aadhaar_no,ben.mandal_code,ben.land_area_own,ben.applicant_name,ben.relation_applicant,ben.Uniqueid1,ben.Uniqueid2,'00' as component_type_code,'00' as component_code,'00' as sub_component_code,ben.survey_no from " + tabname + " as ben where ben.appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benidetial");
                return ds.Tables["benidetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        //New Function for SMS - 03-Aug-2022

        public DataTable getbenidata_sms(string regno, string tabname, string kon)
        {
            ConnectionOpen(kon);
            try
            {
                dabdata = new SqlDataAdapter("select ben.appl_reg_no,ben.mandal_code,ben.land_area_own,ben.applicant_name,ben.mobile_no from " + tabname + " as ben where ben.appl_reg_no='" + regno + "'", cn);
                dabdata.Fill(ds, "benidetial");
                return ds.Tables["benidetial"];
            }
            catch (Exception)
            {
                return ds.Tables["failed"];
            }
        }

        // New - 07-Sept. - 2022

        public string getunit(string comptypecd, string compcd, string subcompcd, string cropcd, string year, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select unit_code from subsidy_master_ap10 where component_type_code='" + comptypecd + "' and component_code='" + compcd + "' and sub_component_code='" + subcompcd + "' and crop_item_code='" + cropcd + "' and year_code='" + year + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
        }

        //Add new function - 18-Nov-2022

        public string getmegid(string rno, string tablename, string kon)
        {
            ConnectionOpen(kon);
            string name = "";
            cmd = new SqlCommand("select uniqueid2 from " + tablename + " where appl_reg_no='" + rno + "'", cn);
            cn.Open();
            dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                name = dr[0].ToString();
            }
            cn.Close();
            return name;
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
                        case 0: cn = new SqlConnection(_configuration.GetConnectionString("uih0")); break;
                        case 1: cn = new SqlConnection(_configuration.GetConnectionString("uih1")); break;
                        case 2: cn = new SqlConnection(_configuration.GetConnectionString("uih2")); break;
                        case 3: cn = new SqlConnection(_configuration.GetConnectionString("uih3")); break;
                        case 4: cn = new SqlConnection(_configuration.GetConnectionString("uih4")); break;
                        case 5: cn = new SqlConnection(_configuration.GetConnectionString("uih5")); break;
                        case 6: cn = new SqlConnection(_configuration.GetConnectionString("uih6")); break;
                        case 7: cn = new SqlConnection(_configuration.GetConnectionString("uih7")); break;
                        case 8: cn = new SqlConnection(_configuration.GetConnectionString("uih8")); break;
                        case 9: cn = new SqlConnection(_configuration.GetConnectionString("uih9")); break;
                        case 10: cn = new SqlConnection(_configuration.GetConnectionString("uih10")); break;
                        case 11: cn = new SqlConnection(_configuration.GetConnectionString("uih11")); break;
                        case 12: cn = new SqlConnection(_configuration.GetConnectionString("uih12")); break;
                        case 13: cn = new SqlConnection(_configuration.GetConnectionString("uih13")); break;
                        case 14: cn = new SqlConnection(_configuration.GetConnectionString("uih14")); break;
                        case 15: cn = new SqlConnection(_configuration.GetConnectionString("uih15")); break;
                        case 16: cn = new SqlConnection(_configuration.GetConnectionString("uih16")); break;
                        case 17: cn = new SqlConnection(_configuration.GetConnectionString("uih17")); break;
                        case 18: cn = new SqlConnection(_configuration.GetConnectionString("uih18")); break;
                        case 19: cn = new SqlConnection(_configuration.GetConnectionString("uih19")); break;
                        case 20: cn = new SqlConnection(_configuration.GetConnectionString("uih20")); break;
                        case 21: cn = new SqlConnection(_configuration.GetConnectionString("uih21")); break;
                        case 22: cn = new SqlConnection(_configuration.GetConnectionString("uih22")); break;
                        case 23: cn = new SqlConnection(_configuration.GetConnectionString("uih23")); break;
                        case 24: cn = new SqlConnection(_configuration.GetConnectionString("uih24")); break;
                        case 25: cn = new SqlConnection(_configuration.GetConnectionString("uih25")); break;
                        case 26: cn = new SqlConnection(_configuration.GetConnectionString("uih26")); break;
                        case 27: cn = new SqlConnection(_configuration.GetConnectionString("uih27")); break;
                        case 28: cn = new SqlConnection(_configuration.GetConnectionString("uih28")); break;
                        case 29: cn = new SqlConnection(_configuration.GetConnectionString("uih29")); break;
                        case 30: cn = new SqlConnection(_configuration.GetConnectionString("uih30")); break;
                        case 31: cn = new SqlConnection(_configuration.GetConnectionString("uih31")); break;
                        case 32: cn = new SqlConnection(_configuration.GetConnectionString("uih32")); break;
                        case 33: cn = new SqlConnection(_configuration.GetConnectionString("uih33")); break;
                        case 34: cn = new SqlConnection(_configuration.GetConnectionString("uih34")); break;
                        case 35: cn = new SqlConnection(_configuration.GetConnectionString("uih35")); break;
                        case 36: cn = new SqlConnection(_configuration.GetConnectionString("uih36")); break;
                        case 37: cn = new SqlConnection(_configuration.GetConnectionString("uih37")); break;
                        case 38: cn = new SqlConnection(_configuration.GetConnectionString("uih38")); break;
                        case 39: cn = new SqlConnection(_configuration.GetConnectionString("uih39")); break;
                        case 40: cn = new SqlConnection(_configuration.GetConnectionString("uih40")); break;
                        case 41: cn = new SqlConnection(_configuration.GetConnectionString("uih41")); break;
                        case 42: cn = new SqlConnection(_configuration.GetConnectionString("uih42")); break;
                        case 43: cn = new SqlConnection(_configuration.GetConnectionString("uih43")); break;
                    }
                }
                else
                {
                    int r = Convert.ToInt32(p);
                    switch (r)
                    {
                        case 0: cn = new SqlConnection(_configuration.GetConnectionString("olduih0")); break;
                        case 1: cn = new SqlConnection(_configuration.GetConnectionString("olduih1")); break;
                        case 2: cn = new SqlConnection(_configuration.GetConnectionString("olduih2")); break;
                        case 3: cn = new SqlConnection(_configuration.GetConnectionString("olduih3")); break;
                        case 4: cn = new SqlConnection(_configuration.GetConnectionString("olduih4")); break;
                        case 5: cn = new SqlConnection(_configuration.GetConnectionString("olduih5")); break;
                        case 6: cn = new SqlConnection(_configuration.GetConnectionString("olduih6")); break;
                        case 7: cn = new SqlConnection(_configuration.GetConnectionString("olduih7")); break;
                        case 8: cn = new SqlConnection(_configuration.GetConnectionString("olduih8")); break;
                        case 9: cn = new SqlConnection(_configuration.GetConnectionString("olduih9")); break;
                        case 10: cn = new SqlConnection(_configuration.GetConnectionString("olduih10")); break;
                        case 11: cn = new SqlConnection(_configuration.GetConnectionString("olduih11")); break;
                        case 12: cn = new SqlConnection(_configuration.GetConnectionString("olduih12")); break;
                        case 13: cn = new SqlConnection(_configuration.GetConnectionString("olduih13")); break;
                        case 14: cn = new SqlConnection(_configuration.GetConnectionString("olduih14")); break;
                        case 15: cn = new SqlConnection(_configuration.GetConnectionString("olduih15")); break;
                        case 16: cn = new SqlConnection(_configuration.GetConnectionString("olduih16")); break;
                        case 17: cn = new SqlConnection(_configuration.GetConnectionString("olduih17")); break;
                        case 18: cn = new SqlConnection(_configuration.GetConnectionString("olduih18")); break;
                        case 19: cn = new SqlConnection(_configuration.GetConnectionString("olduih19")); break;
                        case 20: cn = new SqlConnection(_configuration.GetConnectionString("olduih20")); break;
                        case 21: cn = new SqlConnection(_configuration.GetConnectionString("olduih21")); break;
                        case 22: cn = new SqlConnection(_configuration.GetConnectionString("olduih22")); break;
                        case 23: cn = new SqlConnection(_configuration.GetConnectionString("olduih23")); break;
                        case 24: cn = new SqlConnection(_configuration.GetConnectionString("olduih24")); break;
                        case 25: cn = new SqlConnection(_configuration.GetConnectionString("olduih25")); break;
                        case 26: cn = new SqlConnection(_configuration.GetConnectionString("olduih26")); break;
                        case 27: cn = new SqlConnection(_configuration.GetConnectionString("olduih27")); break;
                        case 28: cn = new SqlConnection(_configuration.GetConnectionString("olduih28")); break;
                        case 29: cn = new SqlConnection(_configuration.GetConnectionString("olduih29")); break;
                        case 30: cn = new SqlConnection(_configuration.GetConnectionString("olduih30")); break;
                        case 31: cn = new SqlConnection(_configuration.GetConnectionString("olduih31")); break;
                        case 32: cn = new SqlConnection(_configuration.GetConnectionString("olduih32")); break;
                        case 33: cn = new SqlConnection(_configuration.GetConnectionString("olduih33")); break;
                        case 34: cn = new SqlConnection(_configuration.GetConnectionString("olduih34")); break;
                        case 35: cn = new SqlConnection(_configuration.GetConnectionString("olduih35")); break;
                        case 36: cn = new SqlConnection(_configuration.GetConnectionString("olduih36")); break;
                        case 37: cn = new SqlConnection(_configuration.GetConnectionString("olduih37")); break;
                        case 38: cn = new SqlConnection(_configuration.GetConnectionString("olduih38")); break;
                        case 39: cn = new SqlConnection(_configuration.GetConnectionString("olduih39")); break;
                        case 40: cn = new SqlConnection(_configuration.GetConnectionString("olduih40")); break;
                        case 41: cn = new SqlConnection(_configuration.GetConnectionString("olduih41")); break;
                        case 42: cn = new SqlConnection(_configuration.GetConnectionString("olduih42")); break;
                        case 43: cn = new SqlConnection(_configuration.GetConnectionString("olduih43")); break;
                    }
                }
            }
            catch (SqlException)
            {

            }
        }
        //private void ConnectionOpen(string p)
        //{

        //    //using var cn = new SqlConnection("Data Source=.; Initial Catalog=PmksyOrissa;Integrated Security=True;Trusted_Connection=True;");
        //    try
        //    {
        //        int r = Convert.ToInt32(p);
        //        switch (r)
        //        {
        //            case 0: cn = new SqlConnection(_configuration.GetConnectionString("uih0")); break;
        //            case 1: cn = new SqlConnection(_configuration.GetConnectionString("uih1")); break;
        //            case 2: cn = new SqlConnection(_configuration.GetConnectionString("uih2")); break;
        //            case 3: cn = new SqlConnection(_configuration.GetConnectionString("uih3")); break;
        //            case 4: cn = new SqlConnection(_configuration.GetConnectionString("uih4")); break;
        //            case 5: cn = new SqlConnection(_configuration.GetConnectionString("uih5")); break;
        //            case 6: cn = new SqlConnection(_configuration.GetConnectionString("uih6")); break;
        //            case 7: cn = new SqlConnection(_configuration.GetConnectionString("uih7")); break;
        //            case 8: cn = new SqlConnection(_configuration.GetConnectionString("uih8")); break;
        //            case 9: cn = new SqlConnection(_configuration.GetConnectionString("uih9")); break;
        //            case 10: cn = new SqlConnection(_configuration.GetConnectionString("uih10")); break;
        //            case 11: cn = new SqlConnection(_configuration.GetConnectionString("uih11")); break;
        //            case 12: cn = new SqlConnection(_configuration.GetConnectionString("uih12")); break;
        //            case 13: cn = new SqlConnection(_configuration.GetConnectionString("uih13")); break;
        //            case 14: cn = new SqlConnection(_configuration.GetConnectionString("uih14")); break;
        //            case 15: cn = new SqlConnection(_configuration.GetConnectionString("uih15")); break;
        //            case 16: cn = new SqlConnection(_configuration.GetConnectionString("uih16")); break;
        //            case 17: cn = new SqlConnection(_configuration.GetConnectionString("uih17")); break;
        //            case 18: cn = new SqlConnection(_configuration.GetConnectionString("uih18")); break;
        //            case 19: cn = new SqlConnection(_configuration.GetConnectionString("uih19")); break;
        //            case 20: cn = new SqlConnection(_configuration.GetConnectionString("uih20")); break;
        //            case 21: cn = new SqlConnection(_configuration.GetConnectionString("uih21")); break;
        //            case 22: cn = new SqlConnection(_configuration.GetConnectionString("uih22")); break;
        //            case 23: cn = new SqlConnection(_configuration.GetConnectionString("uih23")); break;
        //            case 24: cn = new SqlConnection(_configuration.GetConnectionString("uih24")); break;
        //            case 25: cn = new SqlConnection(_configuration.GetConnectionString("uih25")); break;
        //            case 26: cn = new SqlConnection(_configuration.GetConnectionString("uih26")); break;
        //            case 27: cn = new SqlConnection(_configuration.GetConnectionString("uih27")); break;
        //            case 28: cn = new SqlConnection(_configuration.GetConnectionString("uih28")); break;
        //            case 29: cn = new SqlConnection(_configuration.GetConnectionString("uih29")); break;
        //            case 30: cn = new SqlConnection(_configuration.GetConnectionString("uih30")); break;
        //            case 31: cn = new SqlConnection(_configuration.GetConnectionString("uih31")); break;
        //            case 32: cn = new SqlConnection(_configuration.GetConnectionString("uih32")); break;
        //            case 33: cn = new SqlConnection(_configuration.GetConnectionString("uih33")); break;
        //            case 34: cn = new SqlConnection(_configuration.GetConnectionString("uih34")); break;
        //            case 35: cn = new SqlConnection(_configuration.GetConnectionString("uih35")); break;
        //            case 36: cn = new SqlConnection(_configuration.GetConnectionString("uih36")); break;
        //            case 37: cn = new SqlConnection(_configuration.GetConnectionString("uih37")); break;
        //            case 38: cn = new SqlConnection(_configuration.GetConnectionString("uih38")); break;
        //            case 39: cn = new SqlConnection(_configuration.GetConnectionString("uih39")); break;
        //            case 40: cn = new SqlConnection(_configuration.GetConnectionString("uih40")); break;
        //            case 41: cn = new SqlConnection(_configuration.GetConnectionString("uih41")); break;
        //            case 42: cn = new SqlConnection(_configuration.GetConnectionString("uih42")); break;
        //            case 43: cn = new SqlConnection(_configuration.GetConnectionString("uih43")); break;
        //        }
        //    }
        //    catch (SqlException)
        //    {

        //    }
        //}
    }
}
