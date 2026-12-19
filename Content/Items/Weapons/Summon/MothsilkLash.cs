using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Wild Line reward. Whip. Tag: +14, and minion hits on the target have a 15% critical strike chance.</summary>
	public class MothsilkLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<MothsilkLashProjectile>(), 125, 2f, 4.5f, 28);
			Item.rare = ItemRarityID.Cyan;
			Item.value = Item.sellPrice(gold: 12);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Wild, ModContent.ItemType<PenumbralSilk>(), 8).Register();
		}
	}

	public class MothsilkLashTag : W5Tag, ISummonTag
	{
		public int TagDamage => 14;

		public void ModifyMinionHit(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			modifiers.FlatBonusDamage += TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (Main.rand.Next(100) < 15) {
				modifiers.SetCrit();
			}
		}
	}

	public class MothsilkLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<MothsilkLashTag>();
		protected override Color LineColor => new Color(170, 230, 140);
	}
}
