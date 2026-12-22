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

namespace NotOriginal.Content.Items.Empowerments.Tier3
{
	/// <summary>+10 defense Immune to knockback Running into enemies deals X damage to them (CD: 0.5s per enemy)</summary>
	public class Juggernaut : Empowerment
	{
		public override int Cost => 3;

		public override float[] ScaledDamage => new[] { 40f };

		readonly Dictionary<int, uint> rammed = new Dictionary<int, uint>();

		public override void UpdateEmpowered(Player player) {
			player.statDefense += 10;
			player.noKnockback = true;
		}

		public override void PostUpdate(Player player) {
			if (player.whoAmI != Main.myPlayer || player.velocity.LengthSquared() < 9f) return;
			foreach (NPC n in Main.ActiveNPCs) {
				if (!n.CanBeChasedBy() || !n.Hitbox.Intersects(player.Hitbox)) continue;
				if (rammed.TryGetValue(n.whoAmI, out uint t) && Main.GameUpdateCount - t < 30) continue;
				rammed[n.whoAmI] = Main.GameUpdateCount;
				player.ApplyDamageToNPC(n, Scaled(40f), 6f, player.direction, false);
			}
		}
	}
}
