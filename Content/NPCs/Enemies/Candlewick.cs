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
	/// <summary>Drips little fires as it walks.</summary>
	public class Candlewick : W6Enemy
	{
		protected override Archetype Kind => Archetype.Fighter;
		protected override int Frames => 3;
		protected override void Stats() { Size(22, 42); Life(80, 6, 18); }
		protected override int HitDust => DustID.Torch;
		protected override IBestiaryInfoElement Biome => Biomes.Graveyard;
		protected override bool Gate => NPC.downedBoss1;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneGraveyard || (!Main.dayTime && s.Player.ZoneOverworldHeight && Main.rand.NextBool(3));
		protected override void Extra(Player player) {
			if (Timer % 120 == 60 && Main.netMode != NetmodeID.MultiplayerClient) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom - new Vector2(0, 10), Vector2.Zero, ModContent.ProjectileType<HZone>(), 8, 0f, Main.myPlayer, HColor.Brass, 24f, 50f);
			}
			Lighting.AddLight(NPC.Top, 0.6f, 0.4f, 0.1f);
		}
	}
}
