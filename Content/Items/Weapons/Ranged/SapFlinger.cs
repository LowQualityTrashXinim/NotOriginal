using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class SapFlinger : ModItem
	{
		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.damage = 14;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 26;
			Item.useAnimation = 26;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.noMelee = true;
			Item.noUseGraphic = false;
			Item.knockBack = 1f;
			Item.value = Item.sellPrice(silver: 40);
			Item.rare = ItemRarityID.Blue;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<SapGlob>();
			Item.shootSpeed = 9f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CrownedGel>(6).AddIngredient(ItemID.Gel, 15).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Sap Flinger: non-boss enemies are slowed.</summary>
	public class Sapped : NPCDebuff { }

	/// <summary>Sap Flinger glob: arcs and slows what it hits.</summary>
	public class SapGlob : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 180;
		}

		public override void AI() {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.25f, 12f);
			Projectile.rotation += 0.1f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(ModContent.BuffType<Sapped>(), 180);
			hitNPC = true;
		}

		private bool hitNPC;

		public override void OnKill(int timeLeft) {
			if (!hitNPC && timeLeft > 0 && Projectile.owner == Main.myPlayer) {
				Vector2 spot = Projectile.Center;
				if (WorldHelper.TryFindGround(spot.X, spot.Y, out float g) && g - spot.Y < 80f) {
					int puddle = ModContent.ProjectileType<SapPuddle>();
					Projectile oldest = null;
					int n = 0;
					foreach (Projectile p in Main.ActiveProjectiles) {
						if (p.type == puddle && p.owner == Projectile.owner) {
							n++;
							if (oldest == null || p.timeLeft < oldest.timeLeft) {
								oldest = p;
							}
						}
					}
					if (n >= 3) {
						oldest?.Kill();
					}
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), new Vector2(spot.X, g - 6f), Vector2.Zero, puddle, Math.Max(1, Projectile.damage / 3), 0f, Projectile.owner);
				}
			}
			for (int i = 0; i < 6; i++) {
				Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Honey);
			}
		}
	}

	/// <summary>Sap Flinger: a sticky puddle left where a glob lands. Slows (Sapped) and lightly damages what walks through it.</summary>
	public class SapPuddle : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 70;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.Opacity = Math.Min(1f, Math.Min(Projectile.timeLeft / 30f, (240 - Projectile.timeLeft) / 8f));
			if (Main.rand.NextBool(10)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Honey, 0, -0.5f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(ModContent.BuffType<Sapped>(), 120);

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(230, 170, 70), 0.3f) * Projectile.Opacity;
	}
}
