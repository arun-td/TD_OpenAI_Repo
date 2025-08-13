namespace NL2SQL.Models
{
    public class SQLRequestDTO
    {
        public SQLRequestDTO()
        {
            AppContext = new();
        }
        public string Prompt { get; set; } = string.Empty;
        public Dictionary<string, string> AppContext { get; set; }
    }

    public class SQLResponseDTO
    {
        public string Response { get; set; } = string.Empty;
    }
}
