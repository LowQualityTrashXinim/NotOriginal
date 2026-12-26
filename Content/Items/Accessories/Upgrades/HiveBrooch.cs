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
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Accessories.Upgrades
{
	/// <summary>Hive Brooch, made from the Mosquito Brooch.</summary>
	public class HiveBrooch : MosquitoBrooch
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Wait => 180;
		protected override float Share => 0.5f;
		protected override int Bug => ProjectileID.Wasp;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			p.AddBuff(BuffID.Honey, 300);
			for (int i = 0; i < 4; i++) Fire(p, ProjectileID.Bee, p.Center, Main.rand.NextVector2CircularEdge(4f, 4f), Pct(Weapon(p), 0.5f, 15));
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MosquitoBrooch>().AddIngredient(ItemID.HoneyComb).AddIngredient(ItemID.SoulofNight, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
