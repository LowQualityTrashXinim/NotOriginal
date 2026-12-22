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
	/// <summary>+5% damage with your held weapon for each of its Resonance effects that is active (up to +20%)</summary>
	public class SympatheticStrings : Empowerment
	{
		public override int Cost => 2;

		public override void ModifyWeaponDamage(Player player, Item item, ref StatModifier damage) {
			if (!Resonance.Table.TryGetValue(item.type, out var links)) return;
			int n = 0;
			foreach (var (partner, perk) in links) {
				if (Resonance.Owns(player, partner)) n++;
			}
			damage += 0.05f * System.Math.Min(4, n);
		}
	}
}
