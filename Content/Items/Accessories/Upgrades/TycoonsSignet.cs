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
	/// <summary>Tycoon's Signet, made from the Banker's Signet.</summary>
	public class TycoonsSignet : BankersSignet
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;

		protected override int Cap => 11;
		protected override int CoinsPerPercent => 5;

		protected override void Update(Player p) {
			base.Update(p);
			p.goldRing = true;
		}

		public override void OnKill(Player p, NPC target, NPC.HitInfo hit, Projectile proj) {
			base.OnKill(p, target, hit, proj);
			for (int i = 0; i < 3; i++) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit(), Pct(Weapon(p), 0.4f, 15), W5Style.Brass, 9f);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BankersSignet>().AddIngredient(ItemID.GoldRing).AddIngredient(ItemID.SoulofLight, 8).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
