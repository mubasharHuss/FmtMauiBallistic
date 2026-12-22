using CommunityToolkit.Mvvm.ComponentModel;
using FalconMegaSolutions.BaseStandard.Entities;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using System.Collections.ObjectModel;

namespace FmtMauiBallistic.ViewModel
{
    public partial class IdpVmailViewModel : BaseViewModel
    {
        public Guid ag;
        public IdpVmailViewModel(Guid assetGuid) 
        {
            ag = assetGuid;
        }

        [ObservableProperty]
        public partial IdpVmailSetting setting { get; set; } = new();
        [ObservableProperty]
        public partial bool isAutoCcAdressesNullOrEmpty { get; set; } = true;
        [ObservableProperty]
        public partial bool isAutoCcAdressesPopulated { get; set; } = false;

        public string message { get; set; }

        public ObservableCollection<VmailAutoCcAddressesModel> CcList { get; set; } = new();

        public async Task<bool> CreateAutoCcAddress(string address)
        {
            bool toReturn = false;
            IdpVmailService service = new IdpVmailService();
            VmailAutoCcAddressesDetail d = new VmailAutoCcAddressesDetail();            
            var anyAddress = setting.AutoCcEmailAddresses.FirstOrDefault();

            if (anyAddress != null)
            {
                d.AutoCCEmailAddress = address;
                d.ParentVmailAddressIndex = anyAddress.ParentVmailAddressIndex;
                d.VmailAcccountType = anyAddress.VmailAcccountType;
                d.CreatedBy = App.LoggedInUser.UserName;
                d.CreatedOn = DateTime.UtcNow;
            }            

            var res = await service.CreateIdpVmailAutoCcAddress(d.ParentVmailAddressIndex,d.VmailAcccountType,d.AutoCCEmailAddress);

            if (res != null)
            {
                toReturn = res.Value;

                if (res == true)
                {
                    await showToast("Added Successfully");
                    VmailAutoCcAddressesModel m = new VmailAutoCcAddressesModel();
                    m.AutoCCEmailAddress = d.AutoCCEmailAddress;
                    m.ParentVmailAddressIndex = d.ParentVmailAddressIndex;
                    m.VmailAcccountType = d.VmailAcccountType;
                    CcList.Add(m);
                }
            }

            return toReturn;
        }

        public async Task<bool> DeleteAutoCcAddress(VmailAutoCcAddressesModel addressDetail)
        {
            bool toReturn = false;
            try
            {                
                IdpVmailService service = new IdpVmailService();
                var res = await service.DeleteIdpVmailAutoCcAddress(addressDetail.FmtVmailSettingIndex);

                if (res != null)
                {
                    toReturn = res.Value;

                    if (res == true)
                    {
                        await GetIdpVmailDetail(ag);
                        await showToast("Deleted Successfully");
                    }                        
                }                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return toReturn;
        }

        public async Task GetIdpVmailDetail(Guid ag)
        {
            try
            {
                IdpVmailService service = new IdpVmailService();
                var res = await service.GetIdpVmailSettings(ag);

                if(res == null) 
                { 

                }
                else 
                {
                    setting = res;
                    if (res.AutoCcEmailAddresses != null && res.AutoCcEmailAddresses.Count > 0)
                    {
                        isAutoCcAdressesPopulated = true;
                        isAutoCcAdressesNullOrEmpty = false;

                        foreach(var i in res.AutoCcEmailAddresses)
                        {
                            VmailAutoCcAddressesModel m = new VmailAutoCcAddressesModel();
                            m.AutoCCEmailAddress = i.AutoCCEmailAddress;
                            m.CreatedBy = i.CreatedBy;
                            m.CreatedOn = i.CreatedOn;
                            m.ModifiedBy = i.ModifiedBy;
                            m.ModifiedOn = i.ModifiedOn;
                            m.VmailAcccountType = i.VmailAcccountType;
                            m.FmtVmailSettingIndex = i.FmtVmailSettingIndex;
                            m.ParentVmailAddressIndex = i.ParentVmailAddressIndex;
                            m.ParentVmailAddressType = i.ParentVmailAddressType;

                            CcList.Add(m);
                        }
                    }
                }
                
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public async Task<bool> UpdateIdpVmailSetting()
        {
            try
            {
                var service = new IdpVmailService();

                var res = await service.UpdateIdpVmailSettings(setting);

                if(res!= null)
                {
                    await showToast("Updated Successfully");
                    return true;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return false ;
        }
    }
}
