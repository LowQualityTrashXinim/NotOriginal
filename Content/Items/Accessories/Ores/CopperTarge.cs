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

namespace NotOriginal.Content.Items.Accessories.Ores
{
	/// <summary>Getting hit zaps the nearest enemy within 18 tiles for 60% weapon damage (at least 14).</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class CopperTarge : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;
		protected override int Defense => 2;

		protected virtual int Zaps => 1;
		protected virtual float ZapShare => 0.6f;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			List<NPC> near = Near(p.Center, 18f);
			for (int i = 0; i < Math.Min(Zaps, near.Count); i++) {
				Beam(p, p.Center, near[i].Center, Pct(Weapon(p), ZapShare, 14), W5Style.Electric);
				OnZap(near[i]);
			}
		}

		protected virtual void OnZap(NPC target) { }

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.CopperBar, 12).AddTile(TileID.Anvils).Register();
		}
	}
}
