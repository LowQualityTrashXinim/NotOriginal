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
	/// <summary>While your mana is full, magic hits fire an arcane spark at another enemy, dealing X damage (CD: 0.5s)</summary>
	public class BrimmingFont : Empowerment
	{
		public override float[] ScaledDamage => new[] { 20f };

		int cooldown;

		public override void PostUpdate(Player player) {
			if (cooldown > 0) cooldown--;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (cooldown > 0 || Proc(proj) || hit.DamageType.CountsAsClass(DamageClass.Magic) == false || player.statMana < player.statManaMax2) return;
			List<NPC> other = Near(target.Center, 25f, target.whoAmI);
			if (other.Count == 0) return;
			cooldown = 30;
			Bolt(player, target.Center, other[0].Center, Scaled(20f), W5Style.Void, 1);
		}
	}
}
