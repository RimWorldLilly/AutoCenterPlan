using System;
using HarmonyLib;
using Verse;

namespace AutoCenterPlan
{
	// Token: 0x02000002 RID: 2
	public sealed class AutoCenterPlanMod : Mod
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public AutoCenterPlanMod(ModContentPack content) : base(content)
		{
			new Harmony("local.autocenterplan").PatchAll(typeof(AutoCenterPlanMod).Assembly);
		}
	}
}
