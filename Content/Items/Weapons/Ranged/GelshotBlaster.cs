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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Gel ammo. Blobs add gel stacks (slow). Every 5th shot is a spark: ignites and deals +20% per stack, consuming them.</summary>
	public class GelshotBlaster : W5Gun
	{
		public override void SetDefaults() {
			Gun(15, 22, AmmoID.Gel, 9f, ItemRarityID.Blue, Item.sellPrice(silver: 30), SoundID.Item13, 38, 22);
			Item.shoot = ModContent.ProjectileType<GelBlob>();
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			w.gelShots = (w.gelShots + 1) % 5;
			Projectile.NewProjectile(source, position, velocity, ModContent.ProjectileType<GelBlob>(), damage, knockback, player.whoAmI, w.gelShots == 0 ? 1f : 0f);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CrownedGel>(5).AddIngredient(ItemID.Gel, 30).AddRecipeGroup(RecipeGroupID.IronBar, 6).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Gelshot Blaster blob. ai[0] = 1: a spark that ignites and cashes in stuck gel.</summary>
	public class GelBlob : ModProjectile
	{
		private bool Spark => Projectile.ai[0] == 1f;

		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.15f, 12f);
			Projectile.rotation = Projectile.velocity.ToRotation();
			if (Spark) {
				Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Vector2.Zero, 100, default, 1.2f).noGravity = true;
			}
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (Spark) {
				modifiers.SourceDamage *= 1f + 0.2f * Wave7NPC.Of(target).gel;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			if (Spark) {
				target.AddBuff(BuffID.OnFire, 120 + m.gel * 30);
				m.gel = 0;
				SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.6f }, target.Center);
			}
			else {
				m.gel = Math.Min(8, m.gel + 1);
				target.AddBuff(BuffID.Slow, 120);
			}
		}

		public override Color? GetAlpha(Color lightColor) => Spark ? new Color(255, 180, 90, 200) : new Color(120, 170, 255, 200);
	}
}
