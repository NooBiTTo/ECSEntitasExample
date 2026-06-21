using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace GameFiles.Code.Infrastructure.LifetimeScopes
{
    public class ProjectLifetimeScope : LifetimeScope
    {
        [SerializeField] private List<MonoBehaviour> installers;

        protected override void Configure(IContainerBuilder builder)
        {
            foreach (var installer in installers)
            {
                if (installer is IInstaller containerInstaller)
                {
                    containerInstaller.Install(builder);
                }
            }
        }
    }
}