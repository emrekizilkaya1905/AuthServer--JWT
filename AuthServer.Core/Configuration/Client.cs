namespace AuthServer.Core.Configuration
{
    public class Client
    {
        public string Id { get; set; }
        public string Secret { get; set; }
        // Bu clientin hangi apilere erisebilecegini belirliyoruz. Mesela bir client sadece product apiye erisebilir, digerlerine erisemez.
        //Payloadda gozukecek.
        public List<string> Audiences { get; set; } = new List<string>();
    }
}
