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
	/// <summary>HJungle theme. A vine that whips out and drags you closer.</summary>
	public class Chlorovine : W6Enemy
	{
		protected override Archetype Kind => Archetype.Turret;
		protected override int Frames => 2;
		protected override void Stats() { Size(24, 30); Life(990, 32, 74, 0.0f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath14; NPC.noGravity = true; }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedMechBossAny;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override float Chance => 0.018f;
		protected override void Extra(Player player) {
			if (Every(200, 400f)) Tether(300f, NPC.damage / 2);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.JungleSpores, 1, 2, 4);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
