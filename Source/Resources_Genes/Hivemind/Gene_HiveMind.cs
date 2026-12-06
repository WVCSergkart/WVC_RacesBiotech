using System.Collections.Generic;
using Verse;

namespace WVC_XenotypesAndGenes
{

	public class Gene_Hivemind_Drone : XaG_Gene, IGeneOverriddenBy, IGeneHivemind, IGeneRecacheable
	{

		public static List<Pawn> Hivemind => HivemindUtility.HivemindPawns;
		public static float PsyFactor => HivemindUtility.PsychicSensitivity;
		public static XaG_GameComponent GameComponent => StaticCollectionsClass.GameComponent;

		public override void PostAdd()
		{
			base.PostAdd();
			ResetCollection();
			GameComponent.UpdHivemindCache(pawn);
		}

		public virtual void ResetCollection()
		{
			if (!HivemindUtility.SuitableForHivemind(pawn))
			{
				return;
			}
			HivemindUtility.ResetCollection();
		}

		public override void TickInterval(int delta)
		{

		}

		public virtual void Notify_OverriddenBy(Gene overriddenBy)
		{
			ResetCollection();
		}

		public virtual void Notify_Override()
		{
			ResetCollection();
		}

		public override void PostRemove()
		{
			base.PostRemove();
			ResetCollection();
		}

		public virtual void Notify_GenesRecache(Gene changedGene)
		{
			ResetCollection();
		}

		public override void ExposeData()
		{
			base.ExposeData();
			if (Scribe.mode == LoadSaveMode.PostLoadInit)
			{
				GameComponent.UpdHivemindCache(pawn);
			}
		}

	}

	public class Gene_Hivemind : Gene_Hivemind_Drone
	{

		public int nextTick = 2000;

		//public float PsyFactor => pawn.GetStatValue(StatDefOf.PsychicSensitivity);

		public override void PostAdd()
		{
			base.PostAdd();
			if (ModsUtility.GameStarted())
			{
				HivemindUtility.ResetTick(ref nextTick);
			}
		}

		public override void TickInterval(int delta)
		{
			nextTick -= delta;
			if (nextTick > 0)
			{
				return;
			}
			HivemindUtility.ResetTick(ref nextTick);
			if (!HivemindUtility.SuitableForHivemind(pawn))
			{
				return;
			}
			UpdGeneSync();
		}

		public virtual void UpdGeneSync()
		{

		}

		public override IEnumerable<Gizmo> GetGizmos()
		{
			if (DebugSettings.ShowDevGizmos)
			{
				yield return new Command_Action
				{
					defaultLabel = "DEV: SyncHive",
					action = delegate
					{
						UpdGeneSync();
					}
				};
			}
		}

		//public override void ResetCollection()
		//{
		//    base.ResetCollection();
		//    if (MiscUtility.GameStarted() && pawn.InHivemind())
		//    {
		//        SyncHive();
		//    }
		//}

		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Values.Look(ref nextTick, "nextTick", 1200);
		}

	}

}
