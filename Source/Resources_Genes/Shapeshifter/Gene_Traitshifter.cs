using RimWorld;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_Traitshifter : Gene_Shapeshift_Remote
	{

		public override string RemoteActionName => "WVC_XaG_Traitshifter_Label".Translate();

		public override TaggedString RemoteActionDesc => "WVC_XaG_Traitshifter_Desc".Translate();

		public override void RemoteControl_Action(Dialog_GenesSettings genesSettings)
		{
			if (!GeneResourceUtility.CanDo_ShifterGeneticStuff(pawn))
			{
				return;
			}
			Find.WindowStack.Add(new Dialog_Traitshifter(this));
			genesSettings.Close();
		}

	}

}
