using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;
using static UnityEngine.GraphicsBuffer;

namespace WVC_XenotypesAndGenes
{

	public static class ReimplanterUtility
	{

		public static bool TryReimplant(Pawn caster, Pawn recipient, bool endogenes = true, bool xenogenes = true, bool extractXenogerm = true)
		{
			if (!recipient.IsHuman() || !caster.IsHuman())
			{
				return false;
			}
			QuestUtility.SendQuestTargetSignals(caster.questTags, "XenogermReimplanted", caster.Named("SUBJECT"));
			ReimplanterUtility.GeneralReimplant(caster, recipient, endogenes, xenogenes);
			if (extractXenogerm)
			{
				ExtractXenogerm(caster);
			}
			return true;
		}

		public static void RemoteReimplant(Pawn caster, Pawn recipient, bool extractXenogerm = false)
		{
			if (ReimplanterUtility.TryReimplant(caster, recipient, true, true, extractXenogerm))
			{
				if (PawnUtility.ShouldSendNotificationAbout(recipient))
				{
					int max = HediffDefOf.XenogerminationComa.CompProps<HediffCompProperties_Disappears>().disappearsAfterTicks.max;
					Find.LetterStack.ReceiveLetter("LetterLabelGenesImplanted".Translate(), "WVC_LetterTextGenesImplanted".Translate(recipient.Named("TARGET"), max.ToStringTicksToPeriod().Named("COMADURATION")), LetterDefOf.NeutralEvent, new LookTargets(recipient));
				}
			}
		}

		public static void ExtractXenogerm(Pawn pawn, int overrideDurationTicks = -1)
		{
			pawn.health.AddHediff(HediffDefOf.XenogermLossShock);
			if (GeneUtility.PawnWouldDieFromReimplanting(pawn))
			{
				SetXenotype(pawn, XenotypeDefOf.Baseliner);
			}
			Hediff hediff = HediffMaker.MakeHediff(HediffDefOf.XenogermReplicating, pawn);
			if (overrideDurationTicks > 0)
			{
				hediff.TryGetComp<HediffComp_Disappears>().ticksToDisappear = overrideDurationTicks;
			}
			pawn.health.AddHediff(hediff);
		}

		//public static bool TryGetXenogermReplicatingDuration(Pawn pawn, out HediffComp_Disappears hediffComp_Disappears)
		//{
		//	hediffComp_Disappears = null;
		//	Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.XenogermReplicating);
		//	if (firstHediffOfDef != null)
		//	{
		//		hediffComp_Disappears = firstHediffOfDef.TryGetComp<HediffComp_Disappears>();
		//		if (hediffComp_Disappears != null)
		//		{
		//			return true;
		//		}
		//	}
		//	return false;
		//}

		public static void ReduceXenogermReplicationDays(Pawn pawn, int days = 1)
		{
			ReduceXenogermReplicationTick(pawn, 60000 * days);
		}

		public static void ReduceXenogermReplicationTick(Pawn pawn, int ticks = 1)
		{
			Hediff hediff = pawn.health?.hediffSet?.GetFirstHediffOfDef(HediffDefOf.XenogermReplicating);
			if (hediff != null)
			{
				HediffComp_Disappears hediffComp_Disappears = hediff.TryGetComp<HediffComp_Disappears>();
				if (hediffComp_Disappears != null)
				{
					hediffComp_Disappears.SetDuration(hediffComp_Disappears.ticksToDisappear - ticks);
				}
			}
		}

		public static void XenogermReplicating_WithCustomDuration(Pawn pawn, IntRange durationIntervalRange)
		{
			XenogermReplicating_WithCustomDuration(pawn, durationIntervalRange, pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.XenogermReplicating));
		}

		public static void XenogermReplicating_WithCustomDuration(Pawn pawn, IntRange durationIntervalRange, Hediff xenogermReplicating)
		{
			//Hediff firstHediffOfDef = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.XenogermReplicating);
			if (xenogermReplicating != null)
			{
				HediffComp_Disappears hediffComp_Disappears = xenogermReplicating.TryGetComp<HediffComp_Disappears>();
				if (hediffComp_Disappears != null)
				{
					hediffComp_Disappears.ticksToDisappear += durationIntervalRange.RandomInRange;
				}
			}
			else
			{
				Hediff cooldownHediff = HediffMaker.MakeHediff(HediffDefOf.XenogermReplicating, pawn);
				HediffComp_Disappears hediffComp_Disappears = cooldownHediff.TryGetComp<HediffComp_Disappears>();
				if (hediffComp_Disappears != null)
				{
					hediffComp_Disappears.ticksToDisappear = durationIntervalRange.RandomInRange;
				}
				pawn.health.AddHediff(cooldownHediff);
			}
		}

