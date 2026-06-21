namespace GameFiles.Code.Infrastructure.Identifiers
{
  public class ID
  {
    private static int _lastId = 1;

    public static int Next() =>
      ++_lastId;
  }
}