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

namespace NotOriginal.Content.Items.Accessories.Gems
{
	/// <summary>Killing an enemy sends a shard after the nearest one within 25 tiles, dealing 50% weapon damage (at least 15).</summary>
	public class AmethystBrooch : GearAccessory
	{
		protected override int Rarity => ItemRarityID.Blue;
		protected override int Silver => 40;

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) {
			List<NPC> near = Near(target.Center, 25f, target.whoAmI);
			if (near.Count > 0) Bolt(p, target.Center, near[0].Center, Pct(Weapon(p), 0.5f, 15), W5Style.Void);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Amethyst, 8).AddIngredient(ItemID.Silk, 2).AddTile(TileID.Anvils).Register();
		}
	}
}
