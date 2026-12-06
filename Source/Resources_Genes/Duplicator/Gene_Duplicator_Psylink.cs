using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_Duplicator_Psylink : Gene_Duplicator_MeSource
	{

		public override void PostAdd()
		{
			if (IsDuplicate)
			{
				return;
			}
			base.PostAdd();
			HediffUtility.AddPsylink(pawn);
		}

		public override void TickInterval(int delta)
		{
			HediffUtility.TryAddPsylinkRandomly(pawn, delta);
			PsyfocusOffset(delta);
		}

		private float? cachedRecoveryRate;
		public float RecoveryRate
		{
			get
			{
				if (!cachedRecoveryRate.HasValue)
				{
					GetRecoveryRate();
				}
				return 0.01f;
			}
		}

		public void PsyfocusOffset(int delta)
		{
			if (!pawn.IsHashIntervalTick(750, delta))
			{
				return;
			}
			GeneResourceUtility.OffsetPsyfocusDirectly(pawn, RecoveryRate);
			if (pawn.IsNestedHashIntervalTick(750, 2500))
			{
				cachedRecoveryRate = null;
			}
		}

		public override void Notify_DuplicateCreated(Pawn newDupe)
		{
			cachedRecoveryRate = null;
		}

		private void GetRecoveryRate()
		{
			if (Duplicator == null)
			{
				cachedRecoveryRate = 0;
				return;
			}
			if (Duplicator.PawnDuplicates.NullOrEmpty())
			{
				cachedRecoveryRate = 0;
				return;
			}
			float rate = 0f;
			foreach (Pawn dupe in Duplicator.PawnDuplicates)
			{
				if (dupe.psychicEntropy.IsCurrentlyMeditating)
				{
					rate += 1;
				}
			}
			cachedRecoveryRate = rate * 0.01f;
		}

	}

}
