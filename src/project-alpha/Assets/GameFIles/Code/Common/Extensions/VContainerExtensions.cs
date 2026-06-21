using VContainer;

namespace GameFiles.Code.Common.Extensions
{
    public static class VContainerExtensions
    {
        public static T ResolveInstance<T, TParam>(this IObjectResolver resolver, TParam parameter)
        {
            var registrationBuilder = new RegistrationBuilder(typeof(T), Lifetime.Transient);
            var parameterType = typeof(TParam);

            registrationBuilder.WithParameter(parameterType, parameter);
            return (T)resolver.Resolve(registrationBuilder.Build());
        }
         
        public static T ResolveInstance<T>(this IObjectResolver resolver)
        {
            var registrationBuilder = new RegistrationBuilder(typeof(T), Lifetime.Transient);
            return (T)resolver.Resolve(registrationBuilder.Build());
        }
    }
}