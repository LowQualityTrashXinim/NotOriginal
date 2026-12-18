using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
	public class SecondWindCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}
}
