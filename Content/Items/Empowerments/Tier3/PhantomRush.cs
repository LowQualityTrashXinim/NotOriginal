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
	/// <summary>While running at full speed, you pass through enemies without being hurt Enemies you pass through take +20% damage from you for 3s</summary>
	public class PhantomRush : Empowerment
	{
		public override int Cost => 3;

		readonly Dictionary<int, uint> phased = new Dictionary<int, uint>();

		static bool Rushing(Player p) => System.Math.Abs(p.velocity.X) >= p.maxRunSpeed * 0.95f && p.maxRunSpeed > 0f;

		public override bool FreeDodge(Player player, Player.HurtInfo info) {
			int i = info.DamageSource.SourceNPCIndex;
			if (i < 0 || info.DamageSource.SourceProjectileLocalIndex >= 0 || !Rushing(player)) return false;
			phased[i] = Main.GameUpdateCount;
			player.SetImmuneTimeForAllTypes(20);
			return true;
		}

		public override void ModifyHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Item item, Projectile proj) {
			if (phased.TryGetValue(target.whoAmI, out uint t) && Main.GameUpdateCount - t <= 180) modifiers.FinalDamage *= 1.2f;
		}
	}
}
