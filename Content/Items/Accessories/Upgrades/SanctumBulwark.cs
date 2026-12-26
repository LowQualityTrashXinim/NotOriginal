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
	/// <summary>Sanctum Bulwark, made from the Prismatic Bulwark.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class SanctumBulwark : PrismaticBulwark
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;
		protected override int Defense => 9;

		protected override int Barrier => 55;
		protected override float FullBonus => 0.1f;
		float before;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) => before = p.GetModPlayer<AegisPlayer>().barrier;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			if (before < 1f) return;
			for (int i = 0; i < 4; i++) Bolt(p, p.Center, p.Center + (MathHelper.PiOver2 * i + 0.6f).ToRotationVector2(), Pct(Weapon(p), 0.6f), W5Style.Light, 10f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<PrismaticBulwark>().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ItemID.Ectoplasm, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