		public static void SetXenotypeDirect(Pawn caster, Pawn recipient, XenotypeDef xenotypeDef = null, bool changeXenotype = true)
		{
			if (changeXenotype)
			{
				recipient.genes?.SetXenotypeDirect(caster != null ? caster.genes.Xenotype : xenotypeDef);
				recipient.genes.xenotypeName = caster?.genes.xenotypeName;
				recipient.genes.iconDef = caster?.genes.iconDef;
			}
		}

		public static void SetXenotypeDirect(Pawn pawn, XenotypeHolder xenotypeHolder, List<Gene> xenogenes, bool removeXenogenes = false)
		{
			if (xenogenes.NullOrEmpty() || !xenotypeHolder.inheritable || pawn.genes.Xenotype.inheritable || removeXenogenes)
			{
				ReimplanterUtility.SetXenotypeDirect(null, pawn, xenotypeHolder.xenotypeDef, true);
				if (!xenotypeHolder.name.NullOrEmpty() || xenotypeHolder.iconDef != null)
				{
					pawn.genes.xenotypeName = xenotypeHolder.name;
					pawn.genes.iconDef = xenotypeHolder.iconDef;
				}
			}
		}

		public static void SetXenotypeDirect(Pawn caster, Pawn recipient, bool xenotypeIsXeno, Pawn_GeneTracker recipientGenes, List<Gene> xenogenes)
		{
			if (xenogenes.NullOrEmpty() || xenotypeIsXeno || recipientGenes.Xenotype.inheritable)
			{
				SetXenotypeDirect(caster, recipient);
			}
		}

		public static void UnknownXenotype(Pawn pawn, string xenotypeName = null, XenotypeIconDef xenotypeIconDef = null)
		{
			// pawn.genes.xenotypeName = "WVC_XaG_SubXenotypeUnknownXenotypeError".Translate();
			// pawn.genes.iconDef = WVC_GenesDefOf.WVC_XenoRandomKindc;
			pawn.genes?.SetXenotypeDirect(XenotypeDefOf.Baseliner);
			pawn.genes.xenotypeName = xenotypeName ?? GeneUtility.GenerateXenotypeNameFromGenes(XaG_GeneUtility.ConvertToDefs(pawn.genes.GenesListForReading));
			pawn.genes.iconDef = xenotypeIconDef ?? DefDatabase<XenotypeIconDef>.AllDefsListForReading.RandomElement();
		}

		public static void UnknownChimerkin(Pawn recipient)
		{
			XenotypeDef xenotypeDef = null;
			foreach (XenotypeDef xenos in ListsUtility.ChimeraXenotypes)
			{
				if (XaG_GeneUtility.GenesIsMatch(recipient.genes.Endogenes, xenos.genes, 1f))
				{
					xenotypeDef = xenos;
					break;
				}
			}
			if (xenotypeDef == null)
			{
				//foreach (XenotypeDef xenos in ListsUtility.GetAllXenotypesExceptAndroids().Where((xenotypeDef) => xenotypeDef.inheritable))
				//{
				//	if (XaG_GeneUtility.GenesIsMatch(recipient.genes.Endogenes, xenos.genes, 1f))
				//	{
				//		xenotypeDef = xenos;
				//		break;
				//	}
				//}
				xenotypeDef = UnknownXenotypeDef(recipient.genes.Endogenes);
			}
			if (xenotypeDef != null)
			{
				ReimplanterUtility.SetXenotypeDirect(null, recipient, xenotypeDef);
			}
		}

		public static void FixXenotypeFlag(Pawn pawn)
		{
			try
			{
				if (ModsUtility.GameNotStarted() || pawn.genes.UniqueXenotype && ListsUtility.GetCustomXenotypesList().Any(xenos => xenos.name == pawn.genes.xenotypeName))
				{
					return;
				}
				if (pawn.genes.Xenotype.genes.NullOrEmpty() || !XaG_GeneUtility.GenesIsMatch(pawn.genes.GenesListForReading, pawn.genes.Xenotype.genes, PreferredXenotypesUtility.ReqMatch))
				{
					XenotypeDef xenotypeDef = UnknownXenotypeDef(pawn.genes.GenesListForReading, PreferredXenotypesUtility.ReqMatch);
					if (xenotypeDef != null && xenotypeDef != XenotypeDefOf.Baseliner)
					{
						SetXenotypeDirect(null, pawn, xenotypeDef);
						if (ModsUtility.DevTools)
						{
							Log.Warning($"Fixed xenotype flag for pawn: {pawn.Name?.ToStringSafe()}");
						}
					}
				}
			}
			catch
			{
				// Silent catcher
				//if (ModsUtility.DevTools)
				//{
				//	Log.Error("Failed xenoty");
				//}
			}
		}

