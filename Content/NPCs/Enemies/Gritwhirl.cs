using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>HUGDesert theme. A spinning column of grit. Inside it you can barely see.</summary>
	public class Gritwhirl : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(30, 36); Life(360, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundDesert;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUndergroundDesert;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			if (Every(260, 500f)) Lunge(player, 7f, 6f);
		}
		protected override float AuraRange => 90f;
		protected override int AuraDebuff => BuffID.Blackout;
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.AncientBattleArmorMaterial, 20);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
