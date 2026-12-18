using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Systems;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Players
{
	public class ResonancePlayer : ModPlayer
	{
		public int volleyCounter;
		private int hitCooldown;
		private int echoCooldown;

		public override void PostUpdateEquips() {
			Item held = Player.HeldItem;
			if (held == null || held.IsAir || !Resonance.Table.ContainsKey(held.type)) {
				return;
			}
			if (Resonance.Active(Player, held.type, ResonancePerk.Crit)) {
				Player.GetCritChance(held.DamageType) += 10;
			}
			if (Resonance.Active(Player, held.type, ResonancePerk.Haste)) {
				Player.GetAttackSpeed(held.DamageType) += 0.12f;
			}
			if (Resonance.Active(Player, held.type, ResonancePerk.Slots)) {
				Player.maxMinions += 1;
			}
		}

		public override void PostUpdate() {
			if (hitCooldown > 0) hitCooldown--;
			if (echoCooldown > 0) echoCooldown--;
		}

		public override void OnHitNPCWithItem(Item item, NPC target, NPC.HitInfo hit, int damageDone) => OnHit(item.type, target, hit, item.DamageType, Player.GetSource_ItemUse(item));

		public override void OnHitNPCWithProj(Projectile proj, NPC target, NPC.HitInfo hit, int damageDone) {
			if (proj.TryGetGlobalProjectile(out ResonanceGlobalProjectile g) && g.sourceItem > 0 && !Wave5Player.IsEffectProjectile(proj)
				&& proj.type != ModContent.ProjectileType<SeekerShard>()) {
				OnHit(g.sourceItem, target, hit, proj.DamageType, proj.GetSource_FromThis());
			}
		}

		private void OnHit(int weapon, NPC target, NPC.HitInfo hit, DamageClass damageClass, IEntitySource src) {
			if (Player.whoAmI != Main.myPlayer || !Resonance.Table.ContainsKey(weapon)) {
				return;
			}
			if (Resonance.Active(Player, weapon, ResonancePerk.Ignite)) {
				target.AddBuff(BuffID.OnFire3, 180);
			}
			if (Resonance.Active(Player, weapon, ResonancePerk.Frost) && !target.boss) {
				target.AddBuff(ModContent.BuffType<Chilled>(), 120);
			}
			if (echoCooldown <= 0 && Resonance.Active(Player, weapon, ResonancePerk.Echo)) {
				echoCooldown = 10;
				Projectile p = Projectile.NewProjectileDirect(src, target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
					Math.Max(1, (int)(hit.Damage * 0.3f)), 0f, Player.whoAmI, target.whoAmI);
				p.DamageType = damageClass;
			}
			if (hitCooldown <= 0) {
				bool any = false;
				if (Resonance.Active(Player, weapon, ResonancePerk.Shards)) {
					any = true;
					for (int i = 0; i < 2; i++) {
						Projectile p = Projectile.NewProjectileDirect(src, target.Center, Main.rand.NextVector2CircularEdge(7f, 7f), ModContent.ProjectileType<SeekerShard>(),
							Math.Max(1, (int)(hit.Damage * 0.35f)), 0f, Player.whoAmI);
						p.DamageType = damageClass;
					}
				}
				if (Resonance.Active(Player, weapon, ResonancePerk.Vamp) && Player.statLife < Player.statLifeMax2) {
					any = true;
					Player.statLife++;
					Player.HealEffect(1);
				}
				if (any) {
					hitCooldown = 20;
				}
			}
		}
	}
}
