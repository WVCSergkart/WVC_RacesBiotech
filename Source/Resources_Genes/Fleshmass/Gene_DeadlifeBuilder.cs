using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace WVC_XenotypesAndGenes
{
	//[Obsolete]
	public class Gene_DeadlifeBuilder : XaG_Gene, IGeneOverriddenBy, IGeneRecacheable
	{

		public int nextTick = 6000;

		public override void PostAdd()
		{
			base.PostAdd();
			nextTick = 3000;
			Notify_GenesRecache(null);
		}

		public override void TickInterval(int delta)
		{
			nextTick -= delta;
			if (nextTick > 0f)
			{
				return;
			}
			Construct(60);
		}

		public override IEnumerable<Gizmo> GetGizmos()
		{
			if (DebugSettings.ShowDevGizmos)
			{
				yield return new Command_Action
				{
					defaultLabel = "DEV: StartDeadlifeBuild",
					action = delegate
					{
						nextTick = 0;
					}
				};
			}
		}

		private static List<Gene_DeadlifeBuilder> cachedBuilderGenes;
		public static List<Gene_DeadlifeBuilder> Builders
		{
			get
			{
				if (cachedBuilderGenes == null)
				{
					List<Gene_DeadlifeBuilder> list = new();
					foreach (Pawn pawn in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_Colonists)
					{
						Gene_DeadlifeBuilder builder = pawn.genes?.GetFirstGeneOfType<Gene_DeadlifeBuilder>();
						if (builder != null)
						{
							list.Add(builder);
						}
					}
					cachedBuilderGenes = list;
				}
				return cachedBuilderGenes;
			}
		}

		private static List<ThingDef> cachedExceptions;
		public void Construct(int tick)
		{
			if (XaG_GeneUtility.SkipIf_FactionMap(pawn) || pawn.IsSlave)
			{
				nextTick = 60000;
				return;
			}
			bool foundSelf = false;
			foreach (Gene_DeadlifeBuilder builder in Builders)
			{
				if (builder != this)
				{
					builder.nextTick = 7000;
				}
				else
				{
					foundSelf = true;
				}
			}
			if (!foundSelf)
			{
				Notify_GenesRecache(null);
			}
			GasUtility.AddDeadifeGas(pawn.PositionHeld, pawn.MapHeld, pawn.Faction, 30);
			int cycleTry = 0;
			bool pause = true;
			string phase = "";
			string thingName = "null";
			if (cachedExceptions == null)
			{
				cachedExceptions = new();
			}
			float statFactor = (pawn?.GetStatValue(StatDefOf.ConstructionSpeed) ?? 0.2f) * 1.7f * tick;
			foreach (Thing thing in pawn.MapHeld.listerBuildings.allBuildingsColonist.ToList())
			{
				if (thing == null || cachedExceptions.Contains(thing.def))
				{
					continue;
				}
				try
				{
					DoBuild(thing, statFactor, tick, ref pause, ref cycleTry, ref phase, ref thingName);
				}
				catch (Exception arg)
				{
					cachedExceptions.Add(thing.def);
					if (DebugSettings.ShowDevGizmos)
					{
						Log.Error($"Failed build job for thing: {thingName}. On phase: {phase}. Reason: {arg}");
					}
				}
				if (cycleTry >= (3 * Builders.Count))
				{
					break;
				}
			}
			//try
			//{
			//}
			//catch (Exception arg)
			//{
			//	nextTick = 60000;
			//	Log.Error($"Failed do any build job for thing: {thingName}. On phase: {phase}. Reason: {arg}");
			//}
			if (pause)
			{
				nextTick = tick * (int)(300 + (StaticCollectionsClass.cachedNonDeathrestingColonistsCount > 0 ? StaticCollectionsClass.cachedNonDeathrestingColonistsCount * 0.6f : 1));
			}
			else
			{
				nextTick = tick;
			}
		}

		private void DoBuild(Thing thing, float statFactor, int tick, ref bool pause, ref int cycleTry, ref string phase, ref string thingName)
		{
			phase = "search buildings";
			thingName = thing.def.defName;
			if (thing is Frame frame && frame.IsCompleted())
			{
				cycleTry++;
				phase = "spawn gas and do effects";
				EffecterDef effecterDef = frame?.ConstructionEffect;
				if (effecterDef != null)
				{
					thing.MapHeld?.effecterMaintainer?.AddEffecterToMaintain(effecterDef.Spawn(thing.PositionHeld, thing.MapHeld), thing.PositionHeld, tick);
				}
				GasUtility.AddDeadifeGas(thing.PositionHeld, thing.MapHeld, pawn.Faction, 30);
				phase = "learn skill";
				if (frame.resourceContainer.Count > 0 && pawn.skills != null)
				{
					foreach (Gene_DeadlifeBuilder builder in Builders)
					{
						builder.SkillLearn(tick, 0.05f);
					}
				}
				phase = "get work speed";
				if (frame.Stuff != null)
				{
					statFactor *= frame.Stuff.GetStatValueAbstract(StatDefOf.ConstructionSpeedFactor);
				}
				phase = "do work";
				float workToBuild = frame.WorkToBuild;
				frame.workDone += statFactor;
				if (frame.workDone >= workToBuild)
				{
					phase = "CompleteConstruction";
					frame.CompleteConstruction(pawn);
				}
				pause = false;
			}
			else if (thing.def.useHitPoints && thing is Building building && building.HitPoints < building.MaxHitPoints)
			{
				cycleTry++;
				phase = "spawn gas and do effects";
				EffecterDef effecterDef = building.def?.repairEffect;
				if (effecterDef != null)
				{
					thing.MapHeld?.effecterMaintainer?.AddEffecterToMaintain(effecterDef.Spawn(thing.PositionHeld, thing.MapHeld), thing.PositionHeld, tick);
				}
				GasUtility.AddDeadifeGas(thing.PositionHeld, thing.MapHeld, pawn.Faction, 30);
				phase = "learn skill";
				if (pawn.skills != null)
				{
					foreach (Gene_DeadlifeBuilder builder in Builders)
					{
						builder.SkillLearn(tick, 0.01f);
					}
				}
				phase = "regen hp";
				building.HitPoints += (int)(2 * statFactor);
				building.HitPoints = Mathf.Min(building.HitPoints, building.MaxHitPoints);
				phase = "Notify_BuildingRepaired";
				pawn.Map.listerBuildingsRepairable.Notify_BuildingRepaired(building);
				pause = false;
			}
		}

		public void SkillLearn(int tick, float rate)
		{
			pawn.skills.Learn(SkillDefOf.Construction, rate * tick);
		}

		public override void PostRemove()
		{
			base.PostRemove();
			Notify_GenesRecache(null);
		}

		public void Notify_GenesRecache(Gene changedGene)
		{
			cachedBuilderGenes = null;
		}

		public void Notify_OverriddenBy(Gene overriddenBy)
		{
			Notify_GenesRecache(null);
		}

		public void Notify_Override()
		{
			Notify_GenesRecache(null);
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
