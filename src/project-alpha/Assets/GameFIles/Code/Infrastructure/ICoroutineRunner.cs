using System.Collections;
using UnityEngine;

namespace GameFiles.Code.Infrastructure
{
  public interface ICoroutineRunner
  {
    Coroutine StartCoroutine(IEnumerator load);
  }
}