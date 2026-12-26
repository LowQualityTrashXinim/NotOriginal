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
	/// <summary>Call of the Hosts, made from the Marshal's Clarion.</summary>
	public class CallOfTheHosts : MarshalsClarion
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;

		protected override int Flat => 18;
		protected override float SummonBonus => 0.15f;
		protected override int Slots => 2;

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			base.ModifyHit(p, target, ref m, proj);
			if (OnFoe(target, proj) && Main.rand.NextBool(10)) m.SetCrit();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MarshalsClarion>().AddIngredient(ItemID.FragmentStardust, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
