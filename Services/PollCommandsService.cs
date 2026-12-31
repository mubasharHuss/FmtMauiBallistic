using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using ForwardMessageActionResult = FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult;
using PollForwardMessageActionResult = FalconMegaSolutions.BaseStandard.Entities.PollForwardMessageActionResult;

namespace FmtMauiBallistic.Services
{
    public class PollCommandsService
    {
        string urlInitials = $"{FmtApiUrls.BaseUrl}/api/tracking";
        #region Poll_Current_Position
        public async Task<PollForwardMessageActionResult?> PollTerminalCurrentPostion(Guid assetGuid, short serviceProviders)
        {
            PollForwardMessageActionResult result = new();
            var client = new HttpClient();
            try
            {
                var token = SessionStore.RequireAccessToken();
                string url = $"{urlInitials}/pollcurrentpositionrequesttobackendservice/{assetGuid}";
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var apiResponse = await client.GetAsync(url);
                if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK || apiResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var response = await apiResponse.Content.ReadAsStringAsync();
                    if (response != null)
                    {
                        result = JsonConvert.DeserializeObject<PollForwardMessageActionResult>(response);
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Poll Terminal Position", "Result not found!", "OK", FlowDirection.LeftToRight);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return result;
        }
        #endregion

        #region Poll_Terminal_Power_Status
        public async Task<PollForwardMessageActionResult?> PollTerminalPowerStatus(Guid assetGuid, short serviceProviders)
        {
            PollForwardMessageActionResult result = new();
            var client = new HttpClient();
            try
            {
                if (serviceProviders == (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT)
                {

                    var token = SessionStore.RequireAccessToken();
                    string url = $"{urlInitials}/Pollcurrentpowertestrequesttobackendservice/{assetGuid}";
                    client.BaseAddress = new Uri(url);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    var apiResponse = await client.GetAsync(url);
                    if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK || apiResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        var response = await apiResponse.Content.ReadAsStringAsync();
                        if (response != null)
                        {
                            result = JsonConvert.DeserializeObject<PollForwardMessageActionResult>(response);
                        }
                    }
                }
                else
                {
                    result.Message = "Selected satellite terminal does not support polling current power status.";
                }
            }
            catch (Exception ex) { throw new Exception($"{ex.Message} :{ReturnType.Default}"); }
            return result;
        }
        #endregion

        #region Reset_Terminal_SSAS
        public async Task<ForwardMessageActionResult?> ResetIdpTerminalSsas(Guid assetGuid, short serviceProviders)
        {
            ForwardMessageActionResult result = new();
            var client = new HttpClient();
            try
            {
                var token = SessionStore.RequireAccessToken();
                string url = $"{urlInitials}/resetSecurityAlert/{assetGuid}";
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var apiResponse = await client.GetAsync(url);

                if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK || apiResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var response = await apiResponse.Content.ReadAsStringAsync();

                    if (response != null)
                    {
                        if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            if (serviceProviders == (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT ||
                                serviceProviders == (short)SbdTrackingServiceProviders.OrbComm_IDP_As_Service)
                            {
                                result = JsonConvert.DeserializeObject<ForwardMessageActionResult>(response);
                            }
                            else
                            {
                                result.OperationResult = JsonConvert.DeserializeObject<string>(response);
                            }
                        }
                        else
                        {
                            result = JsonConvert.DeserializeObject<ForwardMessageActionResult>(response);
                        }
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Reset SSAS", "Result not found!", "OK", FlowDirection.LeftToRight);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return result;
        }
        public async Task<ForwardMessageActionResult?> ResetSatCTerminalSsas(Guid assetGuid, short serviceProviders)
        {
            ForwardMessageActionResult result = new();
            var client = new HttpClient();
            try
            {
                var token = SessionStore.RequireAccessToken();
                string url = $"{urlInitials}/resetSatcSecurityAlert/{assetGuid}";
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var apiResponse = await client.GetAsync(url);

                if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK || apiResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var response = await apiResponse.Content.ReadAsStringAsync();

                    if (response != null)
                    {
                        if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            if (serviceProviders == (short)SbdTrackingServiceProviders.Inmarsat)
                            {
                                result = JsonConvert.DeserializeObject<ForwardMessageActionResult>(response);
                            }
                            else
                            {
                                result.OperationResult = JsonConvert.DeserializeObject<string>(response);
                            }
                        }
                        else
                        {
                            result = JsonConvert.DeserializeObject<ForwardMessageActionResult>(response);
                        }
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Reset SSAS", "Result not found!", "OK", FlowDirection.LeftToRight);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return result;
        }

        public async Task<ForwardMessageActionResult?> SetSsasReset(Guid assetGuid, string messageStatus)
        {
            ForwardMessageActionResult result = new();
            var client = new HttpClient();
            try
            {
                var token = SessionStore.RequireAccessToken();
                string url = $"{urlInitials}/setSsasStatus/{assetGuid}/{messageStatus}";
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var apiResponse = await client.GetAsync(url);

                if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK || apiResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var response = await apiResponse.Content.ReadAsStringAsync();

                    if (response != null)
                    {
                        result.OperationResult = JsonConvert.DeserializeObject<string>(response);
                    }
                    else
                    {
                        result = JsonConvert.DeserializeObject<ForwardMessageActionResult>(response);
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Reset SSAS", "Error while update on FMT Control Panel!", "OK", FlowDirection.LeftToRight);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return result;
        }

        public async Task<ForwardMessageActionResult?> SetSsasTestModeON(Guid assetGuid)
        {
            ForwardMessageActionResult result = new();
            var client = new HttpClient();
            try
            {
                var token = SessionStore.RequireAccessToken();
                string url = $"{urlInitials}/setSsasWebTestModeON/{assetGuid}";
                client.BaseAddress = new Uri(url);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                var apiResponse = await client.GetAsync(url);
                 
                if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK || apiResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    var response = await apiResponse.Content.ReadAsStringAsync();

                    if (response != null)
                    {
                        //result.OperationResult = JsonConvert.DeserializeObject<string>(response);
                        var node = JsonObject.Parse(response);
                        result.OperationResult = (string)node?["Message"];
                    }
                    else
                    {
                        result = JsonConvert.DeserializeObject<ForwardMessageActionResult>(response);
                    }
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Reset SSAS", "Error while update on FMT Control Panel!", "OK", FlowDirection.LeftToRight);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return result;
        }
        #endregion

        #region Get_Forword_Message_Status
        public async Task<string?> GetForwardMessageStatus(Guid assetGuid, int forwardMessageID)
        {
            string toReturn = string.Empty;
            try
            {
                if (assetGuid != Guid.Empty && forwardMessageID > 0)
                {
                    var client = new HttpClient();
                    var token = SessionStore.RequireAccessToken();
                    string url = $"{urlInitials}/getForwardMessageStatus/{assetGuid}/{forwardMessageID}";
                    client.BaseAddress = new Uri(url);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var apiResponse = await client.GetAsync(url);
                    if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var response = await apiResponse.Content.ReadAsStringAsync();
                        if (response != null)
                        {
                            toReturn = JsonConvert.DeserializeObject<string>(response);
                        }
                    }
                    else
                    {
                        await Shell.Current.DisplayAlertAsync("SkyWave Status", "Result not found!", "OK", FlowDirection.LeftToRight);
                    }
                }
                else
                {
                    toReturn = $"Check selected Asset Forward Message ID: " + forwardMessageID;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"{ex.Message} :{ReturnType.Default}");
            }
            return toReturn;
        }
        #endregion
    }
}
