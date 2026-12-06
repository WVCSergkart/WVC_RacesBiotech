using System.Collections.Generic;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_FleshmassImmunity : Gene_AddOrRemoveHediff
	{

		private List<HediffDef> immunizedHediffs;
		public List<HediffDef> ImmunizedHediffs => immunizedHediffs;

		public void ImmunizeHediff(HediffDef hediffDef)
		{
			if (immunizedHediffs == null)
			{
				immunizedHediffs = new();
			}
			//if (!immunizedHediffs.Contains(hediffDef))
			//{
			//	immunizedHediffs.Add(hediffDef);
			//}
			immunizedHediffs.AddSafe(hediffDef);
		}

		private void ResetSubHediffs()
		{
			foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
			{
				if (hediff is Hediff_FleshmassImmunity fleshmass)
				{
					fleshmass.Reset();
				}
			}
		}

		//private int nextTick = 6000;

		//public override void PostAdd()
		//{
		//	base.PostAdd();
		//	nextTick = 6000;
		//}

		public override void TickInterval(int delta)
		{
			base.TickInterval(delta);
			//if (GeneResourceUtility.CanTick(ref nextTick, 66966, delta))
			//{
			//	TryImmunizeNewHediffs();
			//}
			if (pawn.IsHashIntervalTick(66966, delta))
			{
				TryImmunizeNewHediffs();
			}
		}

		public override IEnumerable<Gizmo> GetGizmos()
		{
			if (DebugSettings.ShowDevGizmos)
			{
				yield return new Command_Action
				{
					defaultLabel = "DEV: TryImmunizeNewHediffs",
					action = delegate
					{
						TryImmunizeNewHediffs();
					}
				};
			}
		}

		public void TryImmunizeNewHediffs()
		{
			foreach (Hediff hediff in pawn.health.hediffSet.hediffs)
			{
				HediffComp_Immunizable hediffComp_Immunizable = hediff.TryGetComp<HediffComp_Immunizable>();
				if (hediffComp_Immunizable != null && hediffComp_Immunizable is not HediffComp_ImmunizableToxic)
				{
					ImmunizeHediff(hediff.def);
					ImmunityRecord immunityRecord = base.pawn.health?.immunity?.GetImmunityRecord(hediff.def);
					if (immunityRecord != null && immunityRecord.immunity < 0.9f)
					{
						immunityRecord.immunity = 0.9f;
					}
				}
			}
			ResetSubHediffs();
		}

		public override void ExposeData()
		{
			base.ExposeData();
			//Scribe_Values.Look(ref nextTick, "nextTick", -1);
			Scribe_Collections.Look(ref immunizedHediffs, "immunizedHediffs", LookMode.Def);
			if (Scribe.mode == LoadSaveMode.LoadingVars && immunizedHediffs != null && immunizedHediffs.RemoveAll((HediffDef x) => x == null) > 0)
			{
				Log.Warning("Removed null hediffDef(s)");
			}
		}

	}

	//public class Gene_SpaceBreathless : XaG_Gene
	//{

	//	public override bool Active
	//	{
	//		get
	//		{
	//			if (pawn.Ac)
	//			{

	//			}
	//			return base.Active;
	//		}
	//	}
	//}

}
