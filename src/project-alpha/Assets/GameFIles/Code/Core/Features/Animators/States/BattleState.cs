using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Core.Features.Animators.States
{
    public class BattleState : IAnimationState
    {
        private AnimationLayerMixerPlayable _animationLayerMixerPlayable;
        
        private AnimationClipPlayable _attackPlayable;

        private AnimationClip _attack;
        private AvatarMask _attackMask;
        private AnimationLayerMixerPlayable _move;

        public BattleState(
            AnimationClip attack,
            AvatarMask attackMask, 
            AnimationLayerMixerPlayable move)
        {
            _move = move;
            _attackMask = attackMask;
            _attack = attack;
        }

        public Playable Create(PlayableGraph playableGraph)
        {
            _animationLayerMixerPlayable = AnimationLayerMixerPlayable.Create(playableGraph, 2);
            
            _attackPlayable = AnimationClipPlayable.Create(playableGraph, _attack);

            _animationLayerMixerPlayable.SetLayerMaskFromAvatarMask(0, _attackMask);
            _animationLayerMixerPlayable.ConnectInput(0, _attackPlayable, 0);
            _animationLayerMixerPlayable.SetInputWeight(0, 1);
            
            _animationLayerMixerPlayable.ConnectInput(1, _move, 0);

            return _animationLayerMixerPlayable;
        }

        private void Play()
        {
            _attackPlayable.SetTime(0);
            _attackPlayable.Play();
        }
    }
}