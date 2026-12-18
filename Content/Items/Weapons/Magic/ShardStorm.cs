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
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class ShardStorm : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(220, 20, 26, ModContent.ProjectileType<StormShard>(), 1f, ItemRarityID.Purple, Item.sellPrice(gold: 25), SoundID.Item101);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Vector2 center = Main.MouseWorld;
			float spin = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < 8; i++) {
				Vector2 from = center + (spin + MathHelper.TwoPi * i / 8f).ToRotationVector2() * 200f;
				Projectile.NewProjectile(source, from, Vector2.Zero, type, damage, knockback, player.whoAmI, center.X, center.Y);
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Shard Storm shard. Hangs on a ring, then flies through the centre (ai[0], ai[1]).</summary>
	public class StormShard : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/ParadoxShard";

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 3;
			Projectile.timeLeft = 70;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage() => Projectile.timeLeft <= 50 ? null : false;

		public override void AI() {
			Vector2 center = new Vector2(Projectile.ai[0], Projectile.ai[1]);
			Vector2 to = (center - Projectile.Center).SafeNormalize(Vector2.UnitY);
			if (Projectile.timeLeft > 50) {
				Projectile.velocity = Vector2.Zero;
				Projectile.rotation = to.ToRotation() + MathHelper.PiOver2;
				Projectile.Opacity = (70 - Projectile.timeLeft) / 20f;
			}
			else if (Projectile.timeLeft == 50) {
				Projectile.velocity = to * 18f;
				SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.3f }, Projectile.Center);
			}
		}

		public override Color? GetAlpha(Color lightColor) => new Color(230, 235, 255, 170) * Projectile.Opacity;
	}
}
