#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class ForceAndroidActivity
{
    [MenuItem("Tools/Android/Force Activity Entry Point")]
    public static void SetActivityEntryPoint()
    {
#if UNITY_6000_0_OR_NEWER
        PlayerSettings.Android.applicationEntry = AndroidApplicationEntry.Activity;
        Debug.Log("Android Application Entry Point set to Activity only.");
#else
        Debug.Log("This setting is only needed on Unity 6+.");
#endif
    }
}
#endif