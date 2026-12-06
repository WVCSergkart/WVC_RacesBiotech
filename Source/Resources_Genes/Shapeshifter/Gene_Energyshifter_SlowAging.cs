namespace WVC_XenotypesAndGenes
{
	public class Gene_Energyshifter_SlowAging : Gene_Energyshifter_SubGene
	{

		public override void PostAdd()
		{
			base.PostAdd();
			Gene_ElfAging.SetupChronoAge(pawn, this);
		}

	}

}
