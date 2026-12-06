using System.Linq;
using RimWorld;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_Hivemind_DeathChain : Gene_Hivemind_Drone
	{

		public override void Notify_PawnDied(DamageInfo? dinfo, Hediff culprit = null)
		{
			if (!Active)
			{
				return;
			}
			if (pawn.Faction == Faction.OfPlayer)
			{
				Player_Trigger();
			}
			else
			{
				NPC_Trigger();
			}
		}

		private void Player_Trigger()
		{
			ResetCollection();
			foreach (Pawn hiveMember in Hivemind.ToList())
			{
				hiveMember.Kill();
			}
		}

		private void NPC_Trigger()
		{
			if (pawn.Corpse?.Map == null)
			{
				return;
			}
			foreach (Pawn hiveMember in pawn.Corpse.Map.mapPawns.AllHumanlikeSpawned.Where((p) => p.genes != null && p.Faction == pawn.Faction && p.genes.GenesListForReading.Any((g) => HivemindUtility.IsHivemindGene(g))).ToList())
			{
				hiveMember.Kill();
			}
		}

	}

}
