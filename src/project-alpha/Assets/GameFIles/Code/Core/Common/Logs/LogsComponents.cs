using Entitas;

namespace Core.Common.Logs
{
    [Game] public class Log : IComponent { }
    [Game] public class LogValue : IComponent { public string Value; }
}