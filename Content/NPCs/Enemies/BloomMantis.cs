using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>Leaps at you every couple of seconds.</summary>
	public class BloomMantis : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(34, 44); Life(1100, 34, 90, 0.2f); }
		protected override int HitDust => DustID.JungleGrass;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override void Extra(Player player) {
			if (Timer % 150 == 0 && NPC.velocity.Y == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 400f) {
				NPC.velocity = new Vector2((player.Center.X - NPC.Center.X) / 40f, -9f);
				NPC.netUpdate = true;
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<BloomCore>(), 6);
	}
}
