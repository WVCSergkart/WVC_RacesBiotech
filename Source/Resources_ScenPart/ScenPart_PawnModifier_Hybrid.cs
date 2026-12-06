// RimWorld.StatPart_Age
using RimWorld;
using System.Linq;
using Verse;

namespace WVC_XenotypesAndGenes
{

	public class ScenPart_PawnModifier_HybridXenotype : ScenPart_PawnModifier
	{

		private XenotypeDef xenotypeDef;
		public XenotypeDef XenotypeDef
		{
			get
			{
				if (xenotypeDef == null)
				{
					xenotypeDef = DefDatabase<XenotypeDef>.AllDefsListForReading.Where(def => !def.inheritable).RandomElement();
				}
				return xenotypeDef;
			}
		}

		private bool forceGermline = true;

		protected override void ModifyPawnPostGenerate(Pawn pawn, bool redressed)
		{
			if (pawn.IsHuman() && XenotypeDef != null)
			{
				bool xenogene = !forceGermline && !XenotypeDef.inheritable;
				foreach (GeneDef geneDef in XenotypeDef.genes)
				{
					if (XaG_GeneUtility.TryRemoveAllConflicts(pawn, geneDef))
					{
						pawn.genes.AddGene(geneDef, xenogene);
					}
				}
			}
			base.ModifyPawnPostGenerate(pawn, redressed);
		}

		public override void ExposeData()
		{
			base.ExposeData();
			Scribe_Defs.Look(ref xenotypeDef, "xenotypeDef");
			Scribe_Values.Look(ref forceGermline, "forceGermline", defaultValue: true);
		}

	}


}
