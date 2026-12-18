using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>A bullet that kills bursts out of the body toward the nearest enemy (see Wave5GlobalProjectile).</summary>
	public class EchoChamber : W5Gun
	{
		public override void SetDefaults() => Gun(44, 9, AmmoID.Bullet, 10f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item41, 50, 26);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EchoCrystal>(14).AddIngredient(ItemID.SoulofSight, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
