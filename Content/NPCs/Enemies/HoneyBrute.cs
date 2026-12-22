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
	/// <summary>QueenBee theme. It flings honey that sets into sticky traps.</summary>
	public class HoneyBrute : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(32, 40); Life(250, 12, 34, 0.15f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath1; }
		protected override int HitDust => DustID.Honey;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedQueenBee;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override float Chance => 0.025f;
		protected override int ContactDebuff => BuffID.Slow;
		protected override void Extra(Player player) {
			if (Every(200, 600f)) Zone(player.Bottom - new Vector2(0f, 8f), NPC.damage, HColor.Brass, 48f, 60);
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ItemID.BeeWax, 3, 1, 2);
		static int T<TItem>() where TItem : ModItem => ModContent.ItemType<TItem>();
	}
}
