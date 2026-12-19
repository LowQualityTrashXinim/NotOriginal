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

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Resonant Line reward. Hits ring a shockwave for half the hit around the target (at most every quarter second).</summary>
	public class Bellringer : W5Sword
	{
		uint lastEffect;

		public override void SetDefaults() => Sword(64, 22, 6f, ItemRarityID.LightPurple, Item.sellPrice(gold: 8), 54);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (Main.GameUpdateCount - lastEffect < 15) {
				return;
			}
			lastEffect = Main.GameUpdateCount;
			IEntitySource src = player.GetSource_ItemUse(Item);
			W5.Burst(src, target.Center, 90f, damageDone / 2, 3f, player.whoAmI, W5Style.Music, DamageClass.Melee, target.whoAmI);
		}

		public override void AddRecipes() {
			ProgressionLines.Reward(this, Line.Resonant, ModContent.ItemType<CogAlloy>(), 8).Register();
		}
	}

	public class BellringerSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<Bellringer>();

		protected override Color BackColor => new Color(120, 60, 20);
		protected override Color MiddleColor => new Color(255, 170, 90);
		protected override Color FrontColor => new Color(255, 230, 180);
		protected override float ScaleMulti => 0.8f;
	}
}
