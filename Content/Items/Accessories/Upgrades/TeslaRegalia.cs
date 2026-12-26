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
	/// <summary>Tesla Regalia, made from the Arcwire Gauntlet.</summary>
	public class TeslaRegalia : ArcwireGauntlet
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;

		protected override int Arcs => 3;
		protected override float ArcShare => 0.7f;
		protected override float ChargedBonus => 0.12f;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			List<NPC> near = Near(p.Center, 20f);
			for (int i = 0; i < Math.Min(3, near.Count); i++) {
				Beam(p, p.Center, near[i].Center, Pct(Weapon(p), 1f, 40), W5Style.Electric);
				OnArc(near[i]);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArcwireGauntlet>().AddIngredient(ItemID.HallowedBar, 10).AddIngredient(ItemID.SoulofMight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
