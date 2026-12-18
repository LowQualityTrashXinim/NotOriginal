using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	public class Mirrorpike : W5SpearItem
	{
		public override void SetDefaults() => Spear(260, 20, ModContent.ProjectileType<MirrorpikeProjectile>(), ItemRarityID.Purple, Item.sellPrice(gold: 25));

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
			Projectile.NewProjectile(source, position, -velocity, type, damage, knockback, player.whoAmI, 0f, 0f, 1f);
			return false;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirrorEssence>(14).AddIngredient(ItemID.LunarBar, 8).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	/// <summary>Mirrorpike thrust. The mirrored copy (ai[2] = 1) thrusts behind you.</summary>
	public class MirrorpikeProjectile : W5Spear
	{
		protected override float MaxReach => 130f;

		protected override void ExtraAI(Player player) {
			Lighting.AddLight(Projectile.Center, 0.5f, 0.55f, 0.7f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Silver, 0, 0, 100, default, 1f).noGravity = true;
			}
		}
	}
}
