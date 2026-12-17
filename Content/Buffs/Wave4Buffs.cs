using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Sap Flinger: non-boss enemies are slowed.</summary>
	public class Sapped : NPCDebuff { }

	/// <summary>Appraiser's Monocle mark: the owner deals 15% more damage to this enemy.</summary>
	public class Appraised : NPCDebuff { }

	public class PrismTag : ModBuff
	{
		public const int BoltDamage = 22;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class SunfireTag : ModBuff
	{
		public const int TagDamage = 15;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	public class ScarabBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ScarabMinion>();
	}

	public class GyroDroneBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<GyroDrone>();
	}

	public class EchoKnightBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<EchoKnight>();
	}

	public class OriginMinionBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<OriginMinion>();
	}

	/// <summary>Wave 4 NPC-side effects: Sapped slow, Prism and Sunfire tags, and Aria verse counting.</summary>
	public class Wave4NPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		/// <summary>Aria verses on this enemy (counted on the attacking player's client).</summary>
		public int ariaVerses;
		private int prismCooldown;

		public override void PostAI(NPC npc) {
			if (prismCooldown > 0) {
				prismCooldown--;
			}
			if (!npc.boss && npc.HasBuff<Sapped>()) {
				npc.position -= npc.velocity * 0.4f;
			}
		}

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated) {
				return;
			}
			if (npc.HasBuff<SunfireTag>()) {
				modifiers.FlatBonusDamage += SunfireTag.TagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			}
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			if (!projectile.IsMinionOrSentryRelated || projectile.npcProj || projectile.owner != Main.myPlayer) {
				return;
			}
			if (npc.HasBuff<SunfireTag>()) {
				npc.AddBuff(BuffID.OnFire3, 180);
			}
			if (npc.HasBuff<PrismTag>() && prismCooldown <= 0 && projectile.type != ModContent.ProjectileType<FriendlyPrismBolt>()) {
				prismCooldown = 20;
				NPC other = null;
				float best = 500f;
				foreach (NPC n in Main.ActiveNPCs) {
					float d = Vector2.Distance(n.Center, npc.Center);
					if (n.whoAmI != npc.whoAmI && n.CanBeChasedBy() && d < best) {
						best = d;
						other = n;
					}
				}
				Vector2 dir = other != null ? (other.Center - npc.Center).SafeNormalize(Vector2.UnitX) : Main.rand.NextVector2Unit();
				Projectile p = Projectile.NewProjectileDirect(projectile.GetSource_FromThis(), npc.Center, dir * 12f, ModContent.ProjectileType<FriendlyPrismBolt>(),
					PrismTag.BoltDamage, 1f, projectile.owner, 0f, Main.rand.Next(3));
				p.DamageType = DamageClass.Summon;
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (npc.HasBuff<Sapped>()) {
				drawColor = Color.Lerp(drawColor, new Color(220, 170, 80), 0.35f);
			}
			if (npc.HasBuff<Appraised>() && Main.rand.NextBool(10)) {
				Dust.NewDustPerfect(npc.Top + new Vector2(Main.rand.NextFloat(-8, 8), -6), DustID.GoldFlame, new Vector2(0, -1f), 100, default, 0.9f).noGravity = true;
			}
		}
	}
}
