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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Swings draw a line of starlight through the cursor, alternating across and down. Where two lines cross, a star node bursts.</summary>
	public class Meridian : W5Sword
	{
		public override void SetDefaults() {
			Sword(185, 20, 6f, ItemRarityID.Red, Item.sellPrice(gold: 15), 60);
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 1f;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			Vector2 at = Main.MouseWorld;
			bool horizontal = !w.meridianLastHorizontal;
			Vector2 half = horizontal ? new Vector2(420f, 0) : new Vector2(0, 420f);
			W5.Beam(source, at - half, at + half, (int)(damage * 0.8f), player.whoAmI, W5Style.Star, DamageClass.Melee, 14);
			if (w.meridianLastTime > 0) {
				// The last line was the other orientation: find where the two lines cross.
				Vector2 cross = horizontal ? new Vector2(w.meridianLast.X, at.Y) : new Vector2(at.X, w.meridianLast.Y);
				if (Math.Abs(cross.X - at.X) <= 420f && Math.Abs(cross.Y - at.Y) <= 420f
					&& Math.Abs(cross.X - w.meridianLast.X) <= 420f && Math.Abs(cross.Y - w.meridianLast.Y) <= 420f) {
					Projectile.NewProjectile(source, cross, Vector2.Zero, ModContent.ProjectileType<StarNode>(), (int)(damage * 0.5f), 0f, player.whoAmI);
				}
			}
			w.meridianLast = at;
			w.meridianLastHorizontal = horizontal;
			w.meridianLastTime = 90;
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<StarchartVellum>(14).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Meridian: where two meridian lines cross, a star node forms and bursts into eight shards after half a second.</summary>
	public class StarNode : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 30;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.rotation += 0.2f;
			Projectile.scale = 0.6f + (30 - Projectile.timeLeft) / 30f * 0.8f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.8f, 1f);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item9, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			for (int i = 0; i < 8; i++) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (i * MathHelper.PiOver4).ToRotationVector2() * 12f,
					ModContent.ProjectileType<MeridianShard>(), Projectile.damage, 2f, Projectile.owner);
				p.DamageType = DamageClass.Melee;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, new Color(150, 210, 255));
			return false;
		}
	}

	public class MeridianShard : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 40;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 10f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(200, 230, 255, 100), 0.6f, 0.1f);
			return false;
		}
	}

	/// <summary>Meridian's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class MeridianSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Meridian>();

		protected override Color BackColor => new Color(20, 60, 120);
		protected override Color MiddleColor => new Color(100, 160, 240);
		protected override Color FrontColor => new Color(210, 235, 255);
		protected override float ScaleAdder => 1.1f;
		protected override float ScaleMulti => 0.8f;
		protected override int MaxHits => 6;
	}
}
