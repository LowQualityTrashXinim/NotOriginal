using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Accessories;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Weapons.Melee;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>An echo of a knight. Lunges at you every few seconds.</summary>
	public class EchoKnight : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(26, 46); Life(520, 28, 60, 0.3f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath6; }
		protected override int HitDust => DustID.Silver;
		protected override IBestiaryInfoElement Biome => Biomes.Underground;
		protected override bool Gate => Main.hardMode;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneRockLayerHeight;
		protected override void Extra(Player player) {
			if (Timer % 180 == 0 && NPC.velocity.Y == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 300f) {
				NPC.velocity = new Vector2(NPC.direction * 9f, -3f);
				NPC.netUpdate = true;
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			Drop(npcLoot, ModContent.ItemType<EchoKnightsBlade>(), 20);
			Drop(npcLoot, ModContent.ItemType<EchoKnightsCrest>(), 30);
			Drop(npcLoot, ModContent.ItemType<ValorShard>(), 5);
		}
	}
}
