using System;

namespace GameFiles.Code.Common.Extensions
{
    public static class GameSpeedExtensions
    {
        public static float ConvertToTimeScale(this EGameSpeed speed)
        {
            switch (speed)
            {
                case EGameSpeed.Pause:
                    return 0;
                case EGameSpeed.Normal:
                    return 1;
                case EGameSpeed.Fast:
                    return 2;
                case EGameSpeed.SuperFast:
                    return 5;
        
                case EGameSpeed.Unknown:
                default:
                    throw new ArgumentOutOfRangeException(nameof(speed), speed, null);
            }
        }
    }
}