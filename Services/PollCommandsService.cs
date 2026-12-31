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
        // A delivery-status loop must never continue under a replacement login.
        private readonly string session = SessionStore.Snapshot;

        private async Task<HttpResponseMessage> SendCommandAsync(HttpClient client, string url)
        {
            if (session.Length == 0 || session != SessionStore.Snapshot)
                throw new OperationCanceledException("Session changed.");

            var token = SessionStore.RequireAccessToken();
            if (session != SessionStore.Snapshot)
                throw new OperationCanceledException("Session changed.");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await client.GetAsync(url);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                response.Dispose();
                SessionLifecycle.Reject(session);
                throw new UnauthorizedAccessException("Please sign in again.");
            }
            if (session != SessionStore.Snapshot)
            {
                response.Dispose();
                throw new OperationCanceledException("Session changed.");
            }
            return response;
        }

        #region Poll_Current_Position
        public async Task<PollForwardMessageActionResult?> PollTerminalCurrentPostion(Guid assetGuid, short serviceProviders)
        {
            PollForwardMessageActionResult result = new();
            using var client = new HttpClient();
            try
            {
                string url = $"{urlInitials}/pollcurrentpositionrequesttobackendservice/{assetGuid}";
                using var apiResponse = await SendCommandAsync(client, url);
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
            using var client = new HttpClient();
            try
            {
                if (serviceProviders == (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT)
                {

                    string url = $"{urlInitials}/Pollcurrentpowertestrequesttobackendservice/{assetGuid}";
                    using var apiResponse = await SendCommandAsync(client, url);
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
            using var client = new HttpClient();
            try
            {
                string url = $"{urlInitials}/resetSecurityAlert/{assetGuid}";
                using var apiResponse = await SendCommandAsync(client, url);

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
            using var client = new HttpClient();
            try
            {
                string url = $"{urlInitials}/resetSatcSecurityAlert/{assetGuid}";
                using var apiResponse = await SendCommandAsync(client, url);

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
            using var client = new HttpClient();
            try
            {
                string url = $"{urlInitials}/setSsasStatus/{assetGuid}/{messageStatus}";
                using var apiResponse = await SendCommandAsync(client, url);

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
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            using var response = await SendCommandAsync(client, $"{urlInitials}/setSsasWebTestModeON/{assetGuid}");
            string body = (await response.Content.ReadAsStringAsync()).Trim();
            result.OperationResult = "Unable to confirm SSAS Test Mode.";
            if (response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                if (string.Equals(body, "SSAS_Test", StringComparison.OrdinalIgnoreCase))
                    result.OperationResult = body;
                else if (body.Length > 0)
                {
                    try
                    {
                        var node = JsonNode.Parse(body);
                        var value = node is JsonObject obj
                            ? obj["Message"] ?? obj["message"] ?? obj["OperationResult"] ?? obj["operationResult"]
                            : node;
                        if (value is JsonValue scalar && scalar.TryGetValue<string>(out var message))
                            result.OperationResult = message;
                    }
                    catch (System.Text.Json.JsonException)
                    {
                        // Verify using the terminal state even when the response is malformed.
                    }
                }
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
                    using var client = new HttpClient();
                    string url = $"{urlInitials}/getForwardMessageStatus/{assetGuid}/{forwardMessageID}";

                    using var apiResponse = await SendCommandAsync(client, url);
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
