using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_FleshmassArmor : XaG_Gene
	{

		public override void TickInterval(int delta)
		{
			if (pawn.IsHashIntervalTick(16333, delta))
			{
				DoApparelDamage(16333);
			}
		}

		public void DoApparelDamage(int tick)
		{
			List<Apparel> apparels = pawn.apparel.WornApparel.Where((apparel) => apparel.def.apparel.countsAsClothingForNudity && apparel.def.useHitPoints).ToList();
			bool spaceFlag = pawn.InSpace();
			foreach (Apparel apparel in apparels)
			{
				apparel.HitPoints = Mathf.Clamp(apparel.HitPoints - (tick / apparels.Count / 1500 / (spaceFlag ? 10 : 1)), 1, apparel.MaxHitPoints);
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
