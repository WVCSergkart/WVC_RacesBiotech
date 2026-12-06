using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_Energyshifter_Regen : Gene_Energyshifter_SubGene
	{

		public override void TickInterval(int delta)
		{
			if (pawn.IsHashIntervalTick(1511, delta))
			{
				HealingUtility.Regeneration(pawn, 100, 1511);
			}
		}

	}

}
