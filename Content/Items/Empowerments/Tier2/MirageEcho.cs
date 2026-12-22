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
	/// <summary>While wearing the full Mirage set: Every 3s while moving, you leave a mirage that bursts 1.5s later, dealing X damage to enemies within 4 tiles</summary>
	public class MirageEcho : Empowerment
	{
		public override int Cost => 2;

		public override float[] ScaledDamage => new[] { 45f };

		int timer;
		readonly List<(Vector2 at, int time)> mirages = new List<(Vector2, int)>();

		public override void PostUpdate(Player player) {
			if (player.whoAmI != Main.myPlayer) return;
			for (int i = mirages.Count - 1; i >= 0; i--) {
				var (at, time) = mirages[i];
				if (Main.rand.NextBool(3)) Dust.NewDustPerfect(at + Main.rand.NextVector2Circular(12f, 20f), DustID.GoldFlame, Vector2.Zero).noGravity = true;
				if (time <= 1) {
					mirages.RemoveAt(i);
					Burst(player, at, 4f, Scaled(45f), W5Style.Sand);
				}
				else {
					mirages[i] = (at, time - 1);
				}
			}
			if (!player.GetModPlayer<ArmorSetPlayer>().mirageSet || player.velocity.LengthSquared() < 4f || ++timer < 180) return;
			timer = 0;
			mirages.Add((player.Center, 90));
		}
	}
}
