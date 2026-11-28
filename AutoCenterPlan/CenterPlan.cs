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
			ColorDef namedSilentFail = DefDatabase<ColorDef>.GetNamedSilentFail("PlanRed");
			if (namedSilentFail == null)
			{
				return MarkResult.Unavailable;
			}

			// Odd dimensions use the single center cell; even dimensions use
			// the two cells straddling the center on that axis.
			int xMin = (map.Size.x - 1) / 2;
			int xMax = map.Size.x / 2;
			int zMin = (map.Size.z - 1) / 2;
			int zMax = map.Size.z / 2;

			// Collect the cross cells without adding the intersection twice.
			System.Collections.Generic.List<IntVec3> cells = new System.Collections.Generic.List<IntVec3>();
			for (int x = xMin; x <= xMax; x++)
			{
				for (int z = 0; z < map.Size.z; z++)
				{
					cells.Add(new IntVec3(x, 0, z));
				}
			}
			for (int z = zMin; z <= zMax; z++)
			{
				for (int x = 0; x < map.Size.x; x++)
				{
					if (x < xMin || x > xMax)
					{
						cells.Add(new IntVec3(x, 0, z));
					}
				}
			}

			bool alreadyMarked = true;
			foreach (IntVec3 cell in cells)
			{
				Plan existing = map.planManager.PlanAt(cell);
				if (existing == null || existing.Color != namedSilentFail)
				{
					alreadyMarked = false;
				}
				if (existing != null && existing.Color != namedSilentFail && !replaceExisting)
				{
					return MarkResult.Occupied;
				}
			}
			if (alreadyMarked)
			{
				foreach (IntVec3 cell in cells)
				{
					Plan existing = map.planManager.PlanAt(cell);
					if (existing != null && existing.Hidden)
					{
						existing.Hidden = false;
					}
				}
				return MarkResult.AlreadyPresent;
			}

			if (replaceExisting)
			{
				foreach (IntVec3 cell in cells)
				{
					Plan existing = map.planManager.PlanAt(cell);
					if (existing != null)
					{
						existing.RemoveCell(cell);
						if (existing.CellCount > 0)
						{
							existing.CheckContiguous();
						}
					}
				}
			}

			Plan crossPlan = new Plan(namedSilentFail, map.planManager)
			{
				RenamableLabel = "ACP_PlanLabel".Translate()
			};
			foreach (IntVec3 cell in cells)
			{
				crossPlan.AddCell(cell);
			}
			return MarkResult.Created;
		}
	}
}
