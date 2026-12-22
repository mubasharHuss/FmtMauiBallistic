namespace FmtMauiBallistic.Models
{
    public class ApiRequestRsponse
    {

    }

    public class ForwardMessageActionResult
    {
        public string OperationResult { get; set; }
        public int ForwardMessageID { get; set; }
        public string ModileID { get; set; }
        public Guid AssetGuid { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class PollForwardMessageActionResult : ForwardMessageActionResult
    {
        public string Message { get; set; }
        public int TerminalServiceProvider { get; set; }
    }
}