		public static XenotypeDef UnknownXenotypeDef(List<Gene> genes, float? minMatch = null)
		{
			//if (minMatch == null)
			//{
			//	minMatch = PreferredXenotypesUtility.GetReqMatch_CurrentSettings;
			//}
			//XenotypeDef xenotypeDef = null;
			//foreach (XenotypeDef xenos in ListsUtility.GetAllXenotypesExceptAndroids().Where(xenos => !xenos.genes.Empty()))
			//{
			//	if (XaG_GeneUtility.GenesIsMatch(genes, xenos.genes, minMatch.Value))
			//	{
			//		xenotypeDef = xenos;
			//		break;
			//	}
			//}
			//return xenotypeDef;
			return UnknownXenotypeDef(genes.ConvertToDefs(), minMatch);
		}

		public static XenotypeDef UnknownXenotypeDef(List<GeneDef> genes, float? minMatch = null)
		{
			if (minMatch == null)
			{
				minMatch = ModsUtility.GetReqMatch_CurrentSettings;
			}
			XenotypeDef xenotypeDef = null;
			float finalMatch = 0f;
			//Dictionary<XenotypeDef, float> matchedXenotypes = ne/*w*/();
			foreach (XenotypeDef xenos in ListsUtility.GetAllXenotypesExceptAndroids().Where(xenos => !xenos.genes.Empty()))
			{
				if (XaG_GeneUtility.GenesIsMatch(genes, xenos.genes, minMatch.Value, out float match))
				{
					if (finalMatch < match)
					{
						xenotypeDef = xenos;
						finalMatch = match;
					}
				}
			}
			return xenotypeDef;
		}

		//private static JobDef cachedForcedReimplantJob;
		//public static JobDef ForcedReimplantJob
		//{
		//	get
		//	{
		//		if (cachedForcedReimplantJob == null)
		//		{
		//			foreach (JobDef item in DefDatabase<JobDef>.AllDefsListForReading)
		//			{
		//				if (!item.defName.Contains("WVC_AbsorbTargetGenes"))
		//				{
		//					continue;
		//				}
		//				cachedForcedReimplantJob = item;
		//				break;
		//			}
		//		}
		//		return cachedForcedReimplantJob;
		//	}
		//}

		public static void GiveReimplantJob(Pawn pawn, Pawn targPawn, bool implantEndogenes, bool implantXenogenes)
		{
			//if (ForcedReimplantJob == null)
			//{
			//	return;
			//}
			XaG_Job xaG_Job = new(JobMaker.MakeJob(MainDefOf.WVC_AbsorbTargetGenes, targPawn));
			xaG_Job.implantEndogenes = implantEndogenes;
			xaG_Job.implantXenogenes = implantXenogenes;
			pawn.jobs.TryTakeOrderedJob(xaG_Job, JobTag.Misc);
			//pawn.jobs.TryTakeOrderedJob(JobMaker.MakeJob(absorbJob, targPawn), JobTag.Misc);
			if (targPawn.HomeFaction != null && !targPawn.HomeFaction.Hidden && targPawn.HomeFaction != pawn.Faction && !targPawn.HomeFaction.HostileTo(Faction.OfPlayer))
			{
				Messages.Message("MessageAbsorbingXenogermWillAngerFaction".Translate(targPawn.HomeFaction, targPawn.Named("PAWN")), pawn, MessageTypeDefOf.CautionInput, historical: false);
			}
		}

		//[Obsolete]
		//public static bool CanAbsorbGenogerm(Pawn pawn)
		//{
		//	if (pawn?.genes == null)
		//	{
		//		return false;
		//	}
		//	if (pawn.IsPrisonerOfColony && pawn.guest.PrisonerIsSecure)
		//	{
		//		return true;
		//	}
		//	if (!pawn.Downed)
		//	{
		//		return false;
		//	}
		//	if (!pawn.genes.GenesListForReading.Any())
		//	{
		//		return false;
		//	}
		//	return true;
		//}

		public static bool IsHuman(this Pawn pawn)
		{
			if (pawn?.RaceProps?.Humanlike != true || pawn.IsAndroid())
			{
				return false;
			}
			return true;
		}

		public static bool IsHumanMutant(this Pawn pawn)
		{
			if (!pawn.IsMutant)
			{
				return false;
			}
			if (!pawn.IsHuman())
			{
				return false;
			}
			if (pawn.IsSubhuman)
			{
				return false;
			}
			return false;
		}

		//public static bool IsAnomaly(this Pawn pawn)
		//{
		//	if (ModsConfig.AnomalyActive)
		//	{
		//		if (pawn.IsMutant)
		//		{
		//			return true;
		//		}
		//	}
		//	return false;
		//}

		public static bool IsMutantOfDef(this Pawn pawn, MutantDef mutantDef)
		{
			if (mutantDef == null || pawn.mutant == null)
			{
				return false;
			}
			return mutantDef == pawn.mutant.Def;
		}

