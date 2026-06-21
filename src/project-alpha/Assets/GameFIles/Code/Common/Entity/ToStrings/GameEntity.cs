using System;
using System.Linq;
using System.Text;
using Entitas;
using GameFiles.Code.Common.Entity.ToStrings;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using LogType = GameFiles.Code.Infrastructure.Loggers.LogType;

// ReSharper disable once CheckNamespace
public sealed partial class GameEntity : INamedEntity
{
  private EntityPrinter _printer;

  public override string ToString()
  {
    if (_printer == null)
      _printer = new EntityPrinter(this);

    _printer.InvalidateCache();

    return _printer.BuildToString();
  }

  public string EntityName(IComponent[] components)
  {
    try
    {
      if (components.Length == 1)
        return components[0].GetType().Name;
      
      foreach (IComponent component in components)
      {
        switch (component.GetType().Name)
        {
          
        }
      }
    }
    catch (Exception exception)
    {
      exception.Message
        .Setup()
        .AddFeatureType(FeatureType.Infrastructure)
        .AddLogType(LogType.Exception)
        .Log();
    }

    return components.First().GetType().Name;
  }

  private string PrintHero()
  {
    return new StringBuilder($"Player ")
      .With(s => s.Append($"Id:{Id}"), when: hasId)
      .ToString();
  }
  
  private string PrintEnemy() =>
    new StringBuilder($"Enemy ")
      .With(s => s.Append($"Id:{Id}"), when: hasId)
      .ToString();
  
  public string BaseToString() => base.ToString();
}

