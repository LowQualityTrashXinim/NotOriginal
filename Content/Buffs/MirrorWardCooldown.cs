using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Shown while the Mimetic armor's Mirror Ward is recharging.</summary>
	public class MirrorWardCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}
}
