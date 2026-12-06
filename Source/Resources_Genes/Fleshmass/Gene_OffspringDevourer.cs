using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_OffspringDevourer : XaG_Gene, IGenePregnantHuman
	{

		public bool Notify_CustomPregnancy(Hediff_Pregnant pregnancy)
		{
			pawn.health.RemoveHediff(pregnancy);
			pawn.genes?.GetFirstGeneOfType<Gene_FleshmassNucleus>()?.TryGiveMutation();
			return true;
		}

		public void Notify_PregnancyStarted(Hediff_Pregnant pregnancy)
		{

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
