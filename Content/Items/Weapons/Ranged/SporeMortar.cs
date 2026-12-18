using System;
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
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	public class SporeMortar : W5Gun
	{
		public override void SetDefaults() {
			Gun(20, 34, AmmoID.None, 9f, ItemRarityID.Green, Item.sellPrice(gold: 1), SoundID.Item61, 46, 26);
			Item.useAmmo = AmmoID.None;
			Item.shoot = ModContent.ProjectileType<MushroomBomb>();
		}

		// Right-click detonates every bomb you have out.
		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) => player.altFunctionUse != 2 || player.ownedProjectileCounts[Item.shoot] > 0;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse != 2) {
				return true;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == type && p.owner == player.whoAmI) {
					p.Kill();
				}
			}
			return false;
		}

		public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(12).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Spore Mortar bomb: bounces twice, then bursts into a spore cloud and spores.</summary>
	public class MushroomBomb : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.rotation += Projectile.velocity.X * 0.06f;
			Lighting.AddLight(Projectile.Center, 0.1f, 0.2f, 0.5f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 2) {
				return true;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y * 0.6f;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X * 0.8f;
			}
			return false;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item14 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
			for (int i = 0; i < 12; i++) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.GlowingMushroom, 0, 0, 100, default, 1.3f).noGravity = true;
			}
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			Projectile cloud = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero, ModContent.ProjectileType<FriendlySporeCloud>(),
				Projectile.damage / 3, 0f, Projectile.owner, 1.1f);
			cloud.DamageType = DamageClass.Ranged;
			for (int i = 0; i < 3; i++) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, new Vector2(Main.rand.NextFloat(-4f, 4f), Main.rand.NextFloat(-6f, -3f)),
					ModContent.ProjectileType<FriendlySpore>(), Projectile.damage / 2, 0f, Projectile.owner);
			}
		}
	}
}
