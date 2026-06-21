using Core.Features.Animators.States;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Core.Features.Animators
{
    public class AnimatorController
    {
        private PlayableGraph _playableGraph;

        private readonly AnimationMixerPlayable _topLevelMixer;

        public AnimatorController(
            Animator animator, 
            params IAnimationState[] states)
        {
            _playableGraph = PlayableGraph.Create("AnimationSystem");
            _playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            
            AnimationPlayableOutput playableOutput = 
                AnimationPlayableOutput.Create(_playableGraph, "Animation", animator);
            
            _topLevelMixer = AnimationMixerPlayable.Create(_playableGraph, states.Length);
            playableOutput.SetSourcePlayable(_topLevelMixer);


            for (var index = 0; index < states.Length; index++)
            {
                var state = states[index];
                _topLevelMixer.ConnectInput(index, state.Create(_playableGraph), 0);
                _topLevelMixer.SetInputWeight(0, 1f);
            }
            
            _topLevelMixer.SetInputWeight(0, 1f);

            _playableGraph.Play();
        }

        public void Destroy()
        {
            if (_playableGraph.IsValid())
            {
                _playableGraph.Destroy();
            }
        }
    }
}