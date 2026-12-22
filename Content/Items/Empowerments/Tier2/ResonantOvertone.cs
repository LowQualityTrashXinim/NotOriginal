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
	/// <summary>While wearing the full Resonant set: Your hits have a 1 in 5 chance to ring out to another enemy within 15 tiles for 40% of the hit's damage</summary>
	public class ResonantOvertone : Empowerment
	{
		public override int Cost => 2;

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (Proc(proj) || !player.GetModPlayer<ArmorSetPlayer>().resonantSet || !Main.rand.NextBool(5)) return;
			List<NPC> other = Near(target.Center, 15f, target.whoAmI);
			if (other.Count > 0) Beam(player, target.Center, other[0].Center, System.Math.Max(1, damageDone * 2 / 5), W5Style.Music);
		}
	}
}
