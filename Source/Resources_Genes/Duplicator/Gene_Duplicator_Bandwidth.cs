using RimWorld;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_Duplicator_Bandwidth : Gene_Duplicator_HediffGiver
	{

		public float TotalBandwidth
		{
			get
			{
				if (Duplicator == null)
				{
					return 0f;
				}
				float bandwidth = 0f;
				foreach (Pawn item in Duplicator.PawnDuplicates)
				{
					HediffUtility.TryRemoveHediff(Extension_Giver.dupeHediffDef, item);
					bandwidth += item.GetStatValue(StatDefOf.MechBandwidth);
					HediffUtility.TryAddHediff(Extension_Giver.dupeHediffDef, item, def);
				}
				return bandwidth;
			}
		}

		//private Hediff_DuplicatorBandwidth cachedDuplicatorHediff;
		//public Hediff_DuplicatorBandwidth Hediff
		//{
		//    get
		//    {
		//        if (cachedDuplicatorHediff == null)
		//        {
		//            cachedDuplicatorHediff = pawn.health?.hediffSet?.GetFirstHediff<Hediff_DuplicatorBandwidth>();
		//        }
		//        return cachedDuplicatorHediff;
		//    }
		//}

		//public override void Notify_DuplicateCreated(Pawn newDupe)
		//{
		//    Hediff?.Recache();
		//}

	}

}
