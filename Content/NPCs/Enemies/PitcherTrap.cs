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
	/// <summary>Jungle2 theme. A pitcher plant. Anything that lingers near it gets swallowed.</summary>
	public class PitcherTrap : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 32); Life(195, 12, 34, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedBoss2;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle && !Main.hardMode;
		protected override float Chance => 0.018f;
		protected override void Extra(Player player) {
			if (Every(100, 220f)) Zone(player.Bottom - new Vector2(0f, 6f), NPC.damage, HColor.Leaf, 44f, 30);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.JungleSpores, 2, 1, 3);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
