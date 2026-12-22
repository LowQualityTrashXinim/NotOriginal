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
	/// <summary>+3% damage for each enemy within 15 tiles (up to +18%)</summary>
	public class CrowdFighter : Empowerment
	{
		public override int Cost => 2;

		public override void UpdateEmpowered(Player player) => player.GetDamage(DamageClass.Generic) += 0.03f * System.Math.Min(6, Near(player.Center, 15f).Count);
	}
}
