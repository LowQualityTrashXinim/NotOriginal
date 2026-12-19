using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Recorded Line reward. Every shot also draws an ink line through everything in front of it for 40% damage.</summary>
	public class RedactedRifle : W5Gun
	{
		int shots;

		public override void SetDefaults() => Gun(140, 18, AmmoID.Bullet, 16f, ItemRarityID.Red, Item.sellPrice(gold: 15), SoundID.Item40, 62, 22);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			shots++;
			Vector2 aim = velocity.SafeNormalize(Vector2.UnitX);
			W5.Beam(source, position, position + aim * 800f, damage * 2 / 5, player.whoAmI, W5Style.Ink, DamageClass.Ranged);
			return true;
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Recorded, ModContent.ItemType<StarchartVellum>(), 8).Register();
		}
	}
}
