using System.Linq;
using System.Reflection;
using EFT.InputSystem;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Patching;

namespace AutoRun
{
    public class KeyBindsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(InputManager), nameof(InputManager.UpdateBindings));
        }

        [PatchPostfix]
        public static void Postfix(Il2CppReferenceArray<AxisGroup> settingsAxisGroups)
        {
            var axisPairs = settingsAxisGroups.Where(g => g.axisName == EAxis.MoveY).SelectMany(g => g.pairs);
            Plugin.ForwardKeys = axisPairs.SelectMany(pairs => pairs.positive.keyCode).ToList();
            Plugin.BackwardKeys = axisPairs.SelectMany(pairs => pairs.negative.keyCode).ToList();
        }
    }
}
