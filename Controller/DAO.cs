using DoAn.Controller;
using DoAn.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAn
{
    public class DAO
    {
        

        DBController db1 = new DBController();

        DBCompany db2 = new DBCompany();
        DBUngVien db3 = new DBUngVien();
        
        public bool rejectAppointment(string username, string obj)
        {
            return db1.rejectAppointment(username, obj);
        }

        public string findKey(string fullName)
        {
            return db3.findKey(fullName);
        }
        public bool CheckFavouriteCV(string username, int id)
        {
            return db2.CheckFavouriteCV(username, id);
        }
        public bool addFavouriteCV(string username, int id)
        {
            return db2.addFavouriteCV(username, id);
        }

        public bool RemoveJobFavourite(string username, int id)
        {
            return db3.RemoveJobFavourite(username, id);
        }
        public string getNoteAppointment(string username, DateTime date)
        {
            return db1.getNoteAppointment(username, date);
        }
        public bool updateAppoinment(string username, string obj, DateTime date, string note)
        {
            return db2.updateAppoinment(username, obj, date, note);
        }
        public bool checkAppointment(string username, string obj)
        {
            return db2.checkAppointment(username, obj);
        }
        public bool addAppointment(string username, string obj, DateTime date, string note)
        {
            return db2.addAppointment(username, obj, date, note);

        }
        public string appointment(string username, DateTime date)
        {
            return db1.appointment(username, date);
        }
        public bool checkJobFavourite(string username, int id)
        {
            return db3.checkJobFavourite(username, id);
        }
        public bool chargeCandidateCV(CandidateCV cv)
        {
            return db3.chargeCandidateCV(cv);
        }

        public List<PostCV> fullCV(string username, bool isUV)
        {
            return db3.fullCV(username, isUV);
        }

        public bool postCV(string username, PostCV cv)
        {
            return db3.postCV(username, cv);
        }

        public bool createCandidate(CandidateCV cv)
        {
            return db3.createCandidate(cv);
        }

        public CandidateCV findCandidateUV(string username)
        {
            return db3.findCandidateUV(username);
        }
        public informationCompany fillInforCom(string username)
        {
            return db2.fillInforCom(username);
        }
        public List<Announce> fillAnnounceCompany(string username)
        {
            return db2.fillAnnounceCompany(username);
        }
        public List<Announce> fillAnnounceUV(string username)
        {
            return db3.fillAnnounceUV(username);
        }

        public bool checkApplySuccessOfNV(string username, int idPosititon)
        {
            return db3.checkApplySuccessOfNV(username, idPosititon);
        }

        public bool sendApplyUV(string username,Company com, JobPositions job, DateTime deadline)
        {
            return db2.sendApplyUV(username, com, job, deadline);
        }

        public List<UngVien> listUVApply(int id)
        {
            return db3.listUVApply(id);
        }

        public List<JobPositions> fillJobFavourite(string username)
        {
            return db3.fillJobFavourite(username);
        }
        public bool addJobFavourite(string username, int id)
        {
            return db3.addJobFavourite(username, id);
        }
        public bool deleteTK(string username)
        {
            return db2.deleteTK(username);
        }

        public bool DeleteTKUV(string username)
        {
            return db3.DeleteTKUV(username);
        }

        
        


        public UngVien findUngVien(string username)
        {
            return db3.findUngVien(username);
        }
        public bool ChargeImage(string username, string image, bool isUV)
        {
            return db1.ChargeImage(username, image, isUV);
        }
        public bool DeleteTK(string username, bool isUV)
        {
            return db1.DeleteTK(username, isUV);
        }
        public bool ChargePassword(string username, string passwd, bool isUV)
        {
            return db1.ChargePassword(username, passwd, isUV);
        }
        public List<JobPositions> fillHistoryApply(string username)
        {
            return db3.fillHistoryApply(username);
        }



        public bool checkApply(int id, string username)
        {
            return db3.checkApply(id, username);
        }
        public bool applyJob(int id, string username)
        {
            return db3.applyJob(id, username);
        }

        // login va subsription
        public List<JobPositions> listJobOfCompany(string username)
        {
            return db2.listJobOfCompany(username);
        }
        public bool PostJob(JobPositions job, JobInfor jobInfor, JobDesORReq req, JobDesORReq des)
        {
            return db2.PostJob(job, jobInfor, req, des);
        }
        public bool deleteJob(int id)
        {
            return db2.deleteJob(id);
        }
        public bool DangKiTKUngVien(UngVien uv)
        {
            
            return db1.DangKiTkUngVien(uv);
        }

        public bool DangKiTKCompany(Company com)
        {

            return db1.DangKiTkCompany(com);
        }

        public int checkLogin(string username, string password, bool isUV) {
            
            return db1.checkLogin(username, password, isUV);
        }


        public List<JobPositions> fillAllJob()
        {
            return db1.fillAllJob();
        }
        public List<Company> fillAllCompany()
        {
            return db1.fillAllCompany();
        }
        
        public JobDesORReq getDesORReq(bool check, int id) {
            return db1.getDesORReq(check, id);
        }

        public JobInfor GetInfor(int id)
        {
            return db1.GetInfor(id);
        }
        public string GetImage(string username, bool check)
        {
            return db1.GetImage(username, check);
        }

        public Company findCompany(string username)
        {
            return db2.findCompany(username);
        }
        public bool chargeInforCompany(Company com, informationCompany infor)
        {
            return db2.chargeInforCompany(com, infor);
        }

    }
}
