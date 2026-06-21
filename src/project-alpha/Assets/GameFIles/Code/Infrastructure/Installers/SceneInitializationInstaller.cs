using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.Installers
{
    public class SceneInitializationInstaller : MonoBehaviour, IInstaller
    {
        public List<MonoBehaviour> Initializers;
        
        public void Install(IContainerBuilder builder)
        {
            foreach (MonoBehaviour initializer in Initializers)
            {
                builder.RegisterInstance(initializer).AsImplementedInterfaces();
            }
        }
    }
}