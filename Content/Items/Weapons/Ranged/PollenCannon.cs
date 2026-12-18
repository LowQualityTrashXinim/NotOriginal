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
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Lobs pollen shells that plant flowers (up to three) which shoot petals at nearby enemies. Right-click detonates the flowers.</summary>
	public class PollenCannon : W5Gun
	{
		public override void SetDefaults() {
			Gun(80, 30, AmmoID.None, 10f, ItemRarityID.Lime, Item.sellPrice(gold: 7), SoundID.Item61, 54, 26);
			Item.useAmmo = AmmoID.None;
			Item.shoot = ModContent.ProjectileType<PollenShell>();
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) {
				return player.ownedProjectileCounts[ModContent.ProjectileType<PollenFlower>()] > 0;
			}
			return true;
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse != 2) {
				return true;
			}
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.ModProjectile is PollenFlower f) {
					f.Detonate();
				}
			}
			SoundEngine.PlaySound(SoundID.Item14, player.Center);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BloomCore>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Pollen Cannon shell: lobbed; sticks where it lands and blooms into a pollen flower.</summary>
	public class PollenShell : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.25f, 14f);
			Projectile.rotation += 0.15f;
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.NPCDeath1 with { Volume = 0.5f, Pitch = 0.5f }, Projectile.Center);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			int flower = ModContent.ProjectileType<PollenFlower>();
			Projectile oldest = null;
			int count = 0;
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.type == flower && p.owner == Projectile.owner) {
					count++;
					if (oldest == null || p.timeLeft < oldest.timeLeft) {
						oldest = p;
					}
				}
			}
			if (count >= 3) {
				oldest?.Kill();
			}
			Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center - Projectile.oldVelocity.SafeNormalize(Vector2.Zero) * 6f, Vector2.Zero, flower,
				Projectile.damage / 2, 0f, Projectile.owner);
		}
	}

	/// <summary>Pollen flower: a planted bloom that shoots petals at nearby enemies for 4 seconds. Right-click the cannon to detonate them all.</summary>
	public class PollenFlower : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 28;
			Projectile.height = 28;
			Projectile.friendly = false;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.localAI[0]++;
			Projectile.scale = Math.Min(1f, Projectile.localAI[0] / 12f);
			Projectile.rotation += 0.02f;
			Lighting.AddLight(Projectile.Center, 0.6f, 0.3f, 0.45f);
			if (Projectile.owner == Main.myPlayer && Projectile.localAI[0] > 12 && Projectile.localAI[0] % 18 == 0) {
				NPC t = TargetingHelper.ClosestTarget(Projectile.Center, 420f, true);
				if (t != null) {
					Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center, (t.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 10f,
						ModContent.ProjectileType<StormPetal>(), Projectile.damage, 0f, Projectile.owner, Main.rand.NextBool() ? 1 : -1);
					p.DamageType = DamageClass.Ranged;
					p.localAI[0] = 18; // skip the spiral: aim straight away
				}
			}
		}

		/// <summary>Detonate: owner client only.</summary>
		public void Detonate() {
			W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 90f, Projectile.damage * 3, 3f, Projectile.owner, W5Style.Petal, DamageClass.Ranged);
			Projectile.Kill();
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, Color.White, 0.5f), Projectile.rotation, tex.Size() / 2f,
				Projectile.scale, SpriteEffects.None, 0);
			return false;
		}
	}
}
