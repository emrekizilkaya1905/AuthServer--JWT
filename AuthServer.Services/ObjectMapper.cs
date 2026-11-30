using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;

namespace AuthServer.Services
{
    public class ObjectMapper
    {
        private static readonly Lazy<IMapper> lazy = new Lazy<IMapper>(() =>
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<DtoMapper>();
            }, NullLoggerFactory.Instance);
            return config.CreateMapper();
        });
        
        public static IMapper Mapper => lazy.Value;
    }
}
