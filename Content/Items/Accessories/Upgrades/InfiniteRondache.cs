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
	/// <summary>Infinite Rondache, made from the Champion's Rondache.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class InfiniteRondache : ChampionsRondache
	{
		protected override int Rarity => ItemRarityID.Red;
		protected override int Silver => 2000;
		protected override int Defense => 16;

		protected override int Guard => 16;
		protected override float Answer => 0f;
		int counters, counterTime;

		protected override void Update(Player p) {
			base.Update(p);
			if (counterTime > 0 && --counterTime == 0) counters = 0;
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (counters <= 0 || IsMinion(proj)) return;
			m.SetCrit();
			m.SourceDamage += 0.6f;
		}

		public override void OnHit(Player p, NPC target, NPC.HitInfo hit, int dmg, Projectile proj) {
			if (counters > 0 && !IsMinion(proj)) counters--;
		}

		public override void OnHurt(Player p, Player.HurtInfo info) {
			base.OnHurt(p, info);
			counters = 3;
			counterTime = 300;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ChampionsRondache>().AddIngredient(ItemID.FragmentSolar, 8).AddIngredient(ItemID.LunarBar, 6).AddTile(TileID.LunarCraftingStation).Register();
		}
	}
}
