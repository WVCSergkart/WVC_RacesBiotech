using RimWorld;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_FleshmassHeart : Gene_FleshmassNucleus
	{

		public override void DropPostDeathSpawn(Map mapHeld, IntVec3 positionHeld)
		{
			PawnKindDef fingerspike = PawnKindDefOf.Fingerspike;
			if (pawn.BodySize >= 1f)
			{
				fingerspike = PawnKindDefOf.Toughspike;
			}
			if (GenDrop.TryDropSpawn(PawnGenerator.GeneratePawn(new PawnGenerationRequest(fingerspike, Faction.OfEntities)), positionHeld, mapHeld, ThingPlaceMode.Near, out _))
			{
				FleshbeastUtility.MeatSplatter(3, positionHeld, mapHeld, FleshbeastUtility.MeatExplosionSize.Large);
			}
		}

	}

}
