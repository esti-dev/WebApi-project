using AutoMapper;

namespace WebApi.Tests.TestHelpers
{
    // Builds a mapper from the real AutoMapping profile, so a mapping bug fails the controller tests.
    public static class MapperFactory
    {
        public static IMapper Create() =>
            new MapperConfiguration(configuration => configuration.AddProfile<AutoMapping>()).CreateMapper();
    }
}