		// ===============================================================

		public static void SaveReimplantXenogenesFromXenotype(Pawn pawn, XenotypeDef xenotypeDef)
		{
			if (pawn.genes != null && pawn.genes.Xenogenes.NullOrEmpty())
			{
				SetXenotype(pawn, xenotypeDef);
				//pawn.health.AddHediff(HediffDefOf.XenogerminationComa);
				//GeneUtility.UpdateXenogermReplication(pawn);
				ReimplanterUtility.UpdateXenogermReplication_WithComa(pawn);
			}
		}

		public static void GeneralReimplant(Pawn caster, Pawn recipient, bool endogenes = true, bool xenogenes = true, bool xenogerm = true)
		{
			Pawn_GeneTracker recipientGenes = recipient.genes;
			SetXenotypeDirect(caster, recipient, xenogenes, recipientGenes, recipientGenes.Xenogenes);
			if (xenogenes && !recipientGenes.Xenogenes.NullOrEmpty())
			{
				recipientGenes.Xenogenes.RemoveAllGenes();
			}
			if (endogenes && !recipientGenes.Endogenes.NullOrEmpty())
			{
				recipientGenes.Endogenes.RemoveAllGenes();
			}
			if (endogenes)
			{
				foreach (Gene endogene in caster.genes.Endogenes)
				{
					recipient.genes.AddGene(endogene.def, xenogene: false);
				}
			}
			if (xenogenes)
			{
				foreach (Gene xenogene in caster.genes.Xenogenes)
				{
					recipient.genes.AddGene(xenogene.def, xenogene: true);
				}
			}
			if (xenogerm)
			{
				if (!caster.genes.Xenotype.soundDefOnImplant.NullOrUndefined())
				{
					caster.genes.Xenotype.soundDefOnImplant.PlayOneShot(SoundInfo.InMap(recipient));
				}
				UpdateXenogermReplication_WithComa(recipient);
			}
			ReimplanterUtility.PostImplantDebug(recipient);
		}

		public static void UpdateXenogermReplication_WithComa(Pawn recipient)
		{
			recipient.health.AddHediff(HediffDefOf.XenogerminationComa);
			GeneUtility.UpdateXenogermReplication(recipient);
		}

		// =============================== New ===============================

		public static void PostImplantDebug(Pawn pawn)
		{
			TryPostImplantDebug(pawn);
			if (PreferredXenotypesUtility.Enabled)
			{
				ReimplanterUtility.FixXenotypeFlag(pawn);
			}
		}

		[Obsolete("Use PostImplantDebug instead.")]
		public static void GeneDebugger(Pawn pawn)
		{
			TryPostImplantDebug(pawn);
		}

		private static void TryPostImplantDebug(Pawn pawn)
		{
			string phase = "init";
			try
			{
				if (pawn?.genes == null)
				{
					return;
				}
				phase = "get pawn lists";
				List<AbilityDef> pawnAbilities = pawn.abilities?.abilities?.ConvertToDefs();
				List<Gene> genesListForReading = pawn.genes.GenesListForReading;
				List<Gene> endogenes = pawn.genes.Endogenes;
				List<Gene> xenogenes = pawn.genes.Xenogenes;
				phase = "override conflicts";
				foreach (Gene xenogene in xenogenes)
				{
					if (xenogene.Overridden)
					{
						continue;
					}
					foreach (Gene endogene in endogenes)
					{
						if (endogene.Overridden)
						{
							continue;
						}
						if (xenogene.def.ConflictsWith(endogene.def))
						{
							endogene.OverrideBy(xenogene);
						}
					}
				}
				phase = "remove null overrides and add missing gene-abilities";
				foreach (Gene item in genesListForReading)
				{
					if (item.overriddenByGene != null && !genesListForReading.Contains(item.overriddenByGene))
					{
						item.OverrideBy(null);
					}
					if (!ModsUtility.VanillaExpandedFrameworkActive || !item.Overridden)
					{
						XaG_GeneUtility.AddMissingGeneAbilities(pawn, pawnAbilities, item);
					}
					NotifyGenesChanged(item);
				}
				phase = "remove/fix pawn gene-traits";
				TraitsUtility.FixGeneTraits(pawn, genesListForReading);
				phase = "reset human component cache";
				//XaG_GeneUtility.ResetGenesInspectString(pawn);
				pawn.HumanComponent()?.Notify_Debugger();
				phase = "reset ideology cache";
				GeneshiftUtility.ResetXenotypesCollection();
				if (ModsUtility.DevTools)
				{
					Log.Warning($"Genes debugger called for pawn: {pawn.Name}. If you see this message, then everything is working normally. FUUUUCK");
				}
			}
			catch (Exception arg)
			{
				Log.Error("Failed do post implant debug. On phase: " + phase + ". Reason: " + arg);
			}
		}

