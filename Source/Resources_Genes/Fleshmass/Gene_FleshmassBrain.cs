using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_FleshmassBrain : Gene_AutoResearch
	{

		public override void TickInterval(int delta)
		{
			if (pawn.IsHashIntervalTick(3333, delta))
			{
				DoResearch(3333);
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
