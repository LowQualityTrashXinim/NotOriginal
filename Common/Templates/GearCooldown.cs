using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>Shows a long accessory cooldown as a debuff. The accessory checks for the buff, so the buff is the cooldown.</summary>
	public abstract class GearCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}
}
