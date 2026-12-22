using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Enums;

namespace FmtMauiBallistic.Models
{
    public class FmtBillingUserProfileModel
    {
        public Guid UserGuid { get; set; }
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddess { get; set; }
        public string StrFullName { get; set; }
        public string CompanyName { get; set; }
        public string CustomerNameAndCompany { get; set; }
        public short BillingAccountTypeIndex { get; set; }
        public bool? IsLocked { get; set; }
    }

    public class FmtUserAccountDetailModel
    {
        public Guid UserID { get; set; }
        public string UserGuidStr { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Prefix { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullNameString { get; set; }
        public string EmailAddress { get; set; }
        public List<string> UserRoles { get; set; } = new List<string>();
        public List<RoleEntity> UserRolesEntityList { get; set; } = new List<RoleEntity>();
        public bool ShouldSendLoginConfirmationEmail { get; set; }
        public bool? IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? LockedOn { get; set; }
        public DateTime? LastLoginDateTime { get; set; }
        public string LastLoginDateTimeStr { get; set; }
        public Guid? ParrentAccountID { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
        public bool CanManageInternalUsers { get; set; }
        public bool IsNeededToBeManagedByOtherUsers { get; set; }
        public OperationResult OperationResult { get; set; }
        public string Message { get; set; }
    }
}
