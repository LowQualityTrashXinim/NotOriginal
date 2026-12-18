using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class BloomSceptre : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(64, 14, 24, ModContent.ProjectileType<BloomBud>(), 1f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item8);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			// Casting on one of your buds feeds it instead (up to twice): four more petals each time.
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI && Vector2.Distance(p.Center, Main.MouseWorld) < 50f && p.ModProjectile is BloomBud bud && bud.Feed()) {
					return false;
				}
			}
			Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage, knockback, player.whoAmI);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient<ArchiveFragment>(6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Bloom Sceptre bud: swells at the cursor, then bursts into eight homing petals.</summary>
	public class BloomBud : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.friendly = false;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
		}

		public override void AI() {
			Projectile.velocity = Vector2.Zero;
			Projectile.scale = 0.6f + (50 - Projectile.timeLeft) / 50f * 0.6f;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Grass, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			int petals = 8 + (int)Projectile.ai[0] * 4;
			for (int i = 0; i < petals; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, (MathHelper.TwoPi * i / petals).ToRotationVector2() * 7f,
					ModContent.ProjectileType<Petal>(), (int)(Projectile.damage * 0.6f), 1f, Projectile.owner);
			}
		}

		/// <summary>ai[0] = times this bud has been fed by another cast (up to 2); each adds four petals and resets its growth.</summary>
		public bool Feed() {
			if (Projectile.ai[0] >= 2) {
				return false;
			}
			Projectile.ai[0]++;
			Projectile.timeLeft = 50;
			Projectile.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Grass with { Pitch = 0.4f }, Projectile.Center);
			return true;
		}
	}
}
