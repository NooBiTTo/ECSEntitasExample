namespace GameFiles.Code.Infrastructure.Identifiers
{
    public class GUID
    {
        public static string Next() =>
            System.Guid.NewGuid().ToString();
    }
}