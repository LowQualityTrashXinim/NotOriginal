using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Magic
{
	public class MorningDewWand : SimpleMagicWeapon
	{
		public override void SetStaticDefaults() => Item.staff[Type] = true;

		public override void SetDefaults() => Defaults(13, 4, 18, ModContent.ProjectileType<DewDrop>(), 9f, ItemRarityID.Blue, Item.sellPrice(silver: 40), SoundID.Item21);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CrownedGel>(5).AddIngredient(ItemID.Daybloom, 2).AddIngredient(ItemID.BottledWater).AddTile(TileID.WorkBenches).Register();
		}
	}

	/// <summary>Morning Dew Wand drop: one in three hits heals the caster 1 life.</summary>
	public class DewDrop : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 8;
			Projectile.height = 8;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 120;
		}

		public override void AI() {
			Projectile.velocity.Y += 0.05f;
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (Projectile.owner == Main.myPlayer && Main.rand.NextBool(3) && target.lifeMax > 5) {
				Main.player[Projectile.owner].Heal(1);
			}
		}
	}
}
