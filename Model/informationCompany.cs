using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAn.Model
{
    public class informationCompany
    {
        public string namePresident {  get; set; }
        public string briefDescription { get; set; }
        public string taxIdentificationNumber { get; set; }

        public informationCompany() { }
        public informationCompany(string namePresident, string briefDescription, string taxIdentificationNumber)
        {
            this.namePresident=namePresident;
            this.briefDescription=briefDescription;
            this.taxIdentificationNumber=taxIdentificationNumber;
        }
    }
}