		public static void NotifyGenesChanged(Gene item)
		{
			try
			{
				if (item is IGeneRecacheable iGeneNotifyGenesChanged)
				{
					iGeneNotifyGenesChanged.Notify_GenesRecache(null);
				}
				//if (item is IGeneMetabolism metabol)
				//{
				//	metabol.UpdateMetabolism();
				//}
			}
			catch
			{
				Log.Error("Failed trigger Notify_GenesRecache for gene " + item.def.defName);
			}
		}

		public static void NotifyGenesChanged(Pawn pawn)
		{
			foreach (Gene item in pawn.genes.GenesListForReading)
			{
				NotifyGenesChanged(item);
			}
		}

		public static void OverrideAllConflictsWith(Gene gene, List<Gene> genes)
		{
			foreach (Gene item in genes)
			{
				if (item != gene && item.def.ConflictsWith(gene.def))
				{
					item.OverrideBy(gene);
				}
			}
		}

		public static void TrySetSkinAndHairGenes(Pawn pawn)
		{
			FindSkinAndHairGenes(pawn, out Pawn_GeneTracker recipientGenes, out bool xenotypeHasSkinColor, out bool xenotypeHasHairColor);
			if (!xenotypeHasSkinColor)
			{
				recipientGenes?.AddGene(MainDefOf.Skin_SheerWhite, false);
			}
			if (!xenotypeHasHairColor)
			{
				recipientGenes?.AddGene(MainDefOf.Hair_SnowWhite, false);
			}
		}

		public static void FindSkinAndHairGenes(Pawn pawn, out Pawn_GeneTracker recipientGenes, out bool xenotypeHasSkinColor, out bool xenotypeHasHairColor)
		{
			recipientGenes = pawn.genes;
			xenotypeHasSkinColor = false;
			xenotypeHasHairColor = false;
			foreach (Gene gene in recipientGenes.Endogenes)
			{
				IsSkinOrHairGene(ref xenotypeHasSkinColor, ref xenotypeHasHairColor, gene.def);
			}
		}

		public static void IsSkinOrHairGene(ref bool xenotypeHasSkinColor, ref bool xenotypeHasHairColor, GeneDef geneDef)
		{
			if (XaG_GeneUtility.IsSkinGeneDef(geneDef))
			{
				xenotypeHasSkinColor = true;
			}
			if (XaG_GeneUtility.IsHairGeneDef(geneDef))
			{
				xenotypeHasHairColor = true;
			}
		}

		// =============================== Debug Xenotype ===============================

		public static bool TryFixPawnXenotype_Beta(Pawn pawn)
		{
			bool isBaseliner = true;
			if (XaG_GeneUtility.PawnIsBaseliner(pawn))
			{
				return false;
			}
			foreach (Gene gene in pawn.genes.GenesListForReading)
			{
				if (!gene.def.passOnDirectly)
				{
					continue;
				}
				if (gene.def.biostatCpx > 0 || gene.def.biostatArc > 0 || gene.def.biostatMet > 0)
				{
					isBaseliner = false;
					break;
				}
				if (gene.def.skinColorOverride != null || gene.def.hairColorOverride != null || gene.def.skinColorBase != null)
				{
					continue;
				}
			}
			if (isBaseliner)
			{
				SetXenotypeDirect(null, pawn, XenotypeDefOf.Baseliner);
			}
			return isBaseliner;
		}

		//private static bool HasAnyNonSkinOrHairGene(Pawn pawn)
		//{
		//	bool hasAnyNonSkinOrHairGene = false;
		//	foreach (Gene gene in pawn.genes.GenesListForReading)
		//          {
		//		if (gene.def.biostatCpx > 0 || gene.def.biostatArc > 0 || gene.def.biostatMet > 0)
		//              {
		//			hasAnyNonSkinOrHairGene = true;
		//			break;
		//              }
		//		if (gene.def.skinColorOverride != null || gene.def.hairColorOverride != null || gene.def.skinColorBase != null)
		//              {
		//			continue;
		//              }
		//		hasAnyNonSkinOrHairGene = true;
		//		break;
		//	}
		//	return hasAnyNonSkinOrHairGene;
		//}

		// =============================== Setter ===============================

		public static void SetXenotype_DoubleXenotype(Pawn pawn, XenotypeDef xenotypeDef, bool changeXenotype = true)
		{
			if (!xenotypeDef.doubleXenotypeChances.NullOrEmpty() && Rand.Value < xenotypeDef.doubleXenotypeChances.Sum((XenotypeChance x) => x.chance) && xenotypeDef.doubleXenotypeChances.TryRandomElementByWeight((XenotypeChance x) => x.chance, out var result))
			{
				SetXenotype(pawn, result.xenotype, changeXenotype);
			}
			SetXenotype(pawn, xenotypeDef, changeXenotype);
		}

