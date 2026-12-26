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
	/// <summary>Blightcopper Torc, made from the Toxin Vambrace.</summary>
	public class BlightcopperTorc : ToxinVambrace
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int OneIn => 3;
		protected override float SickBonus => 0.12f;
		protected override float BurstShare => 0.6f;

		public override void ModifyHurt(Player p, ref Player.HurtModifiers m) {
			if (Attacker(m.DamageSource) is NPC n && Sick(n)) m.FinalDamage *= 0.88f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ToxinVambrace>().AddIngredient(ItemID.VialofVenom, 15).AddIngredient(ItemID.ChlorophyteBar, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
