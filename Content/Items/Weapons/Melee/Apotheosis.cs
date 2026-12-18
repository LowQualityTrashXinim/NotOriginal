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
	/// <summary>
	/// Swings call three holy spears down on the cursor. Spear hits build Ascension.
	/// At full Ascension, right-click to call Judgment: a ring of twelve spears that converge on the cursor.
	/// </summary>
	public class Apotheosis : W5Sword
	{
		public override void SetDefaults() {
			Sword(420, 18, 7f, ItemRarityID.Purple, Item.sellPrice(gold: 40), 70);
			Item.shoot = ModContent.ProjectileType<HolySpear>();
			Item.shootSpeed = 1f;
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				return player.GetModPlayer<Wave6WeaponPlayer>().ascension >= Wave6WeaponPlayer.AscensionMax;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 at = Main.MouseWorld;
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			if (player.altFunctionUse == 2) {
				w.ascension = 0;
				for (int i = 0; i < 12; i++) {
					Vector2 from = at + (i * MathHelper.TwoPi / 12).ToRotationVector2() * 520f;
					Projectile p = Projectile.NewProjectileDirect(source, from, (at - from).SafeNormalize(Vector2.UnitY) * 14f, type, damage, 3f, player.whoAmI, float.MaxValue);
					p.tileCollide = false;
					p.timeLeft = 37;
				}
				W5.Beam(source, at - new Vector2(0, 900f), at + new Vector2(0, 200f), damage * 3, player.whoAmI, W5Style.Light, DamageClass.Melee, 30);
				SoundEngine.PlaySound(SoundID.Item29, at);
				return false;
			}
			for (int i = -1; i <= 1; i++) {
				Vector2 from = at + new Vector2(i * 80f + Main.rand.NextFloat(-20, 20), -700f);
				Projectile.NewProjectile(source, from, (at - from).SafeNormalize(Vector2.UnitY) * 16f, type, damage / 2, 2f, player.whoAmI, at.Y);
			}
			return false;
		}

		public override void HoldItem(Player player) {
			if (player.GetModPlayer<Wave6WeaponPlayer>().ascension >= Wave6WeaponPlayer.AscensionMax && Main.rand.NextBool(2)) {
				Dust.NewDustPerfect(player.Center + Main.rand.NextVector2CircularEdge(30f, 30f), DustID.GoldFlame, new Vector2(0, -1f), 100, default, 1.1f).noGravity = true;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Godspark>(16).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Apotheosis: a holy spear that falls on the cursor, lodges in the ground, then bursts. Hits build Ascension.</summary>
	public class HolySpear : ModProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 14;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 120;
			Projectile.extraUpdates = 1;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		// ai[0] = target Y: the spear only collides with tiles once it is near that height, so it can be called down from above.
		public override void AI() {
			if (Projectile.ai[1] == 1) {
				Projectile.velocity = Vector2.Zero;
				Projectile.Opacity = Projectile.timeLeft / 20f;
				return;
			}
			Projectile.tileCollide = Projectile.Center.Y > Projectile.ai[0] - 16f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Lighting.AddLight(Projectile.Center, 1f, 0.95f, 0.7f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			Lodge();
			return false;
		}

		private void Lodge() {
			if (Projectile.ai[1] == 1) {
				return;
			}
			Projectile.ai[1] = 1;
			Projectile.timeLeft = 20;
			Projectile.position += Projectile.velocity.SafeNormalize(Vector2.Zero) * 8f;
			if (Projectile.owner == Main.myPlayer) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 70f, Projectile.damage / 2, 2f, Projectile.owner, W5Style.Light, DamageClass.Melee);
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer) {
				Wave6WeaponPlayer w = Main.player[Projectile.owner].GetModPlayer<Wave6WeaponPlayer>();
				w.AddAscension(1);
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(255, 250, 220, 150), Projectile.ai[1] == 1 ? 0f : 0.5f, 0.06f);
			return false;
		}
	}

	/// <summary>Apotheosis's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class ApotheosisSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Apotheosis>();

		protected override Color BackColor => new Color(170, 120, 30);
		protected override Color MiddleColor => new Color(255, 210, 90);
		protected override Color FrontColor => new Color(255, 250, 220);
		protected override float ScaleAdder => 1.2f;
		protected override float ScaleMulti => 1f;
		protected override int MaxHits => -1;
	}
}
