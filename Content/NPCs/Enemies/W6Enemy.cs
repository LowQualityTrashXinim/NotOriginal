using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.NPCs.Enemies
{
	public enum Archetype { Fighter, Flier, Hopper, Caster, Swimmer, Turret }

	/// <summary>An enemy's ranged attack. Damage is the Normal-mode damage it should deal.</summary>
	public readonly struct EnemyShot
	{
		public readonly int Color, Damage, Rate, Count, Behaviour;
		public readonly float Speed, Spread;
		public readonly bool Shard;

		public EnemyShot(int color, int damage, int rate, float speed, int count = 1, float spread = 0f, int behaviour = 0, bool shard = false) {
			Color = color;
			Damage = damage;
			Rate = rate;
			Speed = speed;
			Count = count;
			Spread = spread;
			Behaviour = behaviour;
			Shard = shard;
		}
	}

	/// <summary>
	/// Shared base for the 40 wave 6 enemies. Each enemy picks an archetype, its stats, where and when it spawns,
	/// an optional ranged attack and its drops. Fighters, hoppers and swimmers use vanilla AI styles; the rest are custom.
	/// </summary>
	public abstract class W6Enemy : ModNPC
	{
		protected abstract Archetype Kind { get; }
		protected virtual int Frames => 2;
		protected abstract void Stats();
		/// <summary>Progression gate (bosses defeated, Hardmode...).</summary>
		protected abstract bool Gate { get; }
		protected abstract bool Where(NPCSpawnInfo s);
		protected virtual float Chance => 0.08f;
		protected virtual EnemyShot? Shot => null;
		protected virtual IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface;
		protected virtual bool PhaseThrough => false;
		protected virtual int DashRate => 0;
		protected virtual float FlySpeed => 4f;
		protected virtual bool FrontArmor => false;
		protected virtual int HitDust => DustID.Blood;

		protected ref float Timer => ref NPC.localAI[3];

		protected void Size(int w, int h) {
			NPC.width = w;
			NPC.height = h;
		}

		protected void Life(int life, int defense, int damage, float knockbackResist = 0.5f) {
			NPC.lifeMax = life;
			NPC.defense = defense;
			NPC.damage = damage;
			NPC.knockBackResist = knockbackResist;
			NPC.value = Item.buyPrice(copper: Math.Max(20, life * 3));
		}

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = Frames;
		}

		public override void SetDefaults() {
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.aiStyle = -1;
			switch (Kind) {
				case Archetype.Fighter:
					NPC.aiStyle = NPCAIStyleID.Fighter;
					AIType = NPCID.Zombie;
					break;
				case Archetype.Hopper:
					NPC.aiStyle = NPCAIStyleID.Slime;
					AIType = NPCID.BlueSlime;
					break;
				case Archetype.Swimmer:
					NPC.aiStyle = NPCAIStyleID.Piranha;
					AIType = NPCID.Piranha;
					NPC.noGravity = true;
					break;
				case Archetype.Flier:
					NPC.noGravity = true;
					break;
			}
			Stats();
			if (Kind == Archetype.Flier) {
				NPC.noTileCollide = PhaseThrough;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				Biome,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary." + Name),
			});
		}

		public override float SpawnChance(NPCSpawnInfo spawnInfo) {
			if (spawnInfo.Invasion || spawnInfo.PlayerInTown || spawnInfo.Sky && Kind != Archetype.Flier || !Gate) {
				return 0f;
			}
			return Where(spawnInfo) ? Chance : 0f;
		}

		public override void AI() {
			Timer++;
			switch (Kind) {
				case Archetype.Flier:
					FlierAI();
					break;
				case Archetype.Caster:
					CasterAI();
					break;
				case Archetype.Turret:
					NPC.TargetClosest();
					NPC.velocity.X = 0f;
					break;
			}
		}

		public override void PostAI() {
			Player player = Main.player[NPC.target];
			if (Shot is EnemyShot shot && player.active && !player.dead && Main.netMode != NetmodeID.MultiplayerClient
				&& Timer % shot.Rate == shot.Rate - 1 && Vector2.Distance(player.Center, NPC.Center) < 800f
				&& (PhaseThrough || Collision.CanHitLine(NPC.Center, 1, 1, player.Center, 1, 1))) {
				Fire(player, shot);
			}
			Extra(player);
		}

		protected virtual void Fire(Player player, EnemyShot shot) {
			int type = shot.Shard ? ModContent.ProjectileType<HShard>() : ModContent.ProjectileType<HOrb>();
			float baseAngle = (player.Center - NPC.Center).ToRotation();
			for (int i = 0; i < shot.Count; i++) {
				float a = shot.Count == 1 ? baseAngle : baseAngle - shot.Spread / 2f + shot.Spread * i / (shot.Count - 1);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, a.ToRotationVector2() * shot.Speed, type, shot.Damage / 2, 0f, Main.myPlayer, shot.Color, shot.Behaviour);
			}
		}

		/// <summary>Per-enemy extra behaviour, every tick after the AI.</summary>
		protected virtual void Extra(Player player) { }

		private void FlierAI() {
			NPC.TargetClosest();
			Player p = Main.player[NPC.target];
			if (NPC.ai[1] > 0) {
				NPC.ai[1]--;
			}
			else {
				float t = Timer + NPC.whoAmI * 37;
				Vector2 goal = p.Center + new Vector2((float)Math.Sin(t * 0.02f) * 160f, -140f + (float)Math.Sin(t * 0.05f) * 40f);
				Vector2 desired = (goal - NPC.Center).SafeNormalize(Vector2.Zero) * FlySpeed;
				NPC.velocity = Vector2.Lerp(NPC.velocity, desired, 0.04f);
				if (DashRate > 0 && Timer % DashRate == 0 && Main.netMode != NetmodeID.MultiplayerClient && Vector2.Distance(p.Center, NPC.Center) < 600f) {
					NPC.velocity = (p.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * FlySpeed * 2.6f;
					NPC.ai[1] = 30;
					NPC.netUpdate = true;
				}
			}
			if (!p.active || p.dead) {
				NPC.velocity.Y -= 0.1f;
				NPC.EncourageDespawn(10);
			}
			NPC.spriteDirection = NPC.direction = NPC.velocity.X > 0 ? 1 : -1;
			NPC.rotation = NPC.velocity.X * 0.04f;
		}

		private void CasterAI() {
			NPC.TargetClosest();
			Player p = Main.player[NPC.target];
			NPC.velocity.X *= 0.9f;
			if (Timer % 240 == 120 && Main.netMode != NetmodeID.MultiplayerClient && p.active && !p.dead) {
				for (int tries = 0; tries < 20; tries++) {
					float x = p.Center.X + Main.rand.NextFloat(-320f, 320f);
					if (Math.Abs(x - p.Center.X) < 100f) {
						continue;
					}
					if (WorldHelper.TryFindGround(x, p.Center.Y, out float ground)
						&& !Collision.SolidCollision(new Vector2(x - NPC.width / 2f, ground - NPC.height - 2), NPC.width, NPC.height)) {
						NPC.Bottom = new Vector2(x, ground);
						NPC.velocity = Vector2.Zero;
						NPC.netUpdate = true;
						break;
					}
				}
			}
			if (Timer % 240 == 120 && Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < 15; i++) {
					Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, HitDust, 0, -2f, 100, default, 1.2f).noGravity = true;
				}
			}
			NPC.spriteDirection = NPC.direction = p.Center.X < NPC.Center.X ? -1 : 1;
		}

		public override void FindFrame(int frameHeight) {
			bool moving = Kind == Archetype.Flier || Kind == Archetype.Swimmer || Math.Abs(NPC.velocity.X) > 0.2f || Kind == Archetype.Hopper && NPC.velocity.Y != 0f;
			if (moving || Kind == Archetype.Caster || Kind == Archetype.Turret) {
				if (++NPC.frameCounter >= 8) {
					NPC.frameCounter = 0;
					NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Frames);
				}
			}
			else {
				NPC.frame.Y = 0;
			}
			if (Kind != Archetype.Flier) {
				NPC.spriteDirection = NPC.direction;
			}
		}

		public override void ModifyHitByItem(Player player, Item item, ref NPC.HitModifiers modifiers) => Armor(player.Center, ref modifiers);

		public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers) => Armor(projectile.Center, ref modifiers);

		private void Armor(Vector2 from, ref NPC.HitModifiers modifiers) {
			if (FrontArmor && (from.X - NPC.Center.X) * NPC.direction > 0) {
				modifiers.FinalDamage *= 0.5f;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			for (int i = 0; i < (NPC.life <= 0 ? 20 : 3); i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, HitDust, hit.HitDirection * 2f, -1f);
			}
		}

		/// <summary>Fires a ring of hostile bolts from the server (for death bursts and specials).</summary>
		protected void Burst(int count, float speed, int damage, int color, bool shards = false) {
			if (Main.netMode == NetmodeID.MultiplayerClient) {
				return;
			}
			int type = shards ? ModContent.ProjectileType<HShard>() : ModContent.ProjectileType<HOrb>();
			float off = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (off + MathHelper.TwoPi * i / count).ToRotationVector2() * speed, type, damage / 2, 0f, Main.myPlayer, color);
			}
		}

		protected static void Drop(NPCLoot loot, int item, int chance, int min = 1, int max = 1) => loot.Add(ItemDropRule.Common(item, chance, min, max));
	}
}
