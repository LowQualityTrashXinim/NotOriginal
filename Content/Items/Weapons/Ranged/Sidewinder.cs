using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class Sidewinder : W5Gun
	{
		public override void SetDefaults() => Gun(20, 22, AmmoID.Arrow, 8f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item5, 22, 44);

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			type = ModContent.ProjectileType<SandSerpent>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddIngredient(ItemID.Cactus, 10).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Sidewinder arrow: a sand serpent that weaves as it flies.</summary>
	public class SandSerpent : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			Vector2 forward = Projectile.velocity.SafeNormalize(Vector2.UnitX);
			Vector2 side = forward.RotatedBy(MathHelper.PiOver2);
			float wave = (float)Math.Cos(Projectile.localAI[0] * 0.3f) * 3.2f;
			Projectile.position += side * wave;
			Projectile.rotation = (forward + side * wave * 0.25f).ToRotation() + MathHelper.PiOver2;
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, 0, 100, default, 0.9f).noGravity = true;
			}
		}

		// Three serpent bites on one enemy within 3 seconds constrict it: slowed, with a crushing burst of sand.
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			ReworkNPC r = target.GetGlobalNPC<ReworkNPC>();
			r.serpentHits++;
			r.serpentTime = 180;
			if (r.serpentHits >= 3) {
				r.serpentHits = 0;
				target.AddBuff(BuffID.Slow, 180);
				W5.Burst(Projectile.GetSource_FromThis(), target.Center, 60f, Projectile.damage * 2, 1f, Projectile.owner, W5Style.Sand, DamageClass.Ranged);
				SoundEngine.PlaySound(SoundID.NPCHit18 with { Pitch = -0.3f }, target.Center);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, lightColor, 0.35f, 0.08f);
			return false;
		}
	}
}
