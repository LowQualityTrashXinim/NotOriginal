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
	/// <summary>HOcean theme. It lures with its light, waits, then shoots.</summary>
	public class AbyssalAngler : W6Enemy
	{
		protected override Archetype Kind => Archetype.Swimmer;
		protected override int Frames => 2;
		protected override void Stats() { Size(34, 24); Life(455, 24, 58, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Water;
		protected override IBestiaryInfoElement Biome => Biomes.Ocean;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneBeach;
		protected override float Chance => 0.025f;
		protected override float AmbushRange => 140f;
		protected override void Extra(Player player) {
			if (Every(200, 700f)) Snipe(player, NPC.damage, HColor.Ice, 35);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.SharkFin, 3);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
