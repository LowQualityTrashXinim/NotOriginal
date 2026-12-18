using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	public class PollenDrifter : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 30); Life(800, 26, 80, 0.6f); }
		protected override int HitDust => DustID.PinkFairy;
		protected override float FlySpeed => 2.5f;
		protected override IBestiaryInfoElement Biome => Biomes.Jungle;
		protected override bool Gate => NPC.downedPlantBoss;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneJungle;
		protected override void Extra(Player player) {
			if (Timer % 130 == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 500f) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ModContent.ProjectileType<HZone>(), 36, 0f, Main.myPlayer, HColor.Petal, 70f, 60f);
			}
		}
	}
}
