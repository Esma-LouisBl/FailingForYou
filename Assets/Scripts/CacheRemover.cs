using System;
using UnityEngine;

public class CacheRemover : MonoBehaviour
{
    private void OnApplicationQuit()
    {
        Caching.ClearCache();
    }
}
