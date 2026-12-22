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
	/// <summary>While wearing the full Rimeglass set: An enemy that touches you is frozen in place for 1s (not bosses)</summary>
	public class RimeglassVeil : Empowerment
	{
		public override int Cost => 2;

		public override void OnHurt(Player player, Player.HurtInfo info) {
			int i = info.DamageSource.SourceNPCIndex;
			if (i < 0 || !player.GetModPlayer<ArmorSetPlayer>().rimeglassSet || Main.npc[i].boss) return;
			Status(Main.npc[i]).root = System.Math.Max(Status(Main.npc[i]).root, 60);
			Main.npc[i].AddBuff(BuffID.Frostburn, 60);
		}
	}
}
