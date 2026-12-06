using System;
using Verse;

namespace WVC_XenotypesAndGenes
{
	public class Gene_Duplicator_HediffGiver : Gene_Duplicator_MeSource, IGeneOverriddenBy
	{

		public override void PostAdd()
		{
			base.PostAdd();
			AddOrRemoveHediff();
			//NotifyDuplicates_AddHediff();
		}

		public override void Notify_PawnDied(DamageInfo? dinfo, Hediff culprit = null)
		{
			NotifyDuplicates_RemoveHediff();
		}

		public override void PostRemove()
		{
			base.PostRemove();
			HediffUtility.TryRemoveHediff(Extension_Giver?.hediffDef, pawn);
			NotifyDuplicates_RemoveHediff();
		}

		public override void Notify_OverriddenBy(Gene overriddenBy)
		{
			base.Notify_OverriddenBy(overriddenBy);
			AddOrRemoveHediff();
			NotifyDuplicates_RemoveHediff();
		}

		public override void Notify_Override()
		{
			base.Notify_Override();
			AddOrRemoveHediff();
			//NotifyDuplicates_AddHediff();
		}

		public void AddOrRemoveHediff()
		{
			if (IsDuplicate)
			{
				return;
			}
			try
			{
				HediffUtility.TryAddOrRemoveHediff(Extension_Giver?.hediffDef, pawn, this);
			}
			catch (Exception arg)
			{
				Log.Error("Error in Gene_Duplicator_HediffGiver in def: " + def.defName + ". Pawn: " + pawn.Name + ". Reason: " + arg);
			}
		}

		//public virtual void NotifyDuplicates_AddHediff()
		//{
		//    if (Giver?.dupeHediffDef == null)
		//    {
		//        return;
		//    }
		//    if (IsDuplicate)
		//    {
		//        return;
		//    }
		//    if (Duplicator == null)
		//    {
		//        return;
		//    }
		//    if (Duplicator.PawnDuplicates.NullOrEmpty())
		//    {
		//        return;
		//    }
		//    foreach (Pawn item in Duplicator.PawnDuplicates)
		//    {
		//        HediffUtility.TryAddHediff(Giver.dupeHediffDef, item, def);
		//    }
		//}

		public virtual void NotifyDuplicates_RemoveHediff()
		{
			if (Extension_Giver?.dupeHediffDef == null)
			{
				return;
			}
			if (IsDuplicate)
			{
				return;
			}
			if (Duplicator == null)
			{
				return;
			}
			if (Duplicator.PawnDuplicates.NullOrEmpty())
			{
				return;
			}
			foreach (Pawn item in Duplicator.PawnDuplicates)
			{
				HediffUtility.TryRemoveHediff(Extension_Giver.dupeHediffDef, item);
			}
		}

	}

}
