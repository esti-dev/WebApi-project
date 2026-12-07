using AutoMapper;

namespace WebApi.Tests.TestHelpers
{
    public static class MapperFactory
    {
        public static IMapper Create() =>
            new MapperConfiguration(configuration => configuration.AddProfile<AutoMapping>()).CreateMapper();
    }
}
