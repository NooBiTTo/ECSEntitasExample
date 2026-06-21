using UnityEngine;

namespace Core.Crew.Factories
{
    public interface ICrewVisualsFactory
    {
        GameEntity CreateCrewVisual(string crewGUID, Vector3 position, Quaternion forwardDirection);
        GameEntity CreateDestinationPointVisual(int roadMoverId);
        GameEntity CreatePathVisual(int roadMoverId);
    }
}