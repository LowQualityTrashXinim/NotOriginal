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
	/// <summary>While wearing the full Sporeweave set: Killing an enemy releases a spore cloud, dealing X damage and poisoning enemies within 5 tiles</summary>
	public class SporeweaveBloom : Empowerment
	{
		public override int Cost => 2;

		public override float[] ScaledDamage => new[] { 20f };

		public override void OnKill(Player player, NPC target) {
			if (!player.GetModPlayer<ArmorSetPlayer>().sporeweaveSet) return;
			foreach (NPC n in Near(target.Center, 5f)) n.AddBuff(BuffID.Poisoned, 300);
			Burst(player, target.Center, 5f, Scaled(20f), W5Style.Spore);
		}
	}
}
