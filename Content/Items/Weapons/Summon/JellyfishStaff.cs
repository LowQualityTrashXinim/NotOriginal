using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class JellyfishStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(36, ModContent.BuffType<JellyfishBuff>(), ModContent.ProjectileType<JellyfishMinion>(), ItemRarityID.LightRed, Item.sellPrice(gold: 3));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<SirenScale>(14).AddTile(TileID.Anvils).Register();
		}
	}

	public class JellyfishBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<JellyfishMinion>();
	}

	/// <summary>Jellyfish: drifts near enemies and zaps everything around it.</summary>
	public class JellyfishMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<JellyfishBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 26;
		}

		public override bool MinionContactDamage() => false;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 56f, 30f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 500f);
			Projectile.ai[1]++;
			Projectile.ai[0]++;
			// Pulsing swim: speed comes in bursts.
			float pulse = (float)Math.Max(0, Math.Sin(Projectile.ai[1] * 0.1f));
			if (target == null) {
				MoveTowards(idle, 4f + pulse * 4f, 20f);
			}
			else {
				MoveTowards(target.Center + new Vector2(0, -50f), 3f + pulse * 6f, 16f);
				if (Projectile.ai[0] >= 40 && Vector2.Distance(target.Center, Projectile.Center) < 110f) {
					Projectile.ai[0] = 0;
					if (Projectile.owner == Main.myPlayer) {
						W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 100f, Projectile.damage, 1f, Projectile.owner, W5Style.Electric, DamageClass.Summon);
					}
				}
			}
			Projectile.rotation = Projectile.velocity.X * 0.05f;
			Projectile.frame = pulse > 0.5f ? 1 : 0;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.5f, 0.8f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.5f) * 0.9f;
	}
}
