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
	/// <summary>Cartographer theme. It marks squares of the map, and the squares explode.</summary>
	public class Surveyor : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(30, 26); Life(2940, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.BlueTorch;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Cartographer);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight || s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override float FlySpeed => 3f;
		protected override void Extra(Player player) {
			if (Every(200, 800f)) for (int i = 0; i < 3; i++) Zone(player.Center + new Vector2((i - 1) * 140f, 0f), NPC.damage, HColor.Star, 64f, 60 + i * 15);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<StarchartVellum>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
