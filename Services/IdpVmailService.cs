using FalconMegaSolutions.BaseStandard.Entities;

namespace FmtMauiBallistic.Services
{
    public class IdpVmailService
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/idpvmailmobapp";
        public async Task<IdpVmailSetting?> GetIdpVmailSettings(Guid ag)
        {
            try
            {
                string url = $"{urlInitials}/getAllIdpVmailSettings/{ag}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    return await gw.GetDataFromInternetApiAsync<IdpVmailSetting>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
        }

        public async Task<IdpVmailSetting?> UpdateIdpVmailSettings(IdpVmailSetting setting)
        {
            try
            {
                var currentDetail = new
                {
                    assetGuid = setting.AssetGuid,
                    idpVmailAddress = setting.IdpVmailAddress,
                    officeIdpVmailCharacterLimit = setting.OfficeIdpVmailCharacterLimit,
                    idpShoreToVesselMessageLimit = setting.IdpShoreToVesselMessageLimit,
                    previousDaysLimit = setting.PreviousDaysLimit,
                    isIdpVmailSeriveEnable = setting.IsIdpVmailSeriveEnable,
                    isOfficeToVesselIidpVmailEnable = setting.IsOfficeToVesselIidpVmailEnable
                };

                string url = $"{urlInitials}/updateIdpVmailSetting";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    return await gw.UpdateDataFromInternetApiAsync<IdpVmailSetting>(url, currentDetail);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
        }

        public async Task<bool?> DeleteIdpVmailAutoCcAddress(int addressId)
        {
            try
            {
                string url = $"{urlInitials}/deleteIdpVmailAutoCcAddress/{addressId}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    return await gw.PostDataFromInternetApiAsync<bool>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
        }

        public async Task<bool?> CreateIdpVmailAutoCcAddress(int parentAddressIndex, int accountType, string address )
        {
            try
            {
                string url = $"{urlInitials}/createIdpVmailAutoCcAddress/{address}/{parentAddressIndex}/{accountType}";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    return await gw.PostDataFromInternetApiAsync<bool>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
        }
    }
}
