using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.SpellCards;
using NotOriginal.Content.Projectiles;
using M = NotOriginal.Content.Items.Weapons.Melee;
using R = NotOriginal.Content.Items.Weapons.Ranged;

namespace NotOriginal.Content.Items.Empowerments.Tier2
{
	/// <summary>While wearing the full Tidecaller set: Every 8s, a wave rolls out in front of you, dealing X damage</summary>
	public class TidecallerSurge : Empowerment
	{
		public override int Cost => 2;

		public override float[] ScaledDamage => new[] { 40f };

		int timer;

		public override void PostUpdate(Player player) {
			if (!player.GetModPlayer<ArmorSetPlayer>().tidecallerSet || player.whoAmI != Main.myPlayer || ++timer < 480) return;
			if (Near(player.Center, 25f).Count == 0) return;
			timer = 0;
			for (int i = 1; i <= 5; i++) {
				Burst(player, player.Center + new Vector2(player.direction * i * 56f, 0f), 3.5f, Scaled(40f), W5Style.Water);
			}
		}
	}
}
