using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Shown after the Encore Potion saves you. It cannot save you again until this wears off.</summary>
	public class EncoreCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = false;
			Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}
}
