using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class MirageKhopesh : ModItem
	{
		public override void SetDefaults() {
			Item.width = 44;
			Item.height = 44;
			Item.damage = 21;
			Item.DamageType = DamageClass.Melee;
			Item.useTime = 22;
			Item.useAnimation = 22;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 4.5f;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.shoot = ModContent.ProjectileType<SandCrescent>();
			Item.shootSpeed = 10f;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback) {
			damage = (int)(damage * 0.7f);
		}

		/// <summary>Swinging while moving fast leaves a row of three crescents along your path instead of one.</summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (Math.Abs(player.velocity.X) < 6f) {
				return true;
			}
			for (int k = 0; k < 3; k++) {
				Vector2 at = position - player.velocity * (k * 5f);
				Projectile.NewProjectile(source, at, velocity, type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Mirage Khopesh crescent: hangs invisibly where you swung, then appears and flies.</summary>
	public class SandCrescent : ModProjectile
	{
		public const int Delay = 18;
		private ref float Timer => ref Projectile.localAI[0];

		public override void SetDefaults() {
			Projectile.width = 34;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = 3;
			Projectile.timeLeft = Delay + 40;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool ShouldUpdatePosition() => Timer >= Delay;

		public override bool? CanDamage() => Timer >= Delay ? null : false;

		public override void AI() {
			Timer++;
			Projectile.rotation = Projectile.velocity.ToRotation();
			Projectile.Opacity = Timer < Delay ? Timer / Delay * 0.4f : 1f;
			if (Timer == Delay) {
				SoundEngine.PlaySound(SoundID.Item60 with { Volume = 0.4f }, Projectile.Center);
			}
			if (Timer >= Delay && Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Sand, 0, 0, 100, default, 1f).noGravity = true;
			}
		}

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, new Color(255, 230, 170), 0.5f) * Projectile.Opacity;
	}
}
