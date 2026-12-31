using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace RimdroidCompatFixes
{
    [StaticConstructorOnStartup]
    public static class RimdroidCompatInit
    {
        static RimdroidCompatInit()
        {
            var harmony = new Harmony("local.rimdroid.compatfixes");
            try
            {
                // Safely wrap Assembly.GetTypes() to prevent ReflectionTypeLoadException
                // when MeleeAnim or other mods scan RimWorldWaylith.PrepatcherCompat.
                var getTypesMethod = AccessTools.Method(typeof(Assembly), nameof(Assembly.GetTypes));
                if (getTypesMethod != null)
                {
                    var finalizer = new HarmonyMethod(typeof(SafeTypeLoader), nameof(SafeTypeLoader.GetTypesFinalizer));
                    harmony.Patch(getTypesMethod, finalizer: finalizer);
                }

                Log.Message("[RimdroidCompatFixes] Applied safe Assembly.GetTypes() finalizer for Waylith/Rimdroid.");
            }
            catch (Exception ex)
            {
                Log.Warning($"[RimdroidCompatFixes] Failed to apply compatibility patch: {ex.Message}");
            }
        }
    }

    public static class SafeTypeLoader
    {
        /// <summary>
        /// Harmony finalizer for Assembly.GetTypes().
        /// If a ReflectionTypeLoadException is thrown (e.g. by RimWorldWaylith.PrepatcherCompat),
        /// returns only the types that loaded cleanly instead of crashing the caller.
        /// </summary>
        public static Exception GetTypesFinalizer(Exception __exception, ref Type[] __result)
        {
            if (__exception is ReflectionTypeLoadException rtle)
            {
                __result = rtle.Types?.Where(t => t != null).ToArray() ?? Array.Empty<Type>();
                return null; // Suppress exception
            }
            return __exception;
        }
    }
}
