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
	/// <summary>A lantern (4 s, cap 1) with five moths circling it; moths dive at enemies within 15 tiles of the lantern.</summary>
	public class MothLanternTome : SimpleMagicWeapon
	{
		public override void SetDefaults() => Defaults(90, 16, 30, ModContent.ProjectileType<MothLantern>(), 1f, ItemRarityID.Cyan, Item.sellPrice(gold: 10), SoundID.Item44, false);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && (p.type == type || p.type == ModContent.ProjectileType<LanternMothSwarm>())) {
					p.Kill();
				}
			}
			int lantern = Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			for (int i = 0; i < 5; i++) {
				Projectile.NewProjectile(source, Main.MouseWorld, Main.rand.NextVector2Circular(4f, 4f), ModContent.ProjectileType<LanternMothSwarm>(), damage, knockback, player.whoAmI, lantern, i);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PenumbralSilk>(12).AddIngredient(ItemID.SpellTome).AddTile(TileID.Bookcases).Register();
		}
	}

	public class MothLantern : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = false;
			Projectile.penetrate = -1;
		}

		public override bool? CanDamage() => false;

		public override void AI() {
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 20f);
			Lighting.AddLight(Projectile.Center, 1f, 0.85f, 0.5f);
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 220, 150), 1.6f);
			return false;
		}
	}

	/// <summary>Moth Lantern moth. ai[0] = lantern projectile index, ai[1] = slot.</summary>
	public class LanternMothSwarm : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Summon/MothMinion";

		public override void SetStaticDefaults() => Main.projFrames[Type] = 2;

		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile lantern = Main.projectile[(int)Projectile.ai[0]];
			if (!lantern.active || lantern.type != ModContent.ProjectileType<MothLantern>()) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = Math.Min(Projectile.timeLeft, lantern.timeLeft);
			NPC t = TargetingHelper.ClosestTarget(lantern.Center, 240f);
			Vector2 want = t != null ? t.Center : lantern.Center + (Main.GameUpdateCount * 0.08f + Projectile.ai[1] * MathHelper.TwoPi / 5f).ToRotationVector2() * 50f;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (want - Projectile.Center).SafeNormalize(Vector2.Zero) * (t != null ? 13f : 8f), 0.12f);
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
			if (++Projectile.frameCounter > 4) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 2;
			}
		}
	}
}
