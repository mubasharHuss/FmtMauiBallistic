using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;

namespace FmtMauiBallistic.Services
{
    public class InternetVmailService
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/mobile/v1/internetvmailmobapp";
        public async Task<List<FmtInternetVmailAddress>?> GetInternetVmailAddressesList()
        {
            try
            {
                string url = $"{urlInitials}/getAllInternetVmailAddresses/";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    return await gw
                        .GetDataFromInternetApiOrCasheAsync<List<FmtInternetVmailAddress>>(url)
                        .ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
        }

        public async Task<FmtInternetVmailSettingEntity?> InternetVmailAddressSettings(int assetIndex, int vmailSettingId)
        {
            try
            {
                string url = $"{urlInitials}/internetvmailaddresssettings/{assetIndex}/{vmailSettingId}/";
                using (IinternetApiCallService gw = new InternetApiCallService())
                {
                    return await gw.GetDataFromInternetApiAsync<FmtInternetVmailSettingEntity>(url).ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
        }
    }
}
