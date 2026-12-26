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
	/// <summary>Stormwarden's Wall, made from the Thunderhead Scutum.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class StormwardensWall : ThunderheadScutum
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;
		protected override int Defense => 14;

		protected override int Zaps => 5;
		protected override float ZapShare => 1.6f;
		int storm;

		protected override void Update(Player p) {
			base.Update(p);
			if (p.statLife >= p.statLifeMax2 / 2 || ++storm < 60) return;
			storm = 0;
			List<NPC> near = Near(p.Center, 30f);
			if (near.Count > 0) Pillar(p, near[0].Center, Pct(Weapon(p), 1.5f), W5Style.Electric);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ThunderheadScutum>().AddIngredient(ItemID.FragmentVortex, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
