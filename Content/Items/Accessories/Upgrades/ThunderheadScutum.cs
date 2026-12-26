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
	/// <summary>Thunderhead Scutum, made from the Galvanic Shield.</summary>
	[AutoloadEquip(EquipType.Shield)]
	public class ThunderheadScutum : GalvanicShield
	{
		protected override int Rarity => ItemRarityID.Lime;
		protected override int Silver => 1000;
		protected override int Defense => 10;

		protected override int Zaps => 4;
		protected override float ZapShare => 1.2f;

		protected override void OnZap(NPC target) {
			Marks(target).charged = 180;
			if (!Boss(target)) Status(target).root = 42;
		}

		public override void ModifyHit(Player p, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (Marks(target).charged > 0) m.SourceDamage += 0.08f;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GalvanicShield>().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ItemID.SoulofMight, 10).AddTile(TileID.TinkerersWorkbench).Register();
		}
	}
}
