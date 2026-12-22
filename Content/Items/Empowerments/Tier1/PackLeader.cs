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

namespace NotOriginal.Content.Items.Empowerments.Tier1
{
	/// <summary>Your minions deal +4% damage for each different kind of minion you have out (up to +16%)</summary>
	public class PackLeader : Empowerment
	{
		public override void UpdateEmpowered(Player player) {
			HashSet<int> kinds = new HashSet<int>();
			foreach (Projectile p in Main.ActiveProjectiles) {
				if (p.owner == player.whoAmI && p.minion) kinds.Add(p.type);
			}
			player.GetDamage(DamageClass.Summon) += 0.04f * System.Math.Min(4, kinds.Count);
		}
	}
}
