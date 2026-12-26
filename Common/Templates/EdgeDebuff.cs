using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>Base for the debuffs that only exist in Living On Edge.</summary>
	public abstract class EdgeDebuff : ModBuff
	{
		/// <summary>False for hazard debuffs, which last as long as their meter says.</summary>
		protected virtual bool ShowTime => true;

		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = !ShowTime;
			if (!ShowTime) BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}
}
