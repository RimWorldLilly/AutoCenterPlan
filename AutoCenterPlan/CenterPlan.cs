using System;
using RimWorld;
using Verse;

namespace AutoCenterPlan
{
	// Token: 0x02000004 RID: 4
	public static class CenterPlan
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002078 File Offset: 0x00000278
		public static MarkResult Mark(Map map, bool replaceExisting)
		{
			if (map == null || map.planManager == null || map.mapDrawer == null || map.Size.x <= 0 || map.Size.z <= 0)
			{
				return MarkResult.Unavailable;
			}
			IntVec3 center = map.Center;
			ColorDef namedSilentFail = DefDatabase<ColorDef>.GetNamedSilentFail("PlanRed");
			if (namedSilentFail == null || !center.InBounds(map))
			{
				return MarkResult.Unavailable;
			}
			Plan plan = map.planManager.PlanAt(center);
			if (plan != null && plan.Color == namedSilentFail)
			{
				if (replaceExisting && plan.Hidden)
				{
					plan.Hidden = false;
				}
				return MarkResult.AlreadyPresent;
			}
			if (plan != null && !replaceExisting)
			{
				return MarkResult.Occupied;
			}
			if (plan != null)
			{
				plan.RemoveCell(center);
				if (plan.CellCount > 0)
				{
					plan.CheckContiguous();
				}
			}
			new Plan(namedSilentFail, map.planManager)
			{
				RenamableLabel = "ACP_PlanLabel".Translate()
			}.AddCell(center);
			return MarkResult.Created;
		}
	}
}
