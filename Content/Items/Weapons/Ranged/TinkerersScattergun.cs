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
	/// <summary>Four-pellet shotgun; point-blank (within 10 tiles) pellets deal +50%.</summary>
	public class TinkerersScattergun : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(10, 40, AmmoID.Bullet, 7f, ItemRarityID.Blue, Item.sellPrice(silver: 50), SoundID.Item36, 44, 22);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 4; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.22f) * Main.rand.NextFloat(0.85f, 1.1f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public void AmmoModifyHit(Projectile p, NPC target, ref NPC.HitModifiers modifiers) {
			if (target.Distance(Main.player[p.owner].Center) < 160f) {
				modifiers.SourceDamage *= 1.5f;
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<WatchersIris>(5).AddRecipeGroup(RecipeGroupID.IronBar, 15).AddIngredient(ItemID.Lens, 4).AddTile(TileID.Anvils).Register();
		}
	}
}
