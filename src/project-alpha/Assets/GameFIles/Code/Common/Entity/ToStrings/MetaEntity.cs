using System;
using System.Linq;
using System.Text;
using Entitas;
using GameFiles.Code.Common.Entity.ToStrings;
using GameFiles.Code.Common.Extensions;
using GameFiles.Code.Infrastructure.Loggers;
using GameFiles.Code.Infrastructure.Loggers.Unity;
using GameFiles.Code.Meta.Features.Storage;
using UnityEngine;
using LogType = GameFiles.Code.Infrastructure.Loggers.LogType;

// ReSharper disable once CheckNamespace
public sealed partial class MetaEntity : INamedEntity
{
  private EntityPrinter _printer;

  public void RenameDirty()
  {
    _printer.ClearCache();
  }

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
          case nameof(Storage):
            return PrintStorage();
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

  private string PrintStorage()
  {
    return new StringBuilder($"Storage ")
      .With(s => s.Append($"Gold:{Gold}"), when: hasGold)
      .ToString();
  }

  public string BaseToString() => base.ToString();
}