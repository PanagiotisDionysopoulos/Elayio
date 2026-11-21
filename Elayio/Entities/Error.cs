namespace Elayio.Entities
{
    public class Error
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string Exception { get; set; }
        public int StatusCode { get; set; }
        public DateTimeOffset TimeStamp { get; set; }
    }
}
