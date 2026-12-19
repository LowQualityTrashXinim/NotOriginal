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
	/// <summary>Five pellets; each hit plants a seed (2 s fuse, reset by new seeds). The sprout bursts for 40% of each planting pellet's damage.</summary>
	public class OvergrowthShotgun : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(22, 40, AmmoID.Bullet, 8f, ItemRarityID.Lime, Item.sellPrice(gold: 6), SoundID.Item36, 54, 22);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			for (int i = 0; i < 5; i++) {
				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(0.2f) * Main.rand.NextFloat(0.85f, 1.1f), type, damage, knockback, player.whoAmI);
			}
			return false;
		}

		public void AmmoHit(Projectile p, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			m.seeds = Math.Min(15, m.seeds + 1);
			m.seedDamage += damageDone * 2 / 5;
			m.seedTime = 120;
			m.seedOwner = p.owner;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BulbPetal>(6).AddIngredient(ItemID.ChlorophyteBar, 14).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
