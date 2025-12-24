using UnityEngine;
#if UNITY_IOS
using System.Runtime.InteropServices;
#endif

namespace BeeStation.Haptic
{
    public static class HapticFeedback
    {
        public enum HapticType
        {
            Light,
            Medium,
            Heavy,
            Selection
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void _HapticFeedback_Light();

        [DllImport("__Internal")]
        private static extern void _HapticFeedback_Medium();

        [DllImport("__Internal")]
        private static extern void _HapticFeedback_Heavy();
        
        [DllImport("__Internal")]
        private static extern void _HapticFeedback_Selection();
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
        private static AndroidJavaObject _vibrator;
        private static AndroidJavaClass _vibrationEffectClass;
        private static int _sdkVersion = -1;

        private static void InitializeAndroid()
        {
            if (_vibrator == null)
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    _vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                }
            }

            if (_vibrationEffectClass == null)
            {
                _vibrationEffectClass = new AndroidJavaClass("android.os.VibrationEffect");
            }

            if (_sdkVersion == -1)
            {
                using (var version = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    _sdkVersion = version.GetStatic<int>("SDK_INT");
                }
            }
        }

        private static void VibrateAndroid(long milliseconds, int amplitude)
        {
            InitializeAndroid();

            if (_vibrator != null)
            {
                if (_sdkVersion >= 26) // Android 8.0+
                {
                    try 
                    {
                        var effect = _vibrationEffectClass.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, amplitude);
                        _vibrator.Call("vibrate", effect);
                    }
                    catch
                    {
                        _vibrator.Call("vibrate", milliseconds);
                    }
                }
                else
                {
                    _vibrator.Call("vibrate", milliseconds);
                }
            }
        }

        private static void VibratePredefined(int effectId)
        {
            InitializeAndroid();
            if (_vibrator != null)
            {
                try
                {
                    var effect = _vibrationEffectClass.CallStatic<AndroidJavaObject>("createPredefined", effectId);
                    _vibrator.Call("vibrate", effect);
                }
                catch
                {
                    // Fallback
                    VibrateAndroid(30, 150); 
                }
            }
        }
#endif

        public static void Trigger(HapticType type)
        {
#if UNITY_EDITOR
            // Debug.Log($"[BeeStation.Haptic] Trigger: {type}");
#elif UNITY_IOS
            switch (type)
            {
                case HapticType.Light: _HapticFeedback_Light(); break;
                case HapticType.Medium: _HapticFeedback_Medium(); break;
                case HapticType.Heavy: _HapticFeedback_Heavy(); break;
                case HapticType.Selection: _HapticFeedback_Selection(); break;
            }
#elif UNITY_ANDROID
            InitializeAndroid();
            if (_sdkVersion >= 29)
            {
                switch (type)
                {
                    case HapticType.Light: 
                        VibratePredefined(2); // EFFECT_TICK
                        break;
                    case HapticType.Medium: 
                        VibratePredefined(0); // EFFECT_CLICK
                        break;
                    case HapticType.Heavy: 
                        VibratePredefined(5); // EFFECT_HEAVY_CLICK
                        break;
                    case HapticType.Selection: 
                        VibratePredefined(2); // EFFECT_TICK
                        break;
                }
            }
            else
            {
                switch (type)
                {
                    case HapticType.Light: VibrateAndroid(20, 50); break;
                    case HapticType.Medium: VibrateAndroid(30, 150); break;
                    case HapticType.Heavy: VibrateAndroid(50, 200); break;
                    case HapticType.Selection: VibrateAndroid(10, 50); break;
                }
            }
#endif
        }
    }
}
