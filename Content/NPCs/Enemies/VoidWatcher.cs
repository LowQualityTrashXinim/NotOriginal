using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>Stares a beam across the sky.</summary>
	public class VoidWatcher : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(36, 36); Life(4500, 60, 140, 0.2f); NPC.HitSound = SoundID.NPCHit1; NPC.DeathSound = SoundID.NPCDeath11; }
		protected override int HitDust => DustID.Vortex;
		protected override bool PhaseThrough => true;
		protected override float FlySpeed => 3f;
		protected override IBestiaryInfoElement Biome => Biomes.Sky;
		protected override bool Gate => NPC.downedMoonlord;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneSkyHeight;
		protected override float Chance => 0.15f;
		protected override void Extra(Player player) {
			if (Timer % 180 == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 900f) {
				Beam((player.Center - NPC.Center).ToRotation(), Flat(140), HColor.Star);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<StarchartVellum>(), 8);
	}
}
