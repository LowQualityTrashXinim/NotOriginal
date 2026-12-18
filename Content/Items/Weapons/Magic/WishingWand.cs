using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	/// <summary>Stars orbit the cursor (8 s, cap 5, they hurt on contact). Right-click launches them all as homing stars.</summary>
	public class WishingWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(16, 6, 22, ModContent.ProjectileType<WishStar>(), 1f, ItemRarityID.Blue, Item.sellPrice(silver: 60), SoundID.Item9);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.owner == player.whoAmI && p.type == Item.shoot && p.ai[0] == 0f) {
						p.ai[0] = 1f;
						p.timeLeft = 120;
						p.netUpdate = true;
					}
				}
				SoundEngine.PlaySound(SoundID.Item105, player.Center);
				return false;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			R2.Cap(player.whoAmI, type, 5);
			Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI, 0f, Main.rand.NextFloat(MathHelper.TwoPi));
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.GoldBar, 8).AddTile(TileID.Anvils).Register();
			CreateRecipe().AddIngredient(ItemID.FallenStar, 5).AddIngredient(ItemID.PlatinumBar, 8).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Wishing Wand star. ai[0]: 0 orbiting the cursor, 1 launched (homing). ai[1] = orbit angle.</summary>
	public class WishStar : ModProjectile
	{
		public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.FallingStar;

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 480;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
			Projectile.scale = 0.6f;
		}

		public override void AI() {
			if (Projectile.ai[0] == 0f) {
				Player owner = Main.player[Projectile.owner];
				if (owner.HeldItem.type != ModContent.ItemType<WishingWand>()) {
					Projectile.Kill();
					return;
				}
				Vector2 cursor = Projectile.owner == Main.myPlayer ? Main.MouseWorld : Projectile.Center;
				Projectile.ai[1] += 0.06f;
				Vector2 want = cursor + Projectile.ai[1].ToRotationVector2() * 48f;
				Projectile.velocity = (want - Projectile.Center) * 0.2f;
				if (Projectile.owner == Main.myPlayer && Main.GameUpdateCount % 10 == 0) {
					Projectile.netUpdate = true;
				}
			}
			else {
				Projectile.penetrate = 1;
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 700f);
				Vector2 dir = t != null ? (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) : Projectile.velocity.SafeNormalize(Vector2.UnitY);
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, dir * 14f, 0.12f);
			}
			Projectile.rotation += 0.15f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.55f, 0.2f);
			if (Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(Projectile.Center, DustID.YellowStarDust, Vector2.Zero, 100, default, 0.8f).noGravity = true;
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (Projectile.ai[0] == 0f) {
				modifiers.SourceDamage *= 0.5f;
			}
		}
	}
}
