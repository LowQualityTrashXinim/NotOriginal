using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Whip. Tag: +6; every 5th minion hit on the target rings a shockwave (50% of that hit).</summary>
	public class BellropeWhip : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<BellropeWhipProjectile>(), 28, 2f, 4f, 30);
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 1, silver: 50);
		}

		public override bool MeleePrefix() => true;

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<EmberBronze>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class BellropeTag : W5Tag, ISummonTag
	{
		public int TagDamage => 6;

		public void OnMinionHit(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(npc);
			if (++m.bellHits < 5 || projectile.type == ModContent.ProjectileType<W5Burst>()) {
				return;
			}
			m.bellHits = 0;
			SoundEngine.PlaySound(SoundID.Item35 with { Volume = 0.7f }, npc.Center);
			W5.Burst(projectile.GetSource_FromThis(), npc.Center, 80f, Math.Max(1, damageDone / 2), 3f, projectile.owner, W5Style.Music, DamageClass.Summon);
		}
	}

	public class BellropeWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<BellropeTag>();
		protected override Color LineColor => new Color(200, 140, 70);
	}
}
