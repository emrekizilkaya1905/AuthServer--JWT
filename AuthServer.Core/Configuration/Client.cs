namespace AuthServer.Core.Configuration
{
    public class Client
    {
        public string Id { get; set; } = string.Empty;
        public string Secret { get; set; } = string.Empty;
        // Bu clientin hangi apilere erisebilecegini belirliyoruz. Mesela bir client sadece product apiye erisebilir, digerlerine erisemez.
        //Payloadda gozukecek.
        public List<string> Audiences { get; set; } = new List<string>();
    }
}
