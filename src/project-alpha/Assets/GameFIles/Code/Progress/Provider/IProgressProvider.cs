using GameFiles.Code.Progress.Data;

namespace GameFiles.Code.Progress.Provider
{
  public interface IProgressProvider
  {
    ProgressData ProgressData { get; }
    EntityData EntityData { get; }
    void SetProgressData(ProgressData data);
  }
}