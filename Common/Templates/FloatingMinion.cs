using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Common.Templates
{
	/// <summary>Shared logic for the mod's flying minions: staying alive, idling behind the owner and picking targets.</summary>
	public abstract class FloatingMinion : ModProjectile
	{
		protected abstract int BuffType { get; }

		public override void SetStaticDefaults() {
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.tileCollide = false;
			Projectile.friendly = true;
			Projectile.minion = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.minionSlots = 1f;
			Projectile.penetrate = -1;
		}

		public override bool? CanCutTiles() => false;

		protected bool CheckActive(Player owner) {
			if (owner.dead || !owner.active) {
				owner.ClearBuff(BuffType);
				return false;
			}
			if (owner.HasBuff(BuffType)) {
				Projectile.timeLeft = 2;
			}
			return true;
		}

		protected Vector2 IdlePosition(Player owner, float height = 48f, float spacing = 36f) {
			Vector2 idle = owner.Center;
			idle.Y -= height;
			idle.X += (16 + Projectile.minionPos * spacing) * -owner.direction;
			return idle;
		}

		/// <summary>Teleports home if too far away and pushes apart overlapping minions of the same owner.</summary>
		protected void KeepTidy(Player owner, Vector2 idle) {
			if (Main.myPlayer == owner.whoAmI && Vector2.Distance(idle, Projectile.Center) > 2000f) {
				Projectile.Center = idle;
				Projectile.velocity *= 0.1f;
				Projectile.netUpdate = true;
			}
			foreach (Projectile other in Main.ActiveProjectiles) {
				if (other.whoAmI != Projectile.whoAmI && other.owner == Projectile.owner && other.type == Projectile.type
					&& Vector2.Distance(other.Center, Projectile.Center) < Projectile.width) {
					Projectile.velocity += (Projectile.Center - other.Center).SafeNormalize(Vector2.UnitX) * 0.05f;
				}
			}
		}

		/// <summary>Returns the owner's whip/right-click target if valid, otherwise the closest enemy in range.</summary>
		protected NPC FindTarget(Player owner, float range) {
			if (owner.HasMinionAttackTargetNPC) {
				NPC npc = Main.npc[owner.MinionAttackTargetNPC];
				if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, Projectile.Center) < range * 1.5f) {
					return npc;
				}
			}
			NPC best = null;
			float bestDist = range;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (!npc.CanBeChasedBy()) {
					continue;
				}
				float d = Vector2.Distance(npc.Center, Projectile.Center);
				bool closeToOwner = Vector2.Distance(owner.Center, Projectile.Center) < range;
				if (d < bestDist && closeToOwner) {
					bestDist = d;
					best = npc;
				}
			}
			return best;
		}

		protected void MoveTowards(Vector2 destination, float speed, float inertia) {
			Vector2 desired = (destination - Projectile.Center);
			if (desired.Length() > speed) {
				desired = desired.SafeNormalize(Vector2.Zero) * speed;
			}
			Projectile.velocity = (Projectile.velocity * (inertia - 1) + desired) / inertia;
		}
	}
}
