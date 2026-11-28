using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace AutoCenterPlan
{
	// Token: 0x02000006 RID: 6
	public sealed class Designator_CenterPlan : Designator
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000021B0 File Offset: 0x000003B0
		public Designator_CenterPlan()
		{
			this.defaultLabel = "ACP_Button".Translate();
			this.defaultDesc = "ACP_Description".Translate();
			this.icon = ContentFinder<Texture2D>.Get("UI/Designators/PlanOn", true);
			this.isOrder = true;
			this.useMouseIcon = false;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000220C File Offset: 0x0000040C
		public override Color IconDrawColor
		{
			get
			{
				return new Color(0.95f, 0.45f, 0.45f);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002222 File Offset: 0x00000422
		public override AcceptanceReport CanDesignateCell(IntVec3 cell)
		{
			return false;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000222C File Offset: 0x0000042C
		public override void ProcessInput(Event ev)
		{
			if (!base.CheckCanInteract())
			{
				return;
			}
			Map currentMap = Find.CurrentMap;
			if (CenterPlan.Mark(currentMap, true) == MarkResult.Unavailable)
			{
				Messages.Message("ACP_Unavailable".Translate(), MessageTypeDefOf.RejectInput, false);
				return;
			}
			Find.DesignatorManager.Deselect();
			CameraJumper.TryJump(currentMap.Center, currentMap, CameraJumper.MovementMode.Pan);
			SoundDefOf.Designate_PlanAdd.PlayOneShotOnCamera(null);
			Messages.Message("ACP_Marked".Translate(currentMap.Size.x, currentMap.Size.z, currentMap.Center.x, currentMap.Center.z), MessageTypeDefOf.TaskCompletion, false);
		}
	}
}
