using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_SelfDevourStomach : XaG_Gene
	{

		private int nextTick = 7539;

		public override void PostAdd()
		{
			base.PostAdd();
			nextTick = 7539;
		}

		public override void TickInterval(int delta)
		{
			if (!GeneResourceUtility.CanTick(ref nextTick, 8678, delta))
			{
				return;
			}
			if (pawn.Faction != Faction.OfPlayer)
			{
				//GeneResourceUtility.OffsetNeedFood(pawn, 1f, true);
				return;
			}
			if (!pawn.TryGetNeedFood(out Need_Food food))
			{
				return;
			}
			if (food.CurLevelPercentage > 0.05f)
			{
				return;
			}
			DevourPart();
		}

		private void DevourPart()
		{
			GeneResourceUtility.OffsetNeedFood(pawn, GetNutritionFromPawn(pawn, true, def.label), false);
			HediffUtility.MutationMeatSplatter(pawn);
		}

		public static float GetNutritionFromPawn(Pawn pawn, bool applyDigestion, string geneDef)
		{
			//(from x in pawn.health.hediffSet.GetNotMissingParts()
			// where !x.def.conceptual && x != pawn.RaceProps.body.corePart && x.def.canSuggestAmputation && !pawn.health.hediffSet.HasDirectlyAddedPartFor(x)
			// select x).TryRandomElement(out var result);
			float bodyPartNutrition = 0f;
			if (pawn.health.hediffSet.GetNotMissingParts().Where((part) => !part.def.conceptual && part != pawn.RaceProps.body.corePart && part.def.canSuggestAmputation && !pawn.health.hediffSet.HasDirectlyAddedPartFor(part)).TryRandomElement(out BodyPartRecord bodyPart))
			{
				float currentCorpseNutrition = (pawn.GetStatValue(StatDefOf.MeatAmount) * 0.1f * (pawn.GetStatValue(StatDefOf.RawNutritionFactor) + pawn.GetStatValue(StatDefOf.MaxNutrition))) / pawn.health.summaryHealth.SummaryHealthPercent;
				bodyPartNutrition = FoodUtility.GetBodyPartNutrition(currentCorpseNutrition, pawn, bodyPart);
				if (applyDigestion)
				{
					Hediff_MissingPart hediff_MissingPart = (Hediff_MissingPart)HediffMaker.MakeHediff(HediffDefOf.MissingBodyPart, pawn, bodyPart);
					hediff_MissingPart.IsFresh = true;
					hediff_MissingPart.lastInjury = HediffDefOf.Digested;
					pawn.health.AddHediff(hediff_MissingPart);
					Messages.Message("WVC_XaG_DigestedBy".Translate(bodyPart.LabelCap, geneDef), pawn, MessageTypeDefOf.NeutralEvent, historical: false);
				}
			}
			return bodyPartNutrition;
		}

		public override IEnumerable<Gizmo> GetGizmos()
		{
			if (DebugSettings.ShowDevGizmos)
			{
				yield return new Command_Action
				{
					defaultLabel = "DEV: SelfDevour",
					action = delegate
					{
						DevourPart();
					}
				};
			}
		}

		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Values.Look(ref nextTick, "nextTick", -1);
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
