using System.Linq;
using Verse;

namespace WVC_XenotypesAndGenes
{
	// =====================================

	public class Gene_Duplicator_DeathChain : Gene_DuplicatorSubGene
	{

		public override void Notify_PawnDied(DamageInfo? dinfo, Hediff culprit = null)
		{
			if (!Active || Duplicator == null)
			{
				return;
			}
			Duplicator.Notify_GenesRecache(null);
			foreach (Pawn dupe in Duplicator.PawnDuplicates_WithSource.ToList())
			{
				dupe.Kill();
			}
		}

	}

}
