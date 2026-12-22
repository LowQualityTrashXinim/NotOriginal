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
	/// <summary>Flung Wickblade wisps burst where they hit, dealing 40% of the hit's damage to enemies within 3 tiles and setting them on fire</summary>
	public class WickkeepersVow : Empowerment
	{
		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (!Is<M.WickWisp>(proj)) return;
			foreach (NPC n in Near(target.Center, 3f)) n.AddBuff(BuffID.OnFire, 180);
			Burst(player, target.Center, 3f, System.Math.Max(1, damageDone * 2 / 5), W5Style.Fire);
		}
	}
}
