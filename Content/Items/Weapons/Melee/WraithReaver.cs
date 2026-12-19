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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Hits add orbiting souls (cap 5, harmless while orbiting). Right-click sends them all as homing spirits (100% each).</summary>
	public class WraithReaver : W5Sword
	{
		public override void SetDefaults() => Sword(120, 24, 5f, ItemRarityID.Cyan, Item.sellPrice(gold: 7), 54);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			Item.noMelee = player.altFunctionUse == 2;
			return player.altFunctionUse != 2 || player.ownedProjectileCounts[ModContent.ProjectileType<ReaverSoul>()] > 0;
		}

		public override bool? UseItem(Player player) {
			if (player.altFunctionUse == 2 && player.ItemAnimationJustStarted) {
				SoundEngine.PlaySound(SoundID.Zombie53 with { Volume = 0.6f }, player.Center);
				foreach (Projectile p in Main.ActiveProjectiles) {
					if (p.owner == player.whoAmI && p.type == ModContent.ProjectileType<ReaverSoul>() && p.ai[1] == 0f) {
						p.ai[1] = 1f;
						p.timeLeft = 150;
						p.netUpdate = true;
					}
				}
			}
			return null;
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			int type = ModContent.ProjectileType<ReaverSoul>();
			if (player.ownedProjectileCounts[type] < 5) {
				Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, type, player.GetWeaponDamage(Item), 2f, player.whoAmI, player.ownedProjectileCounts[type]);
				player.ownedProjectileCounts[type]++;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EldritchSigil>(4).AddIngredient(ItemID.Ectoplasm, 10).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Wraith Reaver soul. ai[0] = orbit slot, ai[1] = 0 orbiting / 1 released (homing).</summary>
	public class ReaverSoul : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 1200;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (Projectile.ai[1] == 0f) {
				if (owner.dead || owner.HeldItem.type != ModContent.ItemType<WraithReaver>()) {
					Projectile.Kill();
					return;
				}
				float a = Main.GameUpdateCount * 0.06f + Projectile.ai[0] * MathHelper.TwoPi / 5f;
				Vector2 want = owner.Center + a.ToRotationVector2() * 56f;
				Projectile.velocity = (want - Projectile.Center) * 0.25f;
				Projectile.timeLeft = Math.Max(Projectile.timeLeft, 60);
			}
			else {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 800f);
				Vector2 dir = t != null ? (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) : Projectile.velocity.SafeNormalize(Vector2.UnitY);
				Projectile.velocity = Vector2.Lerp(Projectile.velocity, dir * 15f, 0.12f);
			}
			Dust.NewDustPerfect(Projectile.Center, DustID.DungeonSpirit, -Projectile.velocity * 0.2f, 100, default, 1f).noGravity = true;
		}

		public override bool? CanDamage() => Projectile.ai[1] == 1f ? null : false;

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(130, 200, 255));
			return false;
		}
	}

	/// <summary>WraithReaver's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class WraithReaverSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<WraithReaver>();

		protected override Color BackColor => new Color(30, 70, 120);
		protected override Color MiddleColor => new Color(110, 190, 255);
		protected override Color FrontColor => new Color(210, 240, 255);
	}
}
