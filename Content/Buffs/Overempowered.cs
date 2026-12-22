using Terraria;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
	/// <summary>+1 Empowerment power for 10 minutes (from an Empowerment Orb used at 12 power). Kept through death.</summary>
	public class Overempowered : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = false;
			Main.persistentBuff[Type] = true;
			Terraria.ID.BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}
}
