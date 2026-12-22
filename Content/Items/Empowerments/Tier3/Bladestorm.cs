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
	/// <summary>Every 3rd swing of a melee weapon throws a spinning blade, dealing 60% of the weapon's damage</summary>
	public class Bladestorm : Empowerment
	{
		public override int Cost => 3;

		int swings;

		public override void PostUpdate(Player player) {
			Item held = player.HeldItem;
			if (player.whoAmI != Main.myPlayer || !player.ItemAnimationJustStarted || held.damage <= 0 || !held.DamageType.CountsAsClass(DamageClass.Melee) || ++swings % 3 != 0) return;
			Vector2 to = Main.MouseWorld;
			Projectile p = Bolt(player, player.Center, to, System.Math.Max(1, player.GetWeaponDamage(held) * 3 / 5), W5Style.Steel, 0, 12f);
			p.DamageType = held.DamageType;
			p.penetrate = 3;
		}
	}
}
