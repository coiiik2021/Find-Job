using DoAn.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn.Controller
{

    
    public class DBCompany
    {
        SqlConnection conn = new SqlConnection(Properties.Settings.Default.conStr);

        
        public bool CheckFavouriteCV(string username, int id)
        {
            
            string str = string.Format("select * from CVFavourite where CVID = {0} and usernameCompany = '{1}'", id, username);
            return checkReader(str);
        }

        public bool addFavouriteCV(string username, int id)
        {
            string str = string.Format("insert into CVFavourite values({0}, '{1}')", id, username);
            return QueryString(str);
        }
        public bool chargeInforCompany(Company com, informationCompany infor)
        {
            string sqlCom = string.Format("UPDATE Company SET nameCompany = '{0}', address ='{1}', sdt = '{2}', email = '{3}' where username = '{4}'", com.nameCompany, com.address, com.sdt, com.email, com.username);
            string sqlInfor = null;

            if (QueryString(sqlCom))
            {
                sqlInfor  = string.Format("UPDATE informationCompany SET name_President = '{0}', Brief_Description = '{1}', Tax_Identification_Number = '{2}' where username = '{3}'", infor.namePresident, infor.briefDescription, infor.taxIdentificationNumber, com.username);
            }
            return QueryString(sqlInfor);
        }

        public List<Announce> fillAnnounceCompany(string username)
        {
            List<Announce> list = new List<Announce>();

            try
            {
                conn.Open();
                string sql = string.Format("select * from AnnounceCompany where username = '{0}'", username);
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    

                    list.Add(new Announce(reader.GetString(1), reader.GetString(2), reader.GetDateTime(3)));

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                conn.Close();
            }


            return list;
        }
        public bool checkAppointment(string username, string obj)
        {
            string str1 = string.Format("select * from Appointment where (Username = '{0}' and object = '{1}') ", username, obj);

            return QueryGetInt(str1) != -1 ? true : false;
        }
        public bool updateAppoinment(string username, string obj, DateTime date, string note)
        {
            string str = string.Format("update Appointment\r\nset AppointmentDate = '{0}', note = '{1}'\r\nwhere username = '{2}' and Object ='{3}'", date.ToString("yyyy-MM-dd"), note, username, obj);
            
            string str1 = string.Format("select * from Appointment where (Username = '{0}' or object = '{1}') and AppointmentDate = '{2}'", username, obj, date.ToString("yyyy-MM-dd"));
            if (QueryGetInt(str1) != -1) return false;
            return QueryString(str);

        }
        public bool addAppointment(string username, string obj, DateTime date, string note)
        {
            string str1 = string.Format("select * from Appointment where (Username = '{0}' or object = '{1}') and AppointmentDate = '{2}'", username, obj, date.ToString("yyyy-MM-dd"));
            if(QueryGetInt(str1) != -1) return false;
            
            string str = string.Format("INSERT INTO Appointment (Username, Object, AppointmentDate, Note)\r\nVALUES ('{0}', '{1}', '{2}', '{3}')", username, obj, date.ToString("yyyy-MM-dd"), note);
            string str2 = string.Format("insert into announceUV(username, title, content, dateAnnounce) values ('{0}', '{1}', '{2}', '{3}') ", obj, "Company " + findCompany(username).nameCompany + " send appoinment", note, DateTime.Now);
            return QueryString(str) && QueryString(str2);
        }
        public bool QueryString(string query)
        {
            try
            {

                // Ket noi
                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);

                if (cmd.ExecuteNonQuery() > 0)
                {
                    
                    conn.Close();
                    return true;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());


            }
            conn.Close();
            return false;
        }

        public int QueryGetInt(string query)
        {
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = query;
                SqlCommand cmd = new SqlCommand(sqlStr, conn);

                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    int a = r.GetInt32(0);
                    conn.Close();
                    
                    return a;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());


            }
            conn.Close();
            return -1;
        }

        public bool checkReader(string query)
        {
            try
            {

                // Ket noi
                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    conn.Close();
                    return true;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());


            }
            conn.Close();


            return false;
        }

        public bool sendApplyUV(string username, Company com, JobPositions job, DateTime deadline)
        {

            string sql;
            string sql1 = null;
            
            if (deadline.Day == new DateTime().Day)
            {
                sql = string.Format("insert into announceUV(username, title, content, dateAnnounce) values ('{0}', '{1}', '{2}', '{3}') ", username, com.nameCompany + " send invite work", "content " + com.nameCompany + " send work you requier", (DateTime.Now));
                return QueryString(sql);
            }
            else
            {
                sql = string.Format("insert into announceUV(username, title, content, dateAnnounce) values ('{0}', '{1}', '{2}', '{3}') ", username, com.nameCompany+  " send apply", "name JOB: " + job.PositionName + " deadline: " + deadline.ToString("yyyy-MM-dd"), (DateTime.Now));

                if (QueryString(sql))
                {
                    sql1 = string.Format("update Apply set submitCompany = 1 where username = '{0}' AND PositionID = {1}", username, job.PosittionID);

                }
            }
            
            return QueryString(sql1);

        }


        public bool deleteTK(string username)
        {
            string sqlStr = string.Format("delete from announceCompany where username = '{0}'", username);
            QueryString(sqlStr);
            string sql2 = string.Format("delete from Appointment where Username = '{0}' or Object = '{0}'", username);
            QueryString(sql2);
            while (true)
            {
                string sql1 = string.Format("select PositionID from JobPositions where username = '{0}'", username);
                int a = QueryGetInt(sql1);
                if (a == -1) break;
                if (!deleteJob(a))
                {
                    return false;
                }
            }
            string sql = string.Format("delete FROM company where username = '{0}'", username);
            return QueryString(sql);
        }

        public informationCompany fillInforCom(string username)
        {
            informationCompany infor = new informationCompany();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select * FROM informationCompany where username = '{0}'", username);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    infor = new informationCompany(reader.GetString(1), reader.GetString(2), reader.GetString(3));
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                conn.Close();
            }
            return infor;
        }

        public bool deleteJob(int id)
        {
            string sqlJobDS = string.Format("delete FROM JobDescriptions where PositionID = {0}", id);
            string sqlInfo = string.Format("delete FROM JobInfor where PositionID =  {0}", id);
            string sqlReq = string.Format("delete FROM JobRequirements where PositionID = {0}", id);
            string sqlApply = string.Format("delete FROM Apply where PositionID = {0}", id);
            string sqlJob = string.Format("delete FROM JobPositions where PositionID = {0}", id);
            string sqlFavouriteJob = string.Format("delete FROM JobFavourite where PositionId = {0}", id);
            QueryString(sqlApply);
            QueryString(sqlFavouriteJob);
            QueryString(sqlReq);
            QueryString(sqlJobDS);
            QueryString(sqlInfo);

            return QueryString(sqlJob);
            
        }

        public List<JobPositions> listJobOfCompany(string username)
        {
            List<JobPositions> res = new List<JobPositions>();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select * FROM JobPositions where username ='{0}'", username);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    JobPositions results = new JobPositions();
                    results.PosittionID = reader.GetInt32(0);
                    results.UserNameCompany = reader.GetString(1);
                    results.PositionName = reader.GetString(2);
                    results.Salary = reader.GetString(3);

                    res.Add(results);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                conn.Close();
            }
            return res;
        }

        
        public bool PostJob(JobPositions job, JobInfor jobInfor, JobDesORReq req, JobDesORReq des)
        {
            string sqlJob = string.Format("INSERT INTO JobPositions (username, PositionName, Salary, DatePostJob) VALUES ('{0}', '{1}', '{2}', '{3}')", job.UserNameCompany, job.PositionName, job.Salary, job.datePostJob);
            if (!QueryString(sqlJob))
            {
                return false;
            }
            int id = QueryGetInt(string.Format("Select * from JobPositions where username = '{0}' AND DatePostJob = '{1}'", job.UserNameCompany, job.datePostJob.ToString("yyyy-MM-dd")));
            
            string sqlJobInfor = string.Format("INSERT INTO JobInfor (Gender, number, Certificate, Address, experience, DateDeadline, PositionID) VALUES({0}, {1}, '{2}', '{3}', '{4}', '{5}', {6})", jobInfor.Gender ? 1 : 0, jobInfor.number, jobInfor.certificate, jobInfor.address, jobInfor.experience, jobInfor.Deadline.ToString("yyyy-MM-dd"), id);
            string sqlReq = string.Format("INSERT INTO JobRequirements (req1, req2, req3, PositionID) values('{0}', '{1}', '{2}', {3})", req.txt1, req.txt2, req.txt3, id);
            string sqlDes = string.Format("INSERT INTO JobDescriptions (des1, des2, des3, PositionID) values('{0}', '{1}', '{2}', {3})", des.txt1, des.txt2, des.txt3, id);

            return QueryString(sqlJobInfor) && QueryString(sqlReq) && QueryString(sqlDes);
            
        }
        public Company findCompany(string username)
        {
            Company com = new Company();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select * FROM Company where username = '{0}'", username);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    com = new Company(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetString(6));
                    
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                conn.Close();
            }
            return com;
        }

        

    }
}
