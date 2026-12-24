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
	/// <summary>PostCultist theme. A star fragment the ritual set free.</summary>
	public class Celestine : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override int Frames => 2;
		protected override void Stats() { Size(26, 26); Life(1680, 48, 108, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Vortex;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => NPC.downedAncientCultist;
		protected override bool Where(NPCSpawnInfo s) => !Main.dayTime && s.Player.ZoneOverworldHeight;
		protected override float Chance => 0.025f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Star, NPC.damage * 3 / 4, 100, 9f, 3, 0.3f, 1, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.FragmentNebula, 4, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
