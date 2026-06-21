namespace GameFiles.Code.Common.Entity
{
  public static class CreateMetaEntity
  {
    public static MetaEntity Empty() =>
      Contexts.sharedInstance.meta.CreateEntity();
  }
}