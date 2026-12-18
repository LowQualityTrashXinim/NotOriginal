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
	/// <summary>Bullets leave a frozen trail (see Wave5GlobalProjectile).</summary>
	public class FrostboreRifle : W5Gun
	{
		public override void SetDefaults() => Gun(64, 26, AmmoID.Bullet, 13f, ItemRarityID.Pink, Item.sellPrice(gold: 5), SoundID.Item40, 62, 24);

		public override Vector2? HoldoutOffset() => new Vector2(-8f, 0f);

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddIngredient(ItemID.SoulofFright, 5).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
