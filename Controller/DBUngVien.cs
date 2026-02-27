using DoAn.Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DoAn.Controller
{

    public class DBUngVien
    {

        
        SqlConnection conn = new SqlConnection(Properties.Settings.Default.conStr);
        public bool RemoveJobFavourite(string username, int id)
        {
            string str = string.Format("delete from JobFavourite where PositionID = {0} and usernameUV = '{1}'", id, username);
            return QueryString(str);
        }

        public bool chargeCandidateCV(CandidateCV cv)
        {
            string str = string.Format("UPDATE CandidateCV\r\nSET FullName = '{0}',\r\n    DateOfBirth = '{1}',\r\n    Gender = {2}, \r\n    Email = '{3}',\r\n    Phone = '{4}',\r\n    Address = '{5}',\r\n    Position = '{6}',\r\n    Salary = '{7}',\r\n    Education = '{8}',\r\n    Major = '{9}',\r\n    GraduationYear = '{10}',\r\n    WorkExperience = '{11}',\r\n    Skills = '{12}',\r\n    Certifications = '{13}'\r\nWHERE username = '{14}';\r\n", cv.FullName, cv.DateOfBirth.ToString(), cv.Gender ? 1 : 0, cv.Email, cv.Phone, cv.Address, cv.Position, cv.Salary, cv.Education, cv.Major, cv.GraduationYear.ToString(), cv.WorkExperience, cv.Skills, cv.Certifications, cv.Username);
            return QueryString(str);
        }



        public JobPositions findJobOfCompany(int id)
        {
            JobPositions results = new JobPositions();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select * FROM JobPositions where PositionId = {0}", id);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    results.PosittionID = reader.GetInt32(0);
                    results.UserNameCompany = reader.GetString(1);
                    results.PositionName = reader.GetString(2);
                    results.Salary = reader.GetString(3);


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
            return results;
        }

        public List<PostCV> fullCV(string username, bool isUV)
        {
            List<PostCV> list = new List<PostCV>();

            try
            {
                conn.Open();
                string sql;
                if (isUV)
                {
                    sql = string.Format("select * from PostCV where username = '{0}'", username);
                }
                else
                {
                    sql = "select * from PostCV";
                }
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    list.Add(new PostCV(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4)));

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

        public List<Announce> fillAnnounceUV(string username)
        {
            List<Announce> list = new List<Announce>();

            try
            {
                conn.Open();
                string sql = string.Format("select * from AnnounceUV where username = '{0}'", username);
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

        public bool postCV(string username, PostCV cv)
        {
            string str = string.Format("INSERT INTO PostCV (username, namePost, salary, Address)\r\nVALUES ('{0}', '{1}', '{2}', '{3}')", username, cv.NamePost, cv.Salary, cv.Address);
            return QueryString(str);

        }

        public bool checkApplySuccessOfNV(string username, int idPosititon)
        {

            bool check = false;
            try
            {
                conn.Open();
                string sql = string.Format("select * from Apply where PositionID = {0} AND username = '{1}'", idPosititon, username);
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {

                    check = reader.GetBoolean(3);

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

            return check;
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
        public List<UngVien> listUVApply(int id)
        {

            List<UngVien> res = new List<UngVien>();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select u.* from ungvien u join apply a on u.username = a.username where a.PositionID = {0}", id);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    

                    res.Add(new UngVien(reader.GetString(0), reader.GetString(3), reader.GetString(2), reader.GetString(1), reader.GetString(4)));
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

        public bool addJobFavourite(string username, int id)
        {
            if (checkReader(string.Format("select * from JobFavourite where usernameUV = '{0}' and PositionId = {1}", username, id))){
                return false;
            }
            string sql = string.Format("INSERT INTO JobFavourite(PositionID, usernameUV) values({0}, '{1}')", id, username);
            return QueryString(sql);
        }

        

        public bool createCandidate(CandidateCV cv)
        {
            MessageBox.Show(cv.Username);
            string sqlStr  =string.Format("INSERT INTO CandidateCV (username, FullName, DateOfBirth, Gender, Email, Phone, Address, Position, Salary, Education, Major, GraduationYear, WorkExperience, Skills, Certifications) VALUES ('{0}', '{1}', '{2}', {3}, '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}')", cv.Username, cv.FullName, cv.DateOfBirth, cv.Gender ? 1 : 0, cv.Email, cv.Phone, cv.Address, cv.Position, cv.Salary, cv.Education, cv.Major, cv.GraduationYear, cv.WorkExperience, cv.Skills, cv.Certifications);
            if (QueryString(sqlStr))
            {
                return true;
            }
            return false;
        }

        public bool applyJob(int id, string username)
        {

            JobPositions job = findJobOfCompany(id);

            /*informationUV uvInfor = fillInformation(username);*/
            ;
            string sqlStr = string.Format("INSERT INTO Apply(PositionID, username, submitCompany) values ({0}, '{1}', {2})", id, username, 0);
            string sql = null;
            if (QueryString(sqlStr))
            {
                sql = string.Format("insert into announceCompany(username, title, content, dateAnnounce) values ('{0}', '{1}', '{2}', '{3}')", job.UserNameCompany, "Apply Job: " + job.PositionName,"Ung Vien: " + "oke" + " apply job", DateTime.Now);
            }
            return QueryString(sql);
        }
        public bool checkJobFavourite(string username, int id)
        {
            
            string str = string.Format("select * from JobFavourite where usernameUV = '{0}' and PositionID = {1}", username, id);
            return checkReader(str);
        }
        public bool checkApply(int id, string username)
        {
            string sqlStr = string.Format("select * FROM apply where PositionID = {0} and username = '{1}'", id, username);
            return QueryGetInt(sqlStr) == -1 ? false : true;
           
        }

        public string findKey(string fullName)
        {
            string username = "";

            try
            {
                conn.Open();
                string sqlStr = string.Format("select username from CandidateCV where fullname = '{0}'", fullName);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    username = reader.GetString(0);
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
            return username;
        }

        public CandidateCV findCandidateUV(string username)
        {
            CandidateCV cv = new CandidateCV();
            try
            {
                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select * from candidateCV where username = '{0}'", username);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                 
                    string fullName = reader.GetString(2);
                    DateTime dateOfBirth = reader.GetDateTime(3);
                    bool gender = reader.GetBoolean(4);
                    string email = reader.GetString(5);
                    string phone = reader.GetString(6);
                    string address = reader.GetString(7);
                    string position = reader.GetString(8);
                    string salary = reader.GetString(9);
                    string education = reader.GetString(10);
                    string major = reader.GetString(11);
                    DateTime graduationYear = reader.GetDateTime(12);
                    string workExperience = reader.GetString(13);
                    string skills = reader.GetString(14);
                    string certifications = reader.GetString(15);

                    // Tạo đối tượng CandidateCV từ dữ liệu lấy về và thêm vào danh sách candidates
                    cv = new CandidateCV(username, fullName, dateOfBirth, gender, email, phone, address, position, salary, education, major, graduationYear, workExperience, skills, certifications);
                    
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

            return cv;

        }







        public List<JobPositions> fillJobFavourite(string username)
        {
            List<JobPositions> res = new List<JobPositions>();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select JP.* from JobPositions JP join JobFavourite JF ON JP.PositionID = JF.PositionID where JF.usernameUV = '{0}' ", username);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    JobPositions results = new JobPositions();
                    results.PosittionID = reader.GetInt32(0);
                    results.UserNameCompany = reader.GetString(1);
                    results.PositionName = reader.GetString(2);
                    results.Salary = reader.GetString(3 );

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
        public List<JobPositions> fillHistoryApply(string username)
        {
            List<JobPositions> res = new List<JobPositions>();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select h.*, J.username from HistoryApply h JOIN JobPositions J ON h.PositionID = J.PositionID where h.userNameUV ='{0}'", username);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    JobPositions results = new JobPositions();

                   

                    results.PosittionID = reader.GetInt32(1);
                    results.UserNameCompany = reader.GetString(5);
                    results.PositionName = reader.GetString(3);
                    results.Salary = reader.GetString(4);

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

        public UngVien findUngVien(string username)
        {
            UngVien uv = new UngVien();
            try
            {
                
                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select * FROM UngVien where username = '{0}'", username);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    uv = new UngVien(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4));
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
            return uv;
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
                MessageBox.Show(ex.ToString());
                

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
                if(r.Read())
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

        public bool DeleteTKUV(string username)
        {
            string sql1 = string.Format("DELETE FROM CandidateCV where username = '{0}'", username);
            QueryString(sql1);
         
            string sql = string.Format("delete FROM Apply where username = '{0}'", username);
            QueryString(sql);
            
            string sql3= string.Format("delete from AnnounceUV where username = '{0}'", username);

            QueryString(sql3);
            string sql6 = string.Format("delete from Appointment where Username = '{0}' or Object = '{0}'", username);
            QueryString(sql6);
           

            string sql4 = string.Format("delete from JobFavourite where usernameUV = '{0}'", username);
            QueryString(sql4);
            
            string sql2 = string.Format("DELETE FROM UNGVIEN where username = '{0}'", username);
            if (!QueryString(sql2))
            {
                return false;
            }
            return true;

        }
    }
}
