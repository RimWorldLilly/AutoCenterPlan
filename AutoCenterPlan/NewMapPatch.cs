using System;
using HarmonyLib;
using Verse;

namespace AutoCenterPlan
{
	// Token: 0x02000005 RID: 5
	[HarmonyPatch(typeof(MapGenerator), "GenerateMap")]
	public static class NewMapPatch
	{
		// Token: 0x06000003 RID: 3 RVA: 0x0000214C File Offset: 0x0000034C
		[HarmonyPostfix]
		public static void Postfix(Map __result)
		{
			if (__result == null || Current.Game == null || !Current.Game.Maps.Contains(__result))
			{
				return;
			}
			try
			{
				CenterPlan.Mark(__result, false);
			}
			catch (Exception ex)
			{
				string str = "[Auto Center Plan] Could not mark the new map: ";
				Exception ex2 = ex;
				Log.Warning(str + ((ex2 != null) ? ex2.ToString() : null));
			}
		}
	}
}
