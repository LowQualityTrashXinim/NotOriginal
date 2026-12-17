using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Buffs
{
	public abstract class NPCDebuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
		}
	}

	/// <summary>Slows non-boss enemies to about 65% speed. Hitting a chilled enemy with the Rimecleaver shatters it.</summary>
	public class Chilled : NPCDebuff { }

	/// <summary>Tolling Charm: non-boss enemies move at half speed for a moment.</summary>
	public class Dazed : NPCDebuff { }

	/// <summary>Siren's Lullaby: non-boss enemies stop acting until hurt or until it wears off.</summary>
	public class Lulled : NPCDebuff { }

	/// <summary>Bounty Potion target. Killing it pays out bonus coins.</summary>
	public class BountyMark : NPCDebuff { }

	/// <summary>Starlace Whip tag: minion hits on this enemy call down small stars.</summary>
	public class StarlaceTag : ModBuff
	{
		public const int StarDamage = 30;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class Wave3DebuffNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;
		private int starlaceCooldown;

		public override bool PreAI(NPC npc) {
			if (starlaceCooldown > 0) {
				starlaceCooldown--;
			}
			if (!npc.boss && npc.HasBuff<Lulled>()) {
				npc.velocity.X *= 0.85f;
				if (!npc.noGravity) {
					npc.velocity.Y = System.Math.Min(npc.velocity.Y + 0.3f, 10f);
				}
				else {
					npc.velocity.Y *= 0.85f;
				}
				if (Main.rand.NextBool(40)) {
					Dust.NewDustPerfect(npc.Top, DustID.BlueFairy, new Vector2(0, -1f), 100, default, 0.8f).noGravity = true;
				}
				return false;
			}
			return true;
		}

		public override void PostAI(NPC npc) {
			if (npc.boss) {
				return;
			}
			// Undo part of this tick's movement: a cheap, reliable slow that works with any AI.
			if (npc.HasBuff<Dazed>()) {
				npc.position -= npc.velocity * 0.5f;
			}
			else if (npc.HasBuff<Chilled>()) {
				npc.position -= npc.velocity * 0.35f;
			}
		}

		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) {
			WakeUp(npc);
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			WakeUp(npc);
			if (npc.HasBuff<StarlaceTag>() && projectile.IsMinionOrSentryRelated && !projectile.npcProj && starlaceCooldown <= 0
				&& projectile.owner == Main.myPlayer && projectile.type != ModContent.ProjectileType<FriendlyFallingStar>()) {
				starlaceCooldown = 30;
				FriendlyFallingStar.CallOn(projectile.GetSource_FromThis(), npc.Center, StarlaceTag.StarDamage, projectile.owner, DamageClass.Summon);
			}
		}

		private static void WakeUp(NPC npc) {
			if (npc.HasBuff<Lulled>()) {
				npc.RequestBuffRemoval(ModContent.BuffType<Lulled>());
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (npc.HasBuff<Chilled>()) {
				drawColor = Color.Lerp(drawColor, new Color(150, 210, 255), 0.4f);
				if (Main.rand.NextBool(12)) {
					Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.IceTorch, 0, 0, 100, default, 0.8f).noGravity = true;
				}
			}
			if (npc.HasBuff<BountyMark>()) {
				drawColor = Color.Lerp(drawColor, new Color(255, 215, 80), 0.35f);
				if (Main.rand.NextBool(8)) {
					Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.GoldCoin, 0, -1f, 0, default, 1f).noGravity = true;
				}
			}
		}
	}
}
