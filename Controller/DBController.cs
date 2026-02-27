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
    public class DBController
    {
        SqlConnection conn = new SqlConnection(Properties.Settings.Default.conStr);

        public List<JobPositions> fillAllJob()
        {
            List<JobPositions> res = new List<JobPositions>();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select * FROM JobPositions");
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


        public List<Company> fillAllCompany()
        {
            List<Company> res = new List<Company>();
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("select * FROM company");
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Company results = new Company();
                    results.username = reader.GetString(0);
                    results.email = reader.GetString(1);
                    results.sdt = reader.GetString(2);
                    results.passwd = reader.GetString(3);
                    results.nameCompany = reader.GetString(4);
                    results.address = reader.GetString(5);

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

        public bool findJob(string username, string passwd)
        {
            try
            {
                // Ket noi
                conn.Open();
                string sqlStr = string.Format("SELECT * FROM TaiKhoan WHERE username = '{0}' and passwd = '{1}'", username, passwd);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    conn.Close();
                    return true;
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
            return false;
        }

        public JobDesORReq getDesORReq(bool check, int id)
        {
            JobDesORReq desciption = new JobDesORReq();
            try
            {
                // Ket noi
                conn.Open();
                string sqlStr = string.Format("SELECT * FROM {0} WHERE PositionID = {1} ", check ? "JobDescriptions" : "JobRequirements", id);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    desciption = new JobDesORReq(reader.GetString(0), reader.GetString(1), reader.GetString(2));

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
            return desciption;
        }
        public JobInfor GetInfor(int id)
        {

            JobInfor infor = new JobInfor();
            try
            {
                // Ket noi
                conn.Open();
                string sqlStr = string.Format("SELECT * FROM JobInfor WHERE PositionID = {0} ", id);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    infor = new JobInfor(reader.GetBoolean(0), reader.GetInt32(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetDateTime(5));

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

        public string GetImage(string username, bool check)
        {
            string img = "";
            try
            {
                // Ket noi
                conn.Open();
                string sqlStr = string.Format("SELECT img FROM {0} WHERE username = '{1}' ", (check) ? "UngVien" : "Company", username);

                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {

                    img = reader.GetString(0);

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
            return img;

        }
        public bool rejectAppointment(string username, string obj)
        {
            string str = string.Format("delete from Appointment where Username = '{0}' and Object = '{1}'", username, obj);

            return QueryString(str);
        }
        public string getNoteAppointment(string username, DateTime date)
        {
            string kq = "";
            try
            {

                // Ket noi
                conn.Open();

                string sqlStr = string.Format("SELECT * FROM Appointment WHERE (username = '{0}' or object = '{0}') and AppointmentDate = '{1}'", username, date.ToString("yyyy-MM-dd"));
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    kq = reader.GetString(4);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

            }
            finally { conn.Close(); }

            return kq;
        }

        public string appointment(string username, DateTime date)
        {
            string kq = "";
            try
            {

                // Ket noi
                conn.Open();
                
                string sqlStr = string.Format("SELECT * FROM Appointment WHERE (username = '{0}' or object = '{0}') and AppointmentDate = '{1}'", username, date.ToString("yyyy-MM-dd"));
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                
                if (reader.Read())
                {
                    
                    kq =(reader.GetString(2) ==username) ? reader.GetString(1) : reader.GetString(2);
                }
                

            } catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());

            } finally { conn.Close(); }

            return kq;
        }


        public bool ChargeImage(string username, string image, bool isUV)
        {
            try
            {

                // Ket noi
                conn.Open();
                string Ob = isUV ? "UngVien" : "Company";
                string sqlStr = string.Format("UPDATE {2} SET img = '{1}' WHERE username = '{0}'", username, image, Ob);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
               

                if (cmd.ExecuteNonQuery()> 0)
                {

                    conn.Close();
                    return true;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return false;
        }

        public bool ChargePassword(string username, string passwd, bool isUV)
        {
            try
            {

                // Ket noi
                conn.Open();
                string Ob = isUV ? "UngVien" : "Company";
                string sqlStr = string.Format("UPDATE {2} SET passwd = '{1}' WHERE username = '{0}'", username, passwd, Ob);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                if (cmd.ExecuteNonQuery()> 0)
                {

                    conn.Close();
                    return true;
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return false;
        }

        public bool QueryString(string query)
        {
            if (query == null) return false;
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

        public bool DeleteTK(string username, bool isUV)

        {

            string sql = string.Format("DELETE FRON {0} where username = '{1}'", isUV ? "AnnounceUV" : "AnnounceCompany", username);
            string sqlStr = null;
            if (QueryString(sql))
            {
                sqlStr = string.Format("DELETE FROM {1} WHERE username = '{0}'", username, isUV ? "UngVien" : "Company");
            }
            
            return QueryString(sqlStr);
            
        }

        public int checkLogin(string username, string passwd, bool isUV)
        {
            try
            {

                // Ket noi
                conn.Open();
                string Ob = isUV ? "UngVien" : "Company";
                string sqlStr = string.Format("SELECT * FROM {2} WHERE username = '{0}' and passwd = '{1}'", username, passwd, Ob);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    conn.Close();
                    return isUV ? 1 : 2;
                }
               

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return 0;
        }


        public bool DangKiTkUngVien(UngVien uv)
        {
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("INSERT INTO UNGVIEN (username, email, sdt, passwd, img) VALUES ('{0}', '{3}', '{2}', '{1}', N'{4}')", uv.username, uv.passwd, uv.phone, uv.email, uv.image);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);

                if (cmd.ExecuteNonQuery()> 0)
                {

                    conn.Close();
                    return true;
                }

            }
            catch (Exception)
            {
                MessageBox.Show("1" + uv.image);
                conn.Close();

            }
            return false;
        }

        public bool DangKiTkCompany(Company com)
        {
            try
            {

                // Ket noi
                conn.Open();
                string sqlStr = string.Format("INSERT INTO company (username, email, sdt, passwd, nameCompany, address, img) VALUES ('{0}', '{1}', '{2}', '{3}','{4}','{5}', '{6}')", com.username, com.email,com.sdt, com.passwd, com.nameCompany, com.address, com.image);
                SqlCommand cmd = new SqlCommand(sqlStr, conn);

                if (cmd.ExecuteNonQuery()> 0)
                {
                    conn.Close();
                    return true;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                conn.Close();

            }
            return false;
        }
    }
}
