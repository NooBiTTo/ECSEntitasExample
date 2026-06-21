using Entitas;
using GameFiles.Code.Progress;

namespace GameFiles.Code.Meta.Features.Storage
{
  [Meta] public class Storage : ISavedComponent { }
  [Meta] public class Gold : ISavedComponent { public int Value; }
}