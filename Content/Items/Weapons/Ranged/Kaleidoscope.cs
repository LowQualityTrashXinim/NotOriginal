using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Three bullets in a turning triangle that meet at the cursor.</summary>
	public class Kaleidoscope : W5Gun
	{
		public override void SetDefaults() => Gun(38, 16, AmmoID.Bullet, 11f, ItemRarityID.Pink, Item.sellPrice(gold: 3), SoundID.Item11);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave5Player w5 = player.GetModPlayer<Wave5Player>();
			w5.kaleidoAngle += 0.7f;
			Vector2 aim = Main.MouseWorld;
			// Tag the volley: if all three bullets hit the same enemy, it bursts into a prism (see Wave5GlobalProjectile).
			Wave6WeaponPlayer w6 = player.GetModPlayer<Wave6WeaponPlayer>();
			w6.kaleidoVolley = (w6.kaleidoVolley + 1) % 100000;
			for (int i = 0; i < 3; i++) {
				Vector2 from = position + (w5.kaleidoAngle + MathHelper.TwoPi * i / 3f).ToRotationVector2() * 22f;
				Vector2 v = (aim - from).SafeNormalize(velocity.SafeNormalize(Vector2.UnitX)) * velocity.Length();
				Projectile b = Projectile.NewProjectileDirect(source, from, v, type, damage, knockback, player.whoAmI);
				b.GetGlobalProjectile<Wave5GlobalProjectile>().kaleidoVolley = w6.kaleidoVolley;
			}
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RoyalGelatin>(6).AddIngredient<PrismShard>(14).AddRecipeGroup(RecipeGroupID.IronBar, 8).AddTile(TileID.Anvils).Register();
		}
	}
}
