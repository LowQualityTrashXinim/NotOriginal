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
	/// <summary>For 4s after using a spell card, your weapon hits inflict a random debuff for 3s</summary>
	public class ArcaneAfterglow : Empowerment
	{
		public override int Cost => 2;

		int timer;
		static readonly int[] Debuffs = { BuffID.OnFire, BuffID.Poisoned, BuffID.Frostburn, BuffID.Confused, BuffID.Ichor, BuffID.Venom, BuffID.ShadowFlame };

		public override void OnCardCast(Player player, CardDef card) => timer = 240;

		public override void PostUpdate(Player player) {
			if (timer > 0) timer--;
		}

		public override void OnHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Item item, Projectile proj) {
			if (timer > 0 && WeaponHit(item, proj)) target.AddBuff(Debuffs[Main.rand.Next(Debuffs.Length)], 180);
		}
	}
}
