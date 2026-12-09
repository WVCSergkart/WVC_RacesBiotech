using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace WVC_XenotypesAndGenes
{

	public class Gene_Fleshmind : Gene_Hivemind_Drone
	{

		private static List<Pawn> cachedPawns;
		public static List<Pawn> FleshmindPawns
		{
			get
			{
				if (cachedPawns == null)
				{
					cachedPawns = HivemindUtility.HivemindPawns.Where(pawn => pawn.genes?.GetFirstGeneOfType<Gene_Fleshmind>() != null).ToList();
				}
				return cachedPawns;
			}
		}

		private static int nextTick;

		public override void PostAdd()
		{
			base.PostAdd();
			ResetCache();
		}

		public override void PostRemove()
		{
			base.PostRemove();
			ResetCache();
		}

		public static void ResetCache()
		{
			nextTick = 0;
			cachedPawns = null;
		}

		//public override void Notify_GenesRecache(Gene changedGene)
		//{
		//	base.Notify_GenesRecache(changedGene);
		//	ResetCache();
		//}

		public override void Notify_Override()
		{
			base.Notify_Override();
			ResetCache();
		}

		public override void Notify_OverriddenBy(Gene overriddenBy)
		{
			base.Notify_OverriddenBy(overriddenBy);
			ResetCache();
		}

		public override void TickInterval(int delta)
		{
			base.TickInterval(delta);
			if (pawn.IsHashIntervalTick(2500, delta))
			{
				TrySync();
			}
		}

		public void TrySync()
		{
			try
			{
				int ticksGame = Find.TickManager.TicksGame;
				if (ticksGame < nextTick)
				{
					return;
				}
				Gene_HiveMind_Skills.SyncSkills(FleshmindPawns);
				nextTick = ticksGame + 5000;
			}
			catch (Exception arg)
			{
				Log.Error("Failed quic sync. Reason: " + arg.Message);
				nextTick = 15000;
			}
		}

		public override void ExposeData()
		{
			base.ExposeData();
			if (Scribe.mode == LoadSaveMode.PostLoadInit)
			{
				ResetCache();
			}
		}

	}

}
