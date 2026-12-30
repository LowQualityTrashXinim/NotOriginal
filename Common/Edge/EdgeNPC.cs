using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Edge
{
	/// <summary>
	/// Exclusive AI for ordinary enemies in Living On Edge, on top of their own:
	///   Walkers and slimes pounce at where you're heading; fliers draw back and dive; rooted and casting enemies fire a volley.
	///   Each is warned by a red flash and half a second of slowing down.
	///   Below 30% life an enemy turns desperate: faster, hits harder, barely knocked back, attacks twice as often, and its
	///   cry sets off everything nearby.
	///   Touching an enemy that is burning, poisoned or frozen gives it to you.
	/// </summary>
	public class EdgeNPC : GlobalNPC
	{
		const int Windup = 30;

		public override bool InstancePerEntity => true;

		int cooldown = 180, windup, still;
		bool desperate;

		static readonly int[] Contagious = {
			BuffID.OnFire, BuffID.OnFire3, BuffID.Poisoned, BuffID.Venom, BuffID.Frostburn, BuffID.Frostburn2, BuffID.CursedInferno, BuffID.ShadowFlame,
		};

		static bool Applies(NPC npc) => EdgeSystem.Active && !npc.boss && !npc.friendly && !npc.townNPC && !npc.CountsAsACritter && npc.damage > 0
			&& npc.lifeMax > 5 && npc.realLife < 0 && !npc.immortal && !NPCID.Sets.ProjectileNPC[npc.type] && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type];

		/// <summary>Worms, boss limbs and minions keep to their own movement.</summary>
		static bool CanLunge(NPC npc) => npc.aiStyle != NPCAIStyleID.Worm && !npc.dontTakeDamage && !Main.CurrentFrameFlags.AnyActiveBossNPC;

		public override bool PreAI(NPC npc) {
			if (desperate && Applies(npc)) npc.GetGlobalNPC<RoguelikeGlobalNPC>().VelocityMultiplier += 0.3f;
			return true;
		}

		public override void PostAI(NPC npc) {
			if (!Applies(npc)) return;
			if (!desperate && npc.life < npc.lifeMax * 0.3f) Despair(npc);
			if (cooldown > 0) cooldown -= desperate ? 2 : 1;
			still = Vector2.DistanceSquared(npc.position, npc.oldPosition) < 0.05f ? still + 1 : 0;
			if (!CanLunge(npc) || !npc.HasValidTarget || npc.confused) {
				windup = 0;
				return;
			}
			Player p = Main.player[npc.target];
			bool caster = npc.aiStyle == NPCAIStyleID.Caster || still > 120;
			if (windup > 0) {
				if (!caster) {
					npc.velocity.X *= 0.8f;
					if (npc.noGravity) npc.velocity.Y *= 0.8f;
				}
				if (Main.rand.NextBool(2)) Dust.NewDustPerfect(npc.Center + Main.rand.NextVector2Circular(npc.width, npc.height) * 0.6f, DustID.RedTorch, Vector2.Zero, 0, default, 1.4f).noGravity = true;
				if (--windup == 0) Strike(npc, p, caster);
				return;
			}
			if (cooldown > 0 || Main.netMode == NetmodeID.MultiplayerClient) return;
			float dist = npc.Distance(p.Center);
			if (dist < 70f || dist > (caster ? 640f : 400f)) return;
			if (!npc.noGravity && !caster && npc.velocity.Y != 0f) return; // walkers pounce from the ground
			if ((caster || !npc.noTileCollide) && !Collision.CanHitLine(npc.position, npc.width, npc.height, p.position, p.width, p.height)) return;
			windup = Windup;
			cooldown = Main.rand.Next(260, 400);
			npc.netUpdate = true;
			SoundEngine.PlaySound(SoundID.Item15 with { Pitch = 0.4f, Volume = 0.6f }, npc.Center);
		}

		static void Strike(NPC npc, Player p, bool caster) {
			Vector2 aim = p.Center + p.velocity * 14f; // where you're heading
			Vector2 to = aim - npc.Center;
			if (caster) {
				if (Main.netMode == NetmodeID.MultiplayerClient) return;
				for (int i = -1; i <= 1; i++) {
					// Hostile projectile damage is doubled by the game, so a third of the contact damage hits for two thirds of a touch.
					int orb = Projectile.NewProjectile(npc.GetSource_FromAI(), npc.Center, to.SafeNormalize(Vector2.UnitY).RotatedBy(i * 0.28f) * 7f, ModContent.ProjectileType<HOrb>(),
						Math.Max(1, ContactBase(npc) / 3), 0f, Main.myPlayer, HColor.Blood);
					Main.projectile[orb].tileCollide = true;
				}
				return;
			}
			if (npc.noGravity) npc.velocity = to.SafeNormalize(Vector2.UnitY) * 12f;
			else {
				npc.velocity.X = MathHelper.Clamp(to.X / 26f, -10f, 10f);
				npc.velocity.Y = -MathHelper.Clamp(5.5f - to.Y / 45f, 5f, 10.5f);
			}
			npc.netUpdate = true;
			SoundEngine.PlaySound(SoundID.DD2_WyvernDiveDown with { Volume = 0.5f }, npc.Center);
		}

		/// <summary>Contact damage before Expert and Master scaling, which hostile projectiles get on their own.</summary>
		static int ContactBase(NPC npc) => (int)(npc.damage / (Main.masterMode ? 3f : Main.expertMode ? 2f : 1f));

		void Despair(NPC npc) {
			desperate = true;
			npc.knockBackResist *= 0.4f;
			cooldown = Math.Min(cooldown, 30);
			SoundEngine.PlaySound(SoundID.NPCHit57 with { Pitch = 0.3f, Volume = 0.7f }, npc.Center);
			for (int i = 0; i < 14; i++) Dust.NewDustPerfect(npc.Center, DustID.RedTorch, Main.rand.NextVector2CircularEdge(4f, 4f), 0, default, 1.6f).noGravity = true;
			foreach (NPC other in Main.ActiveNPCs) {
				if (other.whoAmI != npc.whoAmI && Applies(other) && other.Distance(npc.Center) < 480f) {
					EdgeNPC e = other.GetGlobalNPC<EdgeNPC>();
					e.cooldown = Math.Min(e.cooldown, Main.rand.Next(20, 80)); // not all in the same instant
				}
			}
		}

		public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers) {
			if (desperate && Applies(npc)) modifiers.SourceDamage *= 1.2f;
		}

		public override void OnHitPlayer(NPC npc, Player target, Player.HurtInfo hurtInfo) {
			if (!EdgeSystem.Active || npc.boss) return;
			foreach (int b in Contagious) if (npc.HasBuff(b)) target.AddBuff(b, 180);
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (!EdgeSystem.Active) return;
			if (windup > 0) drawColor = Color.Lerp(drawColor, windup / 4 % 2 == 0 ? Color.White : new Color(255, 60, 50), 0.75f);
			else if (desperate) drawColor = Color.Lerp(drawColor, new Color(255, 80, 70), 0.35f);
		}

		/// <summary>Nights are crowded.</summary>
		public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns) {
			if (!EdgeSystem.Hazards) return;
			spawnRate = (int)(spawnRate * (Main.dayTime ? 0.85f : 0.7f));
			maxSpawns = (int)(maxSpawns * (Main.dayTime ? 1.1f : 1.3f));
		}
	}
}
