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
	/// <summary>Cartographer theme. A ghost of an old mapmaker. It never stays where you last saw it.</summary>
	public class Mapwraith : W6Enemy
	{
		protected override Archetype Kind => Archetype.Caster;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(2015, 60, 135, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.BlueTorch;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => Wave6Downed.Downed(W6Boss.Cartographer);
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight || s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Star, NPC.damage * 3 / 4, 120, 9f, 3, 0.25f, 2, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<StarchartVellum>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
