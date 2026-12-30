using System.Reflection;
using EFT.InputSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace AutoRun
{
    public class AutoRunPatch : ModulePatch
    {
        private static bool Autorunning = false;
        private static bool CanChange = true;

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InputKey), nameof(InputKey.Update));
        }

        [PatchPrefix]
        public static bool Prefix(InputKey __instance)
        {
            bool forwardsKey = Plugin.ForwardKeys.Contains(__instance.Key);
            bool backwardsKey = !forwardsKey && Plugin.BackwardKeys.Contains(__instance.Key);

            if (!forwardsKey && !backwardsKey)
            {
                return true;
            }

            // This update method is called for every key - so it can be called multiple times in a frame depending on the number of forwards and backwards keys
            // Once it's set, don't let it change again until the keybind is not pressed
            if (Settings.AutoRunKeyBind.Value.IsDown() && CanChange)
            {
                Autorunning = !Autorunning;
                CanChange = false;
            }

            bool actuallyPressed = Input.GetKey(__instance.Key);

            // If the normal move keybind and autorun keybind overlap, you might cancel the autorun as you press it
            // So wait until the autorun key is no longer pressed before the normal key can cancel it
            if (!Settings.AutoRunKeyBind.Value.IsPressed())
            {
                CanChange = true;
                if (actuallyPressed)
                {
                    Autorunning = false;
                }
            }

            // Unless autorun is holding this key down, the normal update does the right thing
            if (!forwardsKey || !Autorunning || actuallyPressed)
            {
                return true;
            }

            // Same transitions as the "pressed" row of InputManager.UpdateInputMatrix, which is a 2D array and not usable through Il2CppInterop
            __instance.Press = __instance.Press is EKeyPress.Down or EKeyPress.Hold ? EKeyPress.Hold : EKeyPress.Down;
            return false;
        }
    }
}