		public static void SetXenotype_DoubleXenotype(Pawn pawn, XenotypeHolder xenotypeDef, bool changeXenotype = true)
		{
			if (!xenotypeDef.XenotypeDef_Safe.doubleXenotypeChances.NullOrEmpty() && Rand.Value < xenotypeDef.XenotypeDef_Safe.doubleXenotypeChances.Sum((XenotypeChance x) => x.chance) && xenotypeDef.XenotypeDef_Safe.doubleXenotypeChances.TryRandomElementByWeight((XenotypeChance x) => x.chance, out var result))
			{
				SetXenotype(pawn, result.xenotype);
			}
			SetXenotype(pawn, xenotypeDef);
		}

		public static void SetXenotype(Pawn pawn, XenotypeDef xenotypeDef, bool changeXenotype = true)
		{
			Pawn_GeneTracker genes = pawn.genes;
			genes.Xenogenes.RemoveAllGenes();
			if (xenotypeDef.inheritable || xenotypeDef == XenotypeDefOf.Baseliner)
			{
				genes.Endogenes.RemoveAllGenes();
			}
			SetXenotypeDirect(null, pawn, xenotypeDef, changeXenotype);
			foreach (GeneDef geneDef in xenotypeDef.genes)
			{
				genes.AddGene(geneDef, !xenotypeDef.inheritable);
			}
			TrySetSkinAndHairGenes(pawn);
			ReimplanterUtility.PostImplantDebug(pawn);
		}

		public static void SetXenotype_Safe(Pawn pawn, XenotypeDef xenotypeDef, bool removeXenogenes = false, bool doPostDebug = true)
		{
			SetXenotype_Safe(pawn, new XenotypeHolder(xenotypeDef), removeXenogenes, doPostDebug);
		}

		public static void SetXenotype_Safe(Pawn pawn, XenotypeHolder xenotypeHolder, bool removeXenogenes = false, bool doPostDebug = true)
		{
			Pawn_GeneTracker recipientGenes = pawn.genes;
			//if (recipientGenes.Xenogenes.NullOrEmpty() || removeXenogenes)
			//{
			//	SetXenotypeDirect(pawn, xenotypeHolder);
			//}
			ReimplanterUtility.SetXenotypeDirect(pawn, xenotypeHolder, recipientGenes.Xenogenes);
			if (removeXenogenes || !xenotypeHolder.inheritable || xenotypeHolder.Baseliner)
			{
				recipientGenes.Xenogenes.RemoveAllGenes(!removeXenogenes ? xenotypeHolder.genes : null);
			}
			if (xenotypeHolder.inheritable || xenotypeHolder.Baseliner)
			{
				recipientGenes.Endogenes.RemoveAllGenes(xenotypeHolder.genes);
			}
			foreach (GeneDef geneDef in xenotypeHolder.genes)
			{
				if (!xenotypeHolder.inheritable && XaG_GeneUtility.HasXenogene(geneDef, pawn) || xenotypeHolder.inheritable && XaG_GeneUtility.HasEndogene(geneDef, pawn))
				{
					continue;
				}
				pawn.genes.AddGene(geneDef, !xenotypeHolder.inheritable);
			}
			ReimplanterUtility.TrySetSkinAndHairGenes(pawn);
			if (doPostDebug)
			{
				ReimplanterUtility.PostImplantDebug(pawn);
			}
		}

		public static void SetXenotype(Pawn pawn, XenotypeHolder xenotypeHolder)
		{
			if (xenotypeHolder.CustomXenotype)
			{
				SetCustomXenotype(pawn, xenotypeHolder);
			}
			else
			{
				SetXenotype(pawn, xenotypeHolder.XenotypeDef_Safe, true);
			}
		}

