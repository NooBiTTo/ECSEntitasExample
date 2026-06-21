using UnityEngine.Playables;

namespace Core.Features.Animators.States
{
    public interface IAnimationState
    {
        Playable Create(PlayableGraph playableGraph);
    }
}