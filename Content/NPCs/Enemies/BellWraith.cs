using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Biomes = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Weapons.Summon;
using Times = Terraria.GameContent.Bestiary.BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times;

namespace NotOriginal.Content.NPCs.Enemies
{
	/// <summary>Tolls an expanding ring of sound.</summary>
	public class BellWraith : W6Enemy
	{
		protected override Archetype Kind => Archetype.Flier;
		protected override void Stats() { Size(30, 40); Life(160, 12, 30, 0.4f); NPC.HitSound = SoundID.NPCHit4; NPC.DeathSound = SoundID.NPCDeath6; }
		protected override int HitDust => DustID.Copper;
		protected override bool PhaseThrough => true;
		protected override IBestiaryInfoElement Biome => Biomes.TheDungeon;
		protected override bool Gate => NPC.downedBoss3;
		protected override bool Where(NPCSpawnInfo s) => s.Player.ZoneDungeon;
		protected override void Extra(Player player) {
			if (Timer % 150 == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(player.Center, NPC.Center) < 500f) {
				Ring(Flat(26), HColor.Brass, 5f, 320f);
			}
		}
		public override void ModifyNPCLoot(NPCLoot npcLoot) => Drop(npcLoot, ModContent.ItemType<Wraithbell>(), 25);
	}

	/// <summary>Expanding ring. Hurts players near its edge. ai[0] = colour, ai[1] = growth per tick, ai[2] = max radius.</summary>
	public class HRing : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.hostile = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 400;
		}

		public override bool ShouldUpdatePosition() => false;

		/// <summary>How far each piece of the ring gets before a wall (null = through walls, for bosses).</summary>
		private float[] reach;

		private float Radius => Projectile.localAI[0] * Math.Max(1f, Projectile.ai[1]);

		public override void AI() {
			Projectile.localAI[0]++;
			if (Radius > Math.Max(200f, Projectile.ai[2])) {
				Projectile.Kill();
			}
		}

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) {
			float d = Vector2.Distance(targetHitbox.Center.ToVector2(), Projectile.Center);
			return Math.Abs(d - Radius) < 14f + targetHitbox.Width / 2f;
		}

		public override bool PreDraw(ref Color lightColor) {
			Color c = HColor.Of(Projectile.ai[0]);
			c.A = 0;
			float fade = Math.Min(1f, (Math.Max(200f, Projectile.ai[2]) - Radius) / 60f);
			int segments = 60;
			if (reach == null && WalledShot.Is(Projectile)) {
				reach = new float[segments];
				for (int i = 0; i < segments; i++) reach[i] = Sight.Reach(Projectile.Center, MathHelper.TwoPi * (i + 0.5f) / segments, Math.Max(200f, Projectile.ai[2]));
			}
			for (int i = 0; i < segments; i++) {
				if (reach != null && reach[i] < Radius) continue;
				Vector2 a = Projectile.Center + (MathHelper.TwoPi * i / segments).ToRotationVector2() * Radius;
				Vector2 b = Projectile.Center + (MathHelper.TwoPi * (i + 1) / segments).ToRotationVector2() * Radius;
				W5.DrawLine(a, b, c * 0.8f * fade, 8f);
				W5.DrawLine(a, b, new Color(255, 255, 255, 0) * 0.6f * fade, 3f);
			}
			return false;
		}
	}
}