		public static void SetXenotype(Pawn pawn, XenotypeHolder xenotypeHolder, Gene_Shapeshifter shapeshiferGene, bool removeXenogenes = true, bool doPostDebug = false)
		{
			Pawn_GeneTracker recipientGenes = pawn.genes;
			//if (recipientGenes.Xenogenes.Where((gene) => gene != shapeshiferGene).ToList().NullOrEmpty() || removeXenogenes || recipientGenes.Xenotype.inheritable)
			//{
			//	SetXenotypeDirect(pawn, xenotypeHolder);
			//}
			ReimplanterUtility.SetXenotypeDirect(pawn, xenotypeHolder, recipientGenes.Xenogenes.Where((gene) => gene != shapeshiferGene).ToList(), removeXenogenes);
			if (removeXenogenes || !xenotypeHolder.inheritable || xenotypeHolder.Baseliner)
			{
				foreach (Gene gene in recipientGenes.Xenogenes.ToList())
				{
					if (!xenotypeHolder.inheritable && xenotypeHolder.genes.Contains(gene.def))
					{
						continue;
					}
					//RemoveGene(gene);
					shapeshiferGene.RemoveGene_Safe(gene);
				}
			}
			if (xenotypeHolder.inheritable || xenotypeHolder.Baseliner)
			{
				foreach (Gene gene in recipientGenes.Endogenes.ToList())
				{
					if (xenotypeHolder.inheritable && xenotypeHolder.genes.Contains(gene.def))
					{
						continue;
					}
					//RemoveGene(gene);
					shapeshiferGene.RemoveGene_Safe(gene);
				}
			}
			foreach (GeneDef geneDef in xenotypeHolder.genes)
			{
				if (!xenotypeHolder.inheritable && XaG_GeneUtility.HasXenogene(geneDef, pawn) || xenotypeHolder.inheritable && XaG_GeneUtility.HasEndogene(geneDef, pawn))
				{
					continue;
				}
				shapeshiferGene.AddGene_Safe(geneDef, xenotypeHolder.inheritable);
			}
			ReimplanterUtility.TrySetSkinAndHairGenes(pawn);
			if (doPostDebug)
			{
				ReimplanterUtility.PostImplantDebug(pawn);
			}
		}

		public static void SetCustomXenotype(Pawn pawn, CustomXenotype xenotypeDef)
		{
			SetCustomGenes(pawn, xenotypeDef.genes, xenotypeDef.iconDef, xenotypeDef.name, xenotypeDef.inheritable);
		}

		public static void SetCustomXenotype(Pawn pawn, XenotypeHolder xenotypeDef)
		{
			SetCustomGenes(pawn, xenotypeDef.genes, xenotypeDef.iconDef, xenotypeDef.name, xenotypeDef.inheritable);
		}

		public static void SetBrokenXenotype(Pawn pawn, XenotypeHolder xenotypeDef, float chance)
		{
			List<GeneDef> genes = xenotypeDef.genes;
			genes.Shuffle();
			int currentTry = 0;
			foreach (GeneDef geneDef in genes.ToList())
			{
				float chanceFactor = currentTry * 0.02f;
				if (Rand.Chance(chance + chanceFactor))
				{
					genes.Remove(geneDef);
				}
				currentTry++;
			}
			SetCustomGenes(pawn, genes, null, "ERR", xenotypeDef.inheritable);
			UnknownXenotype(pawn);
		}

		public static void ConvertXenogenesToEndogenes(Pawn pawn, float percent = 1f)
		{
			List<Gene> genes = pawn.genes.Xenogenes.Where((Gene gene) => !XaG_GeneUtility.HasActiveEndogene(gene.def, pawn)).ToList();
			float maxCycleTry = genes.Count * percent;
			int currentTry = 0;
			foreach (Gene gene in genes.ToList())
			{
				if (maxCycleTry <= currentTry)
				{
					break;
				}
				if (XaG_GeneUtility.TryRemoveAllConflicts(pawn, gene.def))
				{
					pawn.genes.AddGene(gene.def, false);
					currentTry++;
				}
			}
			//ReimplanterUtility.PostImplantDebug(pawn);
		}

		public static void GeneSetCleaner(Pawn pawn, bool applyRegrow = false)
		{
			if (pawn.genes == null)
			{
				return;
			}
			List<GeneDef> endogenes = pawn.genes.Endogenes.ConvertToDefs();
			int cpx = 0;
			List<GeneDef> xenogenesToRemove = new();
			List<GeneDef> endogenesToRemove = new();
			foreach (Gene gene in pawn.genes.Xenogenes)
			{
				if (endogenes.Contains(gene.def))
				{
					cpx++;
					xenogenesToRemove.Add(gene.def);
				}
			}
			foreach (Gene gene in pawn.genes.Endogenes)
			{
				if (gene.Overridden)
				{
					cpx++;
					endogenesToRemove.Add(gene.def);
				}
			}
			foreach (Gene gene in pawn.genes.Xenogenes.ToList())
			{
				if (xenogenesToRemove.Contains(gene.def))
				{
					pawn.genes.RemoveGene(gene);
				}
			}
			foreach (Gene gene in pawn.genes.Endogenes.ToList())
			{
				if (endogenesToRemove.Contains(gene.def) && !xenogenesToRemove.Contains(gene.def))
				{
					pawn.genes.RemoveGene(gene);
				}
			}
			foreach (Gene gene in pawn.genes.Xenogenes.ToList())
			{
				if (gene.Overridden)
				{
					cpx++;
					pawn.genes.RemoveGene(gene);
				}
			}
			if (applyRegrow)
			{
				ReimplanterUtility.XenogermReplicating_WithCustomDuration(pawn, new(cpx * 50000, cpx * 70000));
			}
			// Debugged by component
		}

