using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Core.Features.Animators.States
{
    public class MoveState : IAnimationState
    {
        private readonly AnimationClip _idleClip;
        private readonly AnimationClip _moveClip;
        private readonly AvatarMask _moveMask;
        
        private AnimationLayerMixerPlayable _locomotionMixer;

        public MoveState(
            AnimationClip idleClip,
            AnimationClip moveClip,
            AvatarMask moveMask)
        {
            _idleClip = idleClip;
            _moveClip = moveClip;
            _moveMask = moveMask;
        }

        public Playable Create(PlayableGraph playableGraph)
        {
            _locomotionMixer = AnimationLayerMixerPlayable.Create(playableGraph, 2);
            
            AnimationClipPlayable idlePlayable = AnimationClipPlayable.Create(playableGraph, _idleClip);
            AnimationClipPlayable walkPlayable = AnimationClipPlayable.Create(playableGraph, _moveClip);

            idlePlayable.GetAnimationClip().wrapMode = WrapMode.Loop;
            walkPlayable.GetAnimationClip().wrapMode = WrapMode.Loop;
            
            _locomotionMixer.ConnectInput(0, idlePlayable, 0);
            _locomotionMixer.ConnectInput(1, walkPlayable, 0);

            return _locomotionMixer;
        }
        
        public void UpdateLocomotion(Vector3 velocity)
        {
            var weight = Mathf.InverseLerp(0f, 1, velocity.magnitude);
            _locomotionMixer.SetInputWeight(0, 1f - weight);
            _locomotionMixer.SetInputWeight(1, weight);
        }
    }
}