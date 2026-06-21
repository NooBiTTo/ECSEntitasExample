using GameFiles.Code.Infrastructure.States.StateInfrastructure;

namespace GameFiles.Code.Infrastructure.States.StateMachines
{
  public interface IGameStateMachine 
  {
    void Enter<TState>() where TState : class, IState;
    void Enter<TState, TPayload>(TPayload payload) where TState : class, IPayloadState<TPayload>;
  }
}