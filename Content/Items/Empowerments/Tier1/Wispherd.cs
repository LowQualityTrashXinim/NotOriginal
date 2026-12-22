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
	/// <summary>Wispfire Bow wisp motes have a 1 in 3 chance to free another mote when they hit, dealing 50% of the hit's damage</summary>
	public class Wispherd : Empowerment
	{
		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (!Is<R.WispMote>(proj) || !Main.rand.NextBool(3)) return;
			List<NPC> other = Near(target.Center, 20f, target.whoAmI);
			Vector2 to = other.Count > 0 ? other[0].Center : target.Center + Main.rand.NextVector2CircularEdge(100f, 100f);
			Projectile p = Bolt(player, target.Center, to, System.Math.Max(1, damageDone / 2), W5Style.Light, 1, 9f);
			p.DamageType = DamageClass.Ranged;
		}
	}
}
