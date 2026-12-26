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
	/// <summary>Arcwire Gauntlet, made from the Lodestar Cuff.</summary>
	public class ArcwireGauntlet : LodestarCuff
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Every => 4;
		protected virtual float ChargedBonus => 0.08f;

		protected override void OnArc(NPC target) => Marks(target).charged = 180;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (Marks(target).charged > 0) m.SourceDamage += ChargedBonus;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<LodestarCuff>().AddIngredient(ItemID.Wire, 25).AddIngredient(ItemID.SoulofLight, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
