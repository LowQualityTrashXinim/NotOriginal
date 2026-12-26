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
	/// <summary>Champion's Rondache, made from the Mirrored Rondache.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class ChampionsRondache : MirroredRondache
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;
		protected override int Defense => 12;

		protected override int Guard => 12;
		protected override float Answer => 0.8f;
		int pride, prideTime;

		protected override void Update(Player p) {
			base.Update(p);
			if (prideTime <= 0) return;
			if (--prideTime == 0) pride = 0;
			p.GetDamage(DamageClass.Generic) += 0.03f * pride;
			p.statDefense += 2 * pride;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			base.OnHurt(p, info);
			pride = Math.Min(5, pride + 1);
			prideTime = 600;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirroredRondache>().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ItemID.SoulofSight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
