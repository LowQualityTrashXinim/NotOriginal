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

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class HourglassOfSand : SimpleMagicWeapon
	{
		public override void SetDefaults() {
			Defaults(16, 4, 8, ModContent.ProjectileType<SandGrain>(), 1f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item13);
			Item.width = 22;
			Item.height = 30;
		}

		// Grains that land pile up as sand; right-click turns the hourglass, collapsing the pile into a sandstorm at the cursor.
		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || player.GetModPlayer<Wave6WeaponPlayer>().sandPile >= 10;

		public override void HoldItem(Player player) {
			int pile = player.GetModPlayer<Wave6WeaponPlayer>().sandPile;
			if (pile >= 10 && Main.rand.NextFloat() < pile / 120f) {
				Dust.NewDustDirect(player.position, player.width, player.height, DustID.Sand, 0, -1f, 100, default, 0.9f).noGravity = true;
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 target = Main.MouseWorld;
			if (player.altFunctionUse == 2) {
				Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
				W5.Burst(source, target, 70f + w.sandPile * 2f, damage * (2 + w.sandPile / 6), 6f, player.whoAmI, W5Style.Sand, DamageClass.Magic);
				SoundEngine.PlaySound(SoundID.Item45 with { Pitch = -0.4f }, target);
				w.sandPile = 0;
				return false;
			}
			for (int i = 0; i < 2; i++) {
				Vector2 from = new Vector2(target.X + Main.rand.NextFloat(-28f, 28f), target.Y - 360f);
				Projectile.NewProjectile(source, from, new Vector2(0, 4f), type, damage, knockback, player.whoAmI, target.Y - 60f);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddIngredient(ItemID.Glass, 10).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Hourglass of Sand grain.</summary>
	public class SandGrain : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
			Projectile.tileCollide = false;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.35f, 14f);
			if (Projectile.Center.Y > Projectile.ai[0]) {
				Projectile.tileCollide = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.localAI[1] = 1;

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 3; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand).noGravity = true;
			}
			// Grains that land (rather than hit something) pile up for the Hourglass's right-click.
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[1] == 0 && timeLeft > 0) {
				Wave6WeaponPlayer w = Main.player[Projectile.owner].GetModPlayer<Wave6WeaponPlayer>();
				w.sandPile = Math.Min(Wave6WeaponPlayer.SandPileMax, w.sandPile + 1);
			}
		}
	}
}
