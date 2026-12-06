using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace WVC_XenotypesAndGenes
{

	public class Gene_ShapeshifterDependant : XaG_Gene, IGeneShapeshifter_SubGene
	{

		//public GeneExtension_Giver Giver => def?.GetModExtension<GeneExtension_Giver>();

		[Obsolete]
		public virtual bool DisableGenesRegrowing => false;

		[Obsolete]
		public virtual List<GeneDef> PreservedGeneDefs => null;

		//private GeneExtension_Giver cachedGeneExtension;
		//public GeneExtension_Giver Giver
		//{
		//	get
		//	{
		//		if (cachedGeneExtension == null)
		//		{
		//			cachedGeneExtension = def.GetModExtension<GeneExtension_Giver>();
		//		}
		//		return cachedGeneExtension;
		//	}
		//}

		[Unsaved(false)]
		private Gene_Shapeshifter cachedShapeshifterGene;

		public Gene_Shapeshifter Shapeshifter
		{
			get
			{
				if (cachedShapeshifterGene == null || !cachedShapeshifterGene.Active)
				{
					cachedShapeshifterGene = pawn?.genes?.GetFirstGeneOfType<Gene_Shapeshifter>();
				}
				return cachedShapeshifterGene;
			}
		}

		public override void TickInterval(int delta)
		{

		}

		public virtual void Notify_PreShapeshift(Gene_Shapeshifter shapeshiftGene)
		{

		}

		public virtual void Notify_PostShapeshift(Gene_Shapeshifter newShapeshiftGene)
		{

		}

		// public override void PostRemove()
		// {
		// base.PostRemove();
		// HediffUtility.Notify_GeneRemoved(this, pawn);
		// }

	}

	[Obsolete]
	public class Gene_Shapeshifter_PreservedGenes : Gene_ShapeshifterDependant
	{

		private List<GeneDef> cachedPreservedGenes;

		[Obsolete]
		public override List<GeneDef> PreservedGeneDefs
		{
			get
			{
				if (cachedPreservedGenes == null)
				{
					List<GeneDef> newList = new();
					newList.Add(def);
					if (Extension_Giver.geneDefs != null)
					{
						foreach (GeneDef item in Extension_Giver.geneDefs)
						{
							if (!newList.Contains(item))
							{
								newList.Add(item);
							}
						}
					}
					cachedPreservedGenes = newList;
				}
				return cachedPreservedGenes;
			}
		}

	}

	[Obsolete]
	public class Gene_PostShapeshift_Recovery : Gene_ShapeshifterDependant
	{
		[Obsolete]
		public override bool DisableGenesRegrowing => true;

	}

	public class Gene_PostShapeshift_Regeneration : Gene_ShapeshifterDependant
	{

		public override void Notify_PreShapeshift(Gene_Shapeshifter shapeshiftGene)
		{
			HealingUtility.RemoveAllRemovableBadHediffs(pawn);
		}

	}

	public class Gene_PostShapeshift_GiveHediff : Gene_ShapeshifterDependant
	{

		public override void Notify_PostShapeshift(Gene_Shapeshifter newShapeshiftGene)
		{
			Hediff hediff = HediffMaker.MakeHediff(Extension_Giver.hediffDefName, pawn);
			HediffComp_Disappears hediffComp_Disappears = hediff.TryGetComp<HediffComp_Disappears>();
			if (hediffComp_Disappears != null)
			{
				hediffComp_Disappears.ticksToDisappear = Extension_Giver.intervalRange.RandomInRange;
			}
			pawn.health.AddHediff(hediff);
		}

	}

	public class Gene_Shapeshift_TrueForm : Gene_ShapeshifterDependant
	{



	}

	public class Gene_PostShapeshift_Scarred : Gene_ShapeshifterDependant
	{

		public override void PostAdd()
		{
			base.PostAdd();
			if (ModsUtility.GameNotStarted())
			{
				Scarify();
			}
		}

		public void Scarify()
		{
			if (!ModLister.CheckIdeology("Scarification"))
			{
				return;
			}
			int currentTry = 0;
			while (pawn.health.hediffSet.GetHediffCount(HediffDefOf.Scarification) < 5)
			{
				Gene_Scarifier.Scarify(pawn);
				currentTry++;
				if (currentTry > 8)
				{
					break;
				}
			}
		}

		public override void Notify_PreShapeshift(Gene_Shapeshifter shapeshiftGene)
		{
			if (!ModLister.CheckIdeology("Scarification"))
			{
				return;
			}
			// List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
			// for (int num = 0; num < hediffs.Count; num++)
			// {
			// if (hediffs[num].def != HediffDefOf.Scarification)
			// {
			// continue;
			// }
			// pawn.health.RemoveHediff(hediffs[num]);
			// }
			foreach (Hediff hediff in pawn.health.hediffSet.hediffs.ToList())
			{
				if (hediff.def != HediffDefOf.Scarification)
				{
					continue;
				}
				pawn.health.RemoveHediff(hediff);
			}
		}

		public override void Notify_PostShapeshift(Gene_Shapeshifter newShapeshiftGene)
		{
			Scarify();
		}

	}

	public class Gene_Shapeshift_Remote : Gene_ShapeshifterDependant, IGeneRemoteControl, IGeneWithEffects
	{

		public virtual string RemoteActionName => "ERROR";

		public virtual TaggedString RemoteActionDesc => "ERROR";

		public virtual void RemoteControl_Action(Dialog_GenesSettings genesSettings)
		{

		}

		public virtual bool RemoteControl_Hide => !Active;

		public virtual bool RemoteControl_Enabled
		{
			get
			{
				return enabled;
			}
			set
			{
				enabled = value;
				remoteControllerCached = false;
			}
		}

		public override void PostRemove()
		{
			base.PostRemove();
			XaG_UiUtility.SetAllRemoteControllersTo(pawn);
		}

		public bool enabled = true;
		public bool remoteControllerCached = false;

		public virtual void RemoteControl_Recache()
		{
			XaG_UiUtility.RecacheRemoteController(pawn, ref remoteControllerCached, ref enabled);
		}

		public override IEnumerable<Gizmo> GetGizmos()
		{
			if (enabled)
			{
				yield return XaG_UiUtility.GetRemoteControllerGizmo(pawn, remoteControllerCached, this);
			}
		}

		public virtual void DoEffects()
		{
			if (pawn.Map == null)
			{
				return;
			}
			EffectsUtility.DoShapeshiftEffects_OnPawn(pawn);
		}

		public void DoEffects(Pawn pawn)
		{
			DoEffects();
		}

	}

}
