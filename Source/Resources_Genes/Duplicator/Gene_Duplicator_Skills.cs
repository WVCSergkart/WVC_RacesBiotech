using Verse;

namespace WVC_XenotypesAndGenes
{
	// =====================================

	public class Gene_Duplicator_Skills : Gene_Duplicator_MeSource
	{

		public override void TickInterval(int delta)
		{
			if (!pawn.IsHashIntervalTick(60912, delta))
			{
				return;
			}
			DoSync();
		}

		public void DoSync()
		{
			if (Duplicator == null)
			{
				return;
			}
			Gene_HiveMind_Skills.SyncSkills(Duplicator.PawnDuplicates_WithSource);
		}

	}

}
