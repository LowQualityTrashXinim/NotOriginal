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
	/// <summary>Hell2 theme. A blob of magma that pops when you get close.</summary>
	public class MagmaFuse : W6Enemy
	{
		protected override Archetype Kind => Archetype.Hopper;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 22); Life(100, 12, 34, 0.5f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.TheUnderworld;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneUnderworldHeight && !Main.hardMode;
		protected override float Chance => 0.025f;
		protected override void Extra(Player player) {
			Fuse(player, 80f, NPC.damage * 3 / 2, 90f, HColor.Brass);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.Hellstone, 1, 2, 5);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
