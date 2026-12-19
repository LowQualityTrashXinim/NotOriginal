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
	/// <summary>Recorded Line reward. Whip. Tag: +16, and minion hits on the target deal 6% more damage.</summary>
	public class BookbindersLash : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<BookbindersLashProjectile>(), 150, 2f, 4.5f, 28);
			Item.rare = ItemRarityID.Red;
			Item.value = Item.sellPrice(gold: 15);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Recorded, ModContent.ItemType<StarchartVellum>(), 8).Register();
		}
	}

	public class BookbindersLashTag : W5Tag, ISummonTag
	{
		public int TagDamage => 16;

		public void ModifyMinionHit(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			modifiers.FlatBonusDamage += TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			modifiers.SourceDamage *= 1.06f;
		}
	}

	public class BookbindersLashProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<BookbindersLashTag>();
		protected override Color LineColor => new Color(170, 130, 230);
	}
}
