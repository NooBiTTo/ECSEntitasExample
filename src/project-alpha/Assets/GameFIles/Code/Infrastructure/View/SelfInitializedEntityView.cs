using GameFiles.Code.Common.Entity;
using GameFiles.Code.Infrastructure.Identifiers;
using UnityEditor;
using UnityEngine;
using VContainer;

namespace GameFiles.Code.Infrastructure.View
{
  public class SelfInitializedEntityView : MonoBehaviour
  {
    public EntityBehaviour EntityBehaviour;
    
    private void Awake()
    {
      GameEntity entity = CreateEntity.Empty()
        .AddId(ID.Next());

      EntityBehaviour.SetEntity(entity);
    }
  }
}