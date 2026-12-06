using RimWorld;
using RimWorld.Planet;
using System;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_Energyshifter_SubGene : Gene_Disconnectable, IGeneRecacheable
	{

		public static XaG_GameComponent GameComponent => StaticCollectionsClass.GameComponent;

		public override bool Active
		{
			get
			{
				if (base.Active)
				{
					return Energyshifter != null;
				}
				return false;
			}
		}

		[Unsaved(false)]
		private Gene_Energyshifter cachedShapeshifterGene;
		public Gene_Energyshifter Energyshifter
		{
			get
			{
				if (cachedShapeshifterGene == null || !cachedShapeshifterGene.Active)
				{
					bool isDisable = Disabled;
					Disabled = true;
					cachedShapeshifterGene = pawn?.genes?.GetFirstGeneOfType<Gene_Energyshifter>();
					Disabled = isDisable;
				}
				return cachedShapeshifterGene;
			}
		}

		public override Type MasterClass => typeof(Gene_Energyshifter);

		public override void UpdateCache()
		{
			base.UpdateCache();
			Energyshifter?.UpdateCache();
		}

		public override void TickInterval(int delta)
		{

		}

		public virtual void Notify_GenesRecache(Gene changedGene)
		{
			cachedShapeshifterGene = null;
		}

	}

}
