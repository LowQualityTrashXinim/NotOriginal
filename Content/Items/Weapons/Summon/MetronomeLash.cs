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
	/// <summary>Resonant Line reward. Whip. Tag: +8, and every 4th minion hit on the target is a critical hit.</summary>
	public class MetronomeLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<MetronomeLashProjectile>(), 52, 2f, 4.5f, 28);
			Item.rare = ItemRarityID.LightPurple;
			Item.value = Item.sellPrice(gold: 8);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Resonant, ModContent.ItemType<CogAlloy>(), 8).Register();
		}
	}

	public class MetronomeLashTag : W5Tag, ISummonTag
	{
		static int beat;

		public int TagDamage => 8;

		public void ModifyMinionHit(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			modifiers.FlatBonusDamage += TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (++beat % 4 == 0) {
				modifiers.SetCrit();
			}
		}
	}

	public class MetronomeLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<MetronomeLashTag>();
		protected override Color LineColor => new Color(255, 170, 90);
	}
}
