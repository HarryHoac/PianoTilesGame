// Assets/Scripts/UFind.cs
using UnityEngine;

public static class UFind
{
#if UNITY_2022_2_OR_NEWER || UNITY_6000_0_OR_NEWER
    public static T First<T>() where T : Object
        => Object.FindFirstObjectByType<T>();

    public static T[] All<T>() where T : Object
        => Object.FindObjectsByType<T>(FindObjectsSortMode.None);
#else
    public static T First<T>() where T : Object
        => Object.FindObjectOfType<T>();

    public static T[] All<T>() where T : Object
        => Object.FindObjectsOfType<T>();
#endif
}
