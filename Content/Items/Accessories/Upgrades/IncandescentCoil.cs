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
	/// <summary>Incandescent Coil, made from the Glowing Filament.</summary>
	public class IncandescentCoil : GlowingFilament
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override float Cap => 0.15f;
		protected override int Flame => BuffID.OnFire3;
		int ember;

		protected override void Update(Player p) {
			base.Update(p);
			if (!Full || !Warm || ++ember < 90) return;
			ember = 0;
			List<NPC> near = Near(p.Center, 30f);
			if (near.Count > 0) Bolt(p, p.Top, near[0].Center, Pct(Weapon(p), 0.6f), W5Style.Fire);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowingFilament>().AddIngredient(ItemID.SoulofLight, 10).AddIngredient(ItemID.CrystalShard, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
