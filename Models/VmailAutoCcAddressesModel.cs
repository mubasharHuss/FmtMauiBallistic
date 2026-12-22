
namespace FmtMauiBallistic.Models
{
    public class VmailAutoCcAddressesModel
    {
        public string AutoCCEmailAddress { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }

        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        /// <summary>
        /// IDP=1 , Internet=2
        /// </summary>
        public int VmailAcccountType { get; set; }
        public short ParentVmailAddressType { get; set; }
        public int ParentVmailAddressIndex { get; set; }
        public int FmtVmailSettingIndex { get; set; }
    }
}
