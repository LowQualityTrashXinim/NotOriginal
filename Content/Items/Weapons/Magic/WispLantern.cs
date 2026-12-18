using System;
using System.Collections.Generic;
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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Hold to gather up to five wisps around the cursor (mana for each); release to send them hunting.</summary>
	public class WispLantern : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(20, 4, 20, ModContent.ProjectileType<LanternChannel>(), 1f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item8);
			Item.width = 22;
			Item.height = 30;
			Item.channel = true;
			Item.useStyle = ItemUseStyleID.Shoot;
		}

		public override bool CanShoot(Player player) => player.ownedProjectileCounts[Item.shoot] == 0;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WispWax>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Wisp Lantern: held while channeling. Gathers a wisp around the cursor every 18 ticks (mana each), up to 5; release sends them all.</summary>
	public class LanternChannel : ChargeHeld
	{
		protected override int MaxCharge => 90;

		protected override void ChargeEffects(Player owner, Vector2 aim, float charge) {
			if (Projectile.owner != Main.myPlayer || Projectile.localAI[0] % 18 != 0) {
				return;
			}
			int wisp = ModContent.ProjectileType<LanternWisp>();
			int waiting = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == wisp && p.owner == owner.whoAmI && p.ai[0] == 0) {
					waiting++;
				}
			}
			if (waiting < 5 && owner.CheckMana(owner.HeldItem, 4, true)) {
				owner.manaRegenDelay = (int)owner.maxRegenDelay;
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Main.MouseWorld, Vector2.Zero, wisp, Projectile.damage, 0f, owner.whoAmI, 0, waiting);
				SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.5f, Pitch = 0.2f * waiting }, Main.MouseWorld);
			}
		}

		protected override void Release(Player owner, Vector2 aim, float charge) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == ModContent.ProjectileType<LanternWisp>() && p.owner == owner.whoAmI && p.ai[0] == 0) {
					p.ai[0] = 1;
					p.netUpdate = true;
				}
			}
		}
	}

	/// <summary>A wisp that circles the cursor (ai[0] = 0, ai[1] = slot) until released (ai[0] = 1), then hunts.</summary>
	public class LanternWisp : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 2;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 400;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.ai[0] == 1 ? null : false;

		public override void AI() {
			Lighting.AddLight(Projectile.Center, 0.2f, 0.6f, 0.5f);
			if (Projectile.ai[0] == 0) {
				if (Projectile.owner == Main.myPlayer) {
					float a = Main.GlobalTimeWrappedHourly * 4f + Projectile.ai[1] * MathHelper.TwoPi / 5f;
					Vector2 want = Main.MouseWorld + a.ToRotationVector2() * 40f;
					Projectile.velocity = (want - Projectile.Center) * 0.3f;
					if (Main.GameUpdateCount % 10 == 0) {
						Projectile.netUpdate = true;
					}
				}
				Projectile.timeLeft = Math.Max(Projectile.timeLeft, 200);
				Player owner = Main.player[Projectile.owner];
				if (!owner.channel && Projectile.localAI[1]++ > 30) {
					Projectile.ai[0] = 1; // released by some other path (e.g. the lantern was swapped away)
				}
				return;
			}
			NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
			if (t != null) {
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 13f, 0.1f);
			}
			else if (Projectile.velocity.LengthSquared() < 4f) {
				Projectile.velocity = Main.rand.NextVector2CircularEdge(4f, 4f);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(180, 255, 235, 120), 0.5f, 0.08f);
			return false;
		}
	}
}
