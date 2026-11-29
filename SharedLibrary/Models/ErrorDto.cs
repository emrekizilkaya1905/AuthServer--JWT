namespace SharedLibrary.Models
{
    public class ErrorDto
    {
        public List<string> Errors { get; private set; }
        // Hata mesajının kullanıcıya gösterilip gösterilmeyeceğini belirler. True ise gösterirlir.
        // Örn: Validation hataları kullanıcıya gösterilirken, sistem hataları kullanıcıya gösterilmez.
        public bool IsShow { get; private set; }

        public ErrorDto()
        {
            Errors = new List<string>();
        }
        public ErrorDto(string error, bool isShow) : this()
        {
            Errors.Add(error);
            IsShow = isShow;
        }
        public ErrorDto(List<string> errors, bool isShow)
        {
            Errors = errors;
            IsShow = isShow;
        }
    }
}
