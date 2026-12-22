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
	/// <summary>Killing an enemy bursts it into confetti, dealing X damage to enemies within 5 tiles</summary>
	public class PartyPopper : Empowerment
	{
		public override int Cost => 2;

		public override float[] ScaledDamage => new[] { 30f };

		public override void OnKill(Player player, NPC target) {
			for (int i = 0; i < 20; i++) {
				Dust.NewDustPerfect(target.Center, DustID.Confetti + Main.rand.Next(4), Main.rand.NextVector2Circular(6f, 6f));
			}
			Burst(player, target.Center, 5f, Scaled(30f), W5Style.Petal);
		}
	}
}
