using Entitas;
using UnityEngine;

namespace Core.Input
{
  [Input] public class Input : IComponent { }
  [Input] public class AxisInput : IComponent { public Vector2 Value; }
  [Input] public class ClickPosition : IComponent { public Vector2 Value; }
  [Input] public class MainButton : IComponent { }
  [Input] public class SecondaryButton : IComponent { }
  [Input] public class ClickInput : IComponent { public bool Value; }
}