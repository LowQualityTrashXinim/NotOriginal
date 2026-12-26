using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Common.Utils;
using NotOriginal.Content.Buffs.Gear;
using NotOriginal.Content.Items.Accessories.Ores;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Banker's Signet, made from the Midas Signet.</summary>
	public class BankersSignet : MidasSignet
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;

		protected override int Cap => 8;

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) {
			if (Real(target) && Main.rand.NextBool(5)) Item.NewItem(Src(p), target.Hitbox, ItemID.SilverCoin, Main.rand.Next(5, 16));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MidasSignet>().AddIngredient(ItemID.Bone, 20).AddRecipeGroup("NotOriginal:EvilBar", 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
