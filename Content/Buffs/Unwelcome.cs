using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Shown while the player is inside a biome whose gate is still closed. The drain itself is in BiomeGatePlayer.</summary>
	public class Unwelcome : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}

		public override void ModifyBuffText(ref string buffName, ref string tip, ref int rare) {
			BiomeGatePlayer gp = Main.LocalPlayer.GetModPlayer<BiomeGatePlayer>();
			if (gp.gate is Gate gate) {
				tip = Language.GetTextValue("Mods.NotOriginal.Buffs.Unwelcome.Detail",
					Language.GetTextValue("Mods.NotOriginal.Progression.Gates." + gate),
					ProgressionKeys.BossName(BiomeGateSystem.KeyOf(gate)),
					(int)(gp.DrainFraction * 100f),
					ProgressionKeys.SummonHint(BiomeGateSystem.KeyOf(gate)));
			}
		}
	}
}
