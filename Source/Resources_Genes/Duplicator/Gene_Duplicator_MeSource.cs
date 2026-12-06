using System;
using Verse;

namespace WVC_XenotypesAndGenes
{

	public class Gene_Duplicator_MeSource : Gene_DuplicatorSubGene, IGeneOverriddenBy
	{

		public override bool Active
		{
			get
			{
				if (pawn == null)
				{
					return false;
				}
				if (IsDuplicate)
				{
					return false;
				}
				return base.Active;
			}
		}

		public virtual void Notify_OverriddenBy(Gene overriddenBy)
		{

		}

		public virtual void Notify_Override()
		{
			//if (IsDuplicate)
			//{
			//    OverrideBy(this);
			//}
		}

		public virtual void Notify_DuplicateCreated(Pawn newDupe)
		{

		}

		//public virtual void Notify_DuplicateDied(Pawn newDupe)
		//{

		//}

	}

	[Obsolete]
	public class Gene_DuplicatorDependant : Gene_Duplicator_MeSource
	{

	}

}
