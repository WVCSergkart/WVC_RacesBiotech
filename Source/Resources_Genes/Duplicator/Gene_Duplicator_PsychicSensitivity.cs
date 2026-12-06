using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_Duplicator_PsychicSensitivity : Gene_Duplicator_HediffGiver
	{

		private Hediff_Duplicator_PsychicSensitivity cachedDuplicatorHediff;
		public Hediff_Duplicator_PsychicSensitivity Hediff
		{
			get
			{
				if (cachedDuplicatorHediff == null)
				{
					cachedDuplicatorHediff = pawn.health?.hediffSet?.GetFirstHediff<Hediff_Duplicator_PsychicSensitivity>();
				}
				return cachedDuplicatorHediff;
			}
		}

		public override void Notify_DuplicateCreated(Pawn newDupe)
		{
			Hediff?.Recache();
		}

	}

}
