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
	/// <summary>Mirrored Rondache, made from the Argent Rondache.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class MirroredRondache : ArgentRondache
	{
		protected override int Rarity => ItemRarityID.Pink;
		protected override int Silver => 500;
		protected override int Defense => 9;

		protected override int Guard => 10;
		protected override float Answer => 0.6f;

		public override void OnHurt(Player p, Player.HurtInfo info) {
			base.OnHurt(p, info);
			if (Attacker(info.DamageSource) is NPC n) Beam(p, p.Center, n.Center, Math.Max(info.Damage, Weapon(p)), W5Style.Light);
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArgentRondache>().AddIngredient(ItemID.SoulofLight, 10).AddRecipeGroup("NotOriginal:AdamantiteBar", 10).AddIngredient(ItemID.CrystalShard, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
