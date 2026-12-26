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
	/// <summary>Stormcopper Targe, made from the Copper Targe.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class StormcopperTarge : CopperTarge
	{
		protected override int Rarity => ItemRarityID.Orange;
		protected override int Silver => 200;
		protected override int Defense => 4;

		protected override int Zaps => 2;
		protected override float ZapShare => 0.7f;
		int rush;

		protected override void Update(Player p) {
			if (rush <= 0) return;
			rush--;
			p.GetDamage(DamageClass.Generic) += 0.06f;
			p.moveSpeed += 0.1f;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			base.OnHurt(p, info);
			rush = 240;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CopperTarge>().AddIngredient(ItemID.MeteoriteBar, 10).AddIngredient(ItemID.FallenStar, 5).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
