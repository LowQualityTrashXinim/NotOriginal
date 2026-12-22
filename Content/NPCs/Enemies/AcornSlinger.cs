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
	/// <summary>Rootwarden theme. A squirrel-sized seed with a grudge. It lobs acorns in a fan.</summary>
	public class AcornSlinger : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 20); Life(45, 6, 20, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.WoodFurniture;
		protected override IBestiaryInfoElement Biome => Biomes.Surface;
		protected override bool Gate => DownedBossSystem.downedRootwarden;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneForest && Main.dayTime;
		protected override float Chance => 0.025f;
		protected override EnemyShot? Shot => new EnemyShot(HColor.Earth, NPC.damage * 3 / 4, 120, 7f, 3, 0.5f, 3, false);
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, T<Heartwood>(), 5, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
