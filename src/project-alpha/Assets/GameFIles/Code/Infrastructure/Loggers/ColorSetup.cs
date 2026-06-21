using System;
using Color = UnityEngine.Color;

namespace GameFiles.Code.Infrastructure.Loggers
{
    [Serializable]
    public struct ColorSetup<T>
    {
        public T featureType;
        public Color color;
    }
}