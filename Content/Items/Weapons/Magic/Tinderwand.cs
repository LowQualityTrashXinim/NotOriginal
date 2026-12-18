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
	/// <summary>Bouncing sparks; +15% against burning targets; a burning kill throws three sparks.</summary>
	public class Tinderwand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(10, 4, 22, ModContent.ProjectileType<TinderSpark>(), 8f, ItemRarityID.White, Item.sellPrice(silver: 20), SoundID.Item8);

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.Wood, 8).AddIngredient(ItemID.Torch, 20).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class TinderSpark : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.timeLeft = 150;
			Projectile.scale = 0.5f;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.18f, 10f);
			Dust.NewDustPerfect(Projectile.Center, DustID.Torch, Vector2.Zero, 100, default, 1.1f).noGravity = true;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.25f, 0f);
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 2) {
				return true;
			}
			if (Projectile.velocity.X != oldVelocity.X) {
				Projectile.velocity.X = -oldVelocity.X;
			}
			if (Projectile.velocity.Y != oldVelocity.Y) {
				Projectile.velocity.Y = -oldVelocity.Y * 0.7f;
			}
			return false;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (target.onFire || target.onFire2 || target.onFire3) {
				modifiers.SourceDamage *= 1.15f;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			bool burning = target.onFire || target.onFire2 || target.onFire3;
			target.AddBuff(BuffID.OnFire, 180);
			if (burning && target.life <= 0 && Projectile.owner == Main.myPlayer) {
				for (int i = 0; i < 3; i++) {
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, new Vector2(Main.rand.NextFloat(-4f, 4f), -5f), Type, Projectile.damage, 0f, Projectile.owner);
				}
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 150, 50));
			return false;
		}
	}
}