		//public static bool TrySetCustomGenes(Pawn pawn, List<GeneDef> genes, XenotypeIconDef iconDef, string name, bool inheritable)
		//{
		//	if (!pawn.IsHuman())
		//	{
		//		return false;
		//	}
		//	SetCustomGenes(pawn, genes, iconDef, name, inheritable);
		//	return true;
		//}

		public static void SetCustomGenes(Pawn pawn, List<GeneDef> genes, XenotypeIconDef iconDef, string name, bool inheritable, bool postImplantDebug = true)
		{
			Pawn_GeneTracker geneTracker = pawn.genes;
			geneTracker.Xenogenes.RemoveAllGenes();
			if (inheritable)
			{
				geneTracker.Endogenes.RemoveAllGenes();
			}
			geneTracker.SetXenotypeDirect(XenotypeDefOf.Baseliner);
			geneTracker.xenotypeName = name;
			geneTracker.iconDef = iconDef;
			foreach (GeneDef geneDef in genes)
			{
				geneTracker.AddGene(geneDef, !inheritable);
			}
			TrySetSkinAndHairGenes(pawn);
			if (postImplantDebug)
			{
				ReimplanterUtility.PostImplantDebug(pawn);
			}
		}

		// Ideology Hook

		public static void PostSerumUsedHook(Pawn pawn, bool isXenoMod)
		{
			if (ModLister.IdeologyInstalled)
			{
				//Find.HistoryEventsManager.RecordEvent(new HistoryEvent(HistoryEventDefOf.WVC_XenotypeSerumUsed, pawn.Named(HistoryEventArgsNames.Doer)));
				if (isXenoMod)
				{
					Find.HistoryEventsManager.RecordEvent(new HistoryEvent(RimWorld.HistoryEventDefOf.InstalledProsthetic, pawn.Named(HistoryEventArgsNames.Doer)));
				}
			}
		}

		public static bool ImplanterValidation(AbilityDef def, Pawn parent, LocalTargetInfo target, bool throwMessages, bool checkIdeo = true)
		{
			Pawn pawn = target.Pawn;
			if (pawn == null)
			{
				return false;
			}
			if (pawn.IsQuestLodger())
			{
				if (throwMessages)
				{
					Messages.Message("MessageCannotImplantInTempFactionMembers".Translate(), pawn, MessageTypeDefOf.RejectInput, historical: false);
				}
				return false;
			}
			if (pawn.HostileTo(parent) && !pawn.Downed)
			{
				if (throwMessages)
				{
					Messages.Message("MessageCantUseOnResistingPerson".Translate(def.Named("ABILITY")), pawn, MessageTypeDefOf.RejectInput, historical: false);
				}
				return false;
			}
			else if (!pawn.IsPrisoner && !pawn.IsSlave && pawn.Faction != parent.Faction)
			{
				if (throwMessages)
				{
					Messages.Message("WVC_IsNeutralFactionOfPawn".Translate(), pawn, MessageTypeDefOf.RejectInput, historical: false);
				}
				return false;
			}
			if (checkIdeo && !PawnIdeoCanAcceptReimplant(parent, pawn))
			{
				if (throwMessages)
				{
					Messages.Message("MessageCannotBecomeNonPreferredXenotype".Translate(pawn), pawn, MessageTypeDefOf.RejectInput, historical: false);
				}
				return false;
			}
			if (!pawn.IsHuman())
			{
				if (throwMessages)
				{
					Messages.Message("WVC_PawnIsAndroidCheck".Translate(), pawn, MessageTypeDefOf.RejectInput, historical: false);
				}
				return false;
			}
			return true;
		}

		public static bool ValidCorpseForImplant(LocalTargetInfo target, bool throwMessages, Corpse corpse)
		{
			if (corpse.GetRotStage() == RotStage.Dessicated)
			{
				if (throwMessages)
				{
					Messages.Message("MessageCannotResurrectDessicatedCorpse".Translate(), corpse, MessageTypeDefOf.RejectInput, historical: false);
				}
				return false;
			}
			Pawn innerPawn = corpse.InnerPawn;
			if (!innerPawn.IsHuman() || innerPawn.IsMutant || target.Thing.IsUnnaturalCorpse())
			{
				if (throwMessages)
				{
					Messages.Message("WVC_PawnIsAndroidCheck".Translate(), innerPawn, MessageTypeDefOf.RejectInput, historical: false);
				}
				return false;
			}
			return true;
		}

		public static bool PawnIdeoCanAcceptReimplant(Pawn implanter, Pawn implantee)
		{
			if (implantee.Downed || implantee.Deathresting)
			{
				return true;
			}
			return CompAbilityEffect_ReimplantXenogerm.PawnIdeoCanAcceptReimplant(implanter, implantee);
		}

	}
}
