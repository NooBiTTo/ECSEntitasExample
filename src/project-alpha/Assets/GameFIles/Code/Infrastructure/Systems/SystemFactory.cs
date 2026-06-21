using System;
using Entitas;
using GameFiles.Code.Common.Extensions;
using VContainer;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.Systems
{
     public class SystemFactory : ISystemFactory
     {
         private readonly IObjectResolver _container;

         public SystemFactory(IObjectResolver container) =>
             _container = container;

         public T Create<T>() where T : ISystem
         {
             return _container.ResolveInstance<T>();
         }


         public T Create<T, TParam>(TParam param) where T : ISystem
         {
             return _container.ResolveInstance<T, TParam>(param);
         }
     }
}