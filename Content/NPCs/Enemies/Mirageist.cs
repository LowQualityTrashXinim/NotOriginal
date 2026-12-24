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
	/// <summary>HUGDesert theme. A heat-shimmer with a face. Half the time it is only a mirage.</summary>
	public class Mirageist : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 2;
		protected override void Stats() { Size(22, 38); Life(280, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Sand;
		protected override IBestiaryInfoElement Biome => Biomes.UndergroundDesert;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUndergroundDesert;
		protected override float Chance => 0.025f;
		protected override bool Phased => Timer % 360 < 150;
		protected override void Extra(Player player) {
			if (Every(220, 600f)) Blink(player, 260f);
		}
		protected override EnemyShot? Shot => new EnemyShot(HColor.Sand, NPC.damage * 3 / 4, 130, 7f, 2, 0.2f, 0, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.AncientBattleArmorMaterial, 20);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
