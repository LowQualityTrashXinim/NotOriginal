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
using NotOriginal.Content.Projectiles;
using Terraria.DataStructures;

namespace NotOriginal.Common.Templates
{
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
		/// <summary>Moves through walls. It still has to see its target to attack.</summary>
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
			return Where(spawnInfo) && !StrayInDungeon(spawnInfo) ? Chance : 0f;
		}

		/// <summary>
		/// The Dungeon also counts as the caverns (or the surface, near its door), so enemies that only look at depth or
		/// time would turn up inside. One that would spawn here even if this weren't the Dungeon doesn't belong in it.
		/// </summary>
		bool StrayInDungeon(NPCSpawnInfo s) {
			if (!s.Player.ZoneDungeon) return false;
			s.Player.ZoneDungeon = false;
			bool stray = Where(s);
			s.Player.ZoneDungeon = true;
			return stray;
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

		void BasePostAI() {
			SnipeTick();
			Player player = Main.player[NPC.target];
			if (Shot is EnemyShot shot && player.active && !player.dead && Main.netMode != NetmodeID.MultiplayerClient
				&& Timer % shot.Rate == shot.Rate - 1 && Vector2.Distance(player.Center, NPC.Center) < 800f
				&& Sees(player)) {
				Fire(player, shot);
			}
			Extra(player);
		}

		protected virtual void Fire(Player player, EnemyShot shot) {
			int type = shot.Shard ? ModContent.ProjectileType<HShard>() : ModContent.ProjectileType<HOrb>();
			float baseAngle = (player.Center - NPC.Center).ToRotation();
			for (int i = 0; i < shot.Count; i++) {
				float a = shot.Count == 1 ? baseAngle : baseAngle - shot.Spread / 2f + shot.Spread * i / (shot.Count - 1);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, a.ToRotationVector2() * shot.Speed, type, Harm(shot.Damage), 0f, Main.myPlayer, shot.Color, shot.Behaviour);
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

		// ------------------------------------------------------------------ rules for everything it shoots or places

		/// <summary>How hard its projectiles hit, as a part of the damage given to them (usually NPC.damage, its touch).</summary>
		protected virtual float ShotShare => 2f / 3f;

		/// <summary>What Expert (2x) and Master (3x) do to an enemy's touch. The game does the same to hostile projectiles on its own.</summary>
		public static int WorldDamage => Main.masterMode ? 3 : Main.expertMode ? 2 : 1;

		/// <summary>
		/// Projectile damage for a hit of `damage`, on the scale of NPC.damage. That already includes the Expert and Master
		/// increase, so it's taken out here, along with the doubling every hostile projectile gets.
		/// </summary>
		protected int Harm(int damage) => Math.Max(1, (int)(damage * ShotShare / (2 * WorldDamage)));

		/// <summary>A fixed Normal mode damage, on the scale of NPC.damage.</summary>
		protected static int Flat(int damage) => damage * WorldDamage;

		/// <summary>
		/// No wall between them. Everything below needs it, ghosts included: they can come through walls, but have to be in
		/// the open to attack. WalledShot stops the projectiles themselves at walls.
		/// </summary>
		protected bool Sees(Player p) => p.active && !p.dead && Sight.Clear(NPC.Center, p.Hitbox);

		bool SeesTarget => Sees(Main.player[NPC.target]);

		/// <summary>Fires a ring of hostile bolts from the server (for death bursts and specials).</summary>
		protected void Burst(int count, float speed, int damage, int color, bool shards = false) {
			if (Main.netMode == NetmodeID.MultiplayerClient || NPC.life > 0 && !SeesTarget) {
				return;
			}
			int type = shards ? ModContent.ProjectileType<HShard>() : ModContent.ProjectileType<HOrb>();
			float off = Main.rand.NextFloat(MathHelper.TwoPi);
			for (int i = 0; i < count; i++) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, (off + MathHelper.TwoPi * i / count).ToRotationVector2() * speed, type, Harm(damage), 0f, Main.myPlayer, color);
			}
		}

		protected static void Drop(NPCLoot loot, int item, int chance, int min = 1, int max = 1) => loot.Add(ItemDropRule.Common(item, chance, min, max));

		// ------------------------------------------------------------------ helpers for the v0.15 enemies

		/// <summary>Contact hits inflict this debuff (0 = none) for ContactTicks.</summary>
		protected virtual int ContactDebuff => 0;
		protected virtual int ContactTicks => 180;
		/// <summary>On death, fire a ring of this many bolts (0 = none).</summary>
		protected virtual int DeathBolts => 0;
		protected virtual int BoltColor => HColor.Steel;
		/// <summary>Stand still and fade out until a player comes this close (0 = off).</summary>
		protected virtual float AmbushRange => 0f;
		/// <summary>Turn almost invisible while further than this from its target (0 = off).</summary>
		protected virtual float StealthRange => 0f;

		public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) {
			if (ContactDebuff > 0) target.AddBuff(ContactDebuff, ContactTicks);
			Contact(target);
		}

		public override void OnKill() {
			if (DeathBolts > 0) Burst(DeathBolts, 6f, NPC.damage, BoltColor, true);
			ReturnCoins();
			if (SplitType > 0 && Main.netMode != NetmodeID.MultiplayerClient) {
				for (int i = 0; i < SplitCount; i++) {
					int n = NPC.NewNPC(NPC.GetSource_Death(), (int)NPC.Center.X, (int)NPC.Center.Y, SplitType);
					Main.npc[n].velocity = new Vector2(Main.rand.NextFloat(-4f, 4f), -4f);
				}
			}
		}

		public override bool PreAI() {
			Player p = Main.player[NPC.target];
			float dist = p.active ? Vector2.Distance(p.Center, NPC.Center) : 9999f;
			if (AmbushRange > 0f && dist > AmbushRange && NPC.life == NPC.lifeMax) {
				NPC.TargetClosest();
				NPC.velocity.X = 0f;
				NPC.alpha = Math.Min(200, NPC.alpha + 10);
				return false;
			}
			if (StealthRange > 0f) {
				NPC.alpha = dist > StealthRange ? Math.Min(220, NPC.alpha + 8) : Math.Max(0, NPC.alpha - 20);
			}
			else if (AmbushRange > 0f) {
				NPC.alpha = Math.Max(0, NPC.alpha - 20);
			}
			return true;
		}

		/// <summary>True on the server every `ticks` ticks while the target is alive and within `range` pixels.</summary>
		protected bool Every(int ticks, float range = 900f) {
			Player p = Main.player[NPC.target];
			return Timer % ticks == ticks - 1 && Main.netMode != NetmodeID.MultiplayerClient && p.active && !p.dead && Vector2.Distance(p.Center, NPC.Center) < range;
		}


		/// <summary>A marked circle that detonates after `delay` ticks.</summary>
		protected void Zone(Vector2 at, int damage, int color, float radius, int delay = 50) {
			if (!SeesTarget) return;
			at = Sight.Near(at, Main.player[NPC.target].Hitbox);
			Projectile.NewProjectile(NPC.GetSource_FromAI(), at, Vector2.Zero, ModContent.ProjectileType<HZone>(), Harm(damage), 0f, Main.myPlayer, color, radius, delay);
		}

		/// <summary>An expanding ring from the enemy.</summary>
		protected void Ring(int damage, int color, float growth = 4f, float max = 300f) {
			if (!SeesTarget) return;
			Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, Vector2.Zero, ModContent.ProjectileType<Content.NPCs.Enemies.HRing>(), Harm(damage), 0f, Main.myPlayer, color, growth, max);
		}

		/// <summary>Shockwaves running along the ground both ways.</summary>
		protected void Waves(int damage, int color, float speed = 7f) {
			if (!SeesTarget) return;
			for (int d = -1; d <= 1; d += 2) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Bottom - new Vector2(0f, 10f), new Vector2(d * speed, 0f), ModContent.ProjectileType<HWave>(), Harm(damage), 0f, Main.myPlayer, color);
			}
		}

		/// <summary>A hazard that falls on this x after a column warning, from the ceiling if there is one.</summary>
		protected void Fall(float x, float y, int damage, int color, int warn = 50) {
			if (!SeesTarget || !Sight.Above(x, y, 560f, out Vector2 start)) return;
			Projectile.NewProjectile(NPC.GetSource_FromAI(), start, Vector2.Zero, ModContent.ProjectileType<HFalling>(), Harm(damage), 0f, Main.myPlayer, color, warn);
		}

		/// <summary>A beam from the enemy at this angle, up to the first wall.</summary>
		protected void Beam(float rotation, int damage, int color) {
			if (!SeesTarget) return;
			Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, new Vector2(0f, 1200f), ModContent.ProjectileType<HBeam>(), Harm(damage), 0f, Main.myPlayer, rotation, color, NPC.whoAmI + 1);
		}

		/// <summary>Bolts aimed at the player (HOrb, or HShard with shard).</summary>
		protected void Aim(Player p, int count, float spread, float speed, int damage, int color, int behaviour = 0, bool shard = false) {
			if (!Sees(p)) return;
			int type = shard ? ModContent.ProjectileType<HShard>() : ModContent.ProjectileType<HOrb>();
			float a0 = (p.Center - NPC.Center).ToRotation();
			for (int i = 0; i < count; i++) {
				float a = count == 1 ? a0 : a0 - spread / 2f + spread * i / (count - 1);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, a.ToRotationVector2() * speed, type, Harm(damage), 0f, Main.myPlayer, color, behaviour);
			}
		}

		/// <summary>Jumps toward the player.</summary>
		protected void Lunge(Player p, float speed, float lift = 4f) {
			NPC.velocity = new Vector2(Math.Sign(p.Center.X - NPC.Center.X) * speed, -lift);
			NPC.netUpdate = true;
		}

		/// <summary>Teleports to solid ground near the player (2 to 20 tiles away).</summary>
		protected void Blink(Player p, float range = 320f) {
			for (int tries = 0; tries < 20; tries++) {
				float x = p.Center.X + Main.rand.NextFloat(-range, range);
				if (Math.Abs(x - p.Center.X) < 40f) continue;
				if (WorldHelper.TryFindGround(x, p.Center.Y, out float ground) && !Collision.SolidCollision(new Vector2(x - NPC.width / 2f, ground - NPC.height - 2), NPC.width, NPC.height)) {
					for (int i = 0; i < 12; i++) Dust.NewDust(NPC.position, NPC.width, NPC.height, HitDust);
					NPC.Bottom = new Vector2(x, ground);
					NPC.velocity = Vector2.Zero;
					NPC.netUpdate = true;
					return;
				}
			}
		}

		/// <summary>Heals other enemies within range.</summary>
		protected void HealAllies(float range, int amount) {
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.whoAmI != NPC.whoAmI && !n.friendly && n.life < n.lifeMax && n.Distance(NPC.Center) < range) {
					n.life = Math.Min(n.lifeMax, n.life + amount);
					n.HealEffect(amount);
					n.netUpdate = true;
				}
			}
		}

		// ------------------------------------------------------------------ helpers added in v0.16

		/// <summary>While true, friendly projectiles that hit it are destroyed and fired back at their owner.</summary>
		protected virtual bool Reflecting => false;
		/// <summary>While true, it can't be hurt (shown faded).</summary>
		protected virtual bool Phased => false;
		/// <summary>Below half life: moves faster and its Every() timers run 1.5x as often.</summary>
		protected virtual bool Enrages => false;
		/// <summary>Aura around it (0 = none): applies AuraDebuff to players inside every half second.</summary>
		protected virtual float AuraRange => 0f;
		protected virtual int AuraDebuff => 0;
		/// <summary>Mana taken from the player on contact.</summary>
		protected virtual int ManaBurn => 0;
		/// <summary>Coins stolen on contact (copper); it flees, and drops twice as much if killed.</summary>
		protected virtual int StealCoins => 0;
		protected int stolen;

		public override void ModifyHitByProjectile(Projectile projectile, ref NPC.HitModifiers modifiers) {
			Armor(projectile.Center, ref modifiers);
			if (Reflecting && projectile.friendly && !projectile.minion && projectile.penetrate != -1 && Main.netMode != NetmodeID.MultiplayerClient) {
				modifiers.FinalDamage *= 0.1f;
				Player owner = Main.player[projectile.owner];
				Projectile.NewProjectile(NPC.GetSource_FromAI(), projectile.Center, (owner.Center - projectile.Center).SafeNormalize(Vector2.UnitX) * 9f,
					ModContent.ProjectileType<HShard>(), Harm(NPC.damage * 2 / 3), 0f, Main.myPlayer, HColor.Steel);
				projectile.Kill();
			}
		}

		public override bool? CanBeHitByProjectile(Projectile projectile) => Phased ? false : null;

		public override bool? CanBeHitByItem(Player player, Item item) => Phased ? false : null;

		public override void PostAI() {
			BasePostAI();
			Player player = Main.player[NPC.target];
			if (Phased) NPC.alpha = 160;
			else if (NPC.alpha == 160 && StealthRange <= 0f && AmbushRange <= 0f) NPC.alpha = 0;
			if (Reflecting && Main.netMode != NetmodeID.Server && Main.rand.NextBool(3)) Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.SilverFlame).noGravity = true;
			if (Enrages && NPC.life < NPC.lifeMax / 2) {
				if (Timer % 2 == 0) Timer++;
				if (Main.rand.NextBool(6)) Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Torch).noGravity = true;
			}
			if (AuraRange > 0f && AuraDebuff > 0 && Timer % 30 == 0 && player.active && Vector2.Distance(player.Center, NPC.Center) < AuraRange && Sees(player)) {
				player.AddBuff(AuraDebuff, 60);
			}
			if (AuraRange > 0f && Main.netMode != NetmodeID.Server && Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2CircularEdge(AuraRange, AuraRange), HitDust, Vector2.Zero).noGravity = true;
			}
			if (stolen > 0 && player.active) {
				NPC.velocity.X = Math.Sign(NPC.Center.X - player.Center.X) * 6f;
				NPC.direction = NPC.spriteDirection = Math.Sign(NPC.velocity.X);
			}
		}

		/// <summary>Hit effects shared by the contact options (debuff, mana burn, coin theft).</summary>
		void Contact(Player target) {
			if (ManaBurn > 0) {
				int burn = Math.Min(target.statMana, ManaBurn);
				target.statMana -= burn;
				if (burn > 0) CombatText.NewText(target.Hitbox, new Color(90, 120, 255), -burn);
			}
			if (StealCoins > 0 && stolen == 0 && Main.netMode != NetmodeID.MultiplayerClient && target.BuyItem(StealCoins)) {
				stolen = StealCoins;
				CombatText.NewText(target.Hitbox, Color.Gold, "Stolen!");
			}
		}

		/// <summary>Drops stolen coins twice over.</summary>
		protected void ReturnCoins() {
			if (stolen <= 0) return;
			int value = stolen * 2;
			int[] coin = { ItemID.PlatinumCoin, ItemID.GoldCoin, ItemID.SilverCoin, ItemID.CopperCoin };
			int[] worth = { 1000000, 10000, 100, 1 };
			for (int i = 0; i < 4; i++) {
				int n = value / worth[i];
				value %= worth[i];
				if (n > 0) Item.NewItem(NPC.GetSource_Loot(), NPC.Hitbox, coin[i], n);
			}
			stolen = 0;
		}

		/// <summary>A telegraphed sniper shot: a dust line now, a fast shard `delay` ticks later.</summary>
		protected void Snipe(Player p, int damage, int color, int delay = 40) {
			if (!Sees(p)) return;
			Vector2 at = p.Center + p.velocity * 10f;
			Vector2 dir = (at - NPC.Center).SafeNormalize(Vector2.UnitX);
			NPC.localAI[1] = delay;
			NPC.localAI[0] = dir.ToRotation();
			for (int i = 0; i < 40; i++) Dust.NewDustPerfect(NPC.Center + dir * i * 16f, DustID.RedTorch, Vector2.Zero).noGravity = true;
			snipeDamage = damage;
			snipeColor = color;
		}

		int snipeDamage, snipeColor;

		void SnipeTick() {
			if (NPC.localAI[1] <= 0f) return;
			if (--NPC.localAI[1] <= 0f && Main.netMode != NetmodeID.MultiplayerClient) {
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.localAI[0].ToRotationVector2() * 22f, ModContent.ProjectileType<HShard>(), Harm(snipeDamage), 0f, Main.myPlayer, snipeColor);
			}
		}

		/// <summary>A tether to the nearest other enemy of the same kind (within range): players crossing it are hurt.</summary>
		protected void Tether(float range, int damage) {
			NPC mate = null;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.type == NPC.type && n.whoAmI != NPC.whoAmI && n.Distance(NPC.Center) < range) {
					mate = n;
					break;
				}
			}
			if (mate == null || mate.whoAmI < NPC.whoAmI) return;
			if (Main.netMode != NetmodeID.Server) {
				for (float t = 0f; t < 1f; t += 0.08f) {
					if (Main.rand.NextBool(3)) Dust.NewDustPerfect(Vector2.Lerp(NPC.Center, mate.Center, t), HitDust, Vector2.Zero).noGravity = true;
				}
			}
			foreach (Player pl in Main.ActivePlayers) {
				float point = 0f;
				if (!pl.dead && pl.immuneTime <= 0 && Collision.CheckAABBvLineCollision(pl.position, pl.Size, NPC.Center, mate.Center, 8f, ref point)
					&& (Sees(pl) || Sight.Clear(mate.Center, pl.Hitbox))) {
					pl.Hurt(Terraria.DataStructures.PlayerDeathReason.ByNPC(NPC.whoAmI), damage, 0);
				}
			}
		}

		/// <summary>Kamikaze: once a player is within `range`, it stops, sparks for 0.75s and blows up (dying).</summary>
		protected void Fuse(Player p, float range, int damage, float radius, int color) {
			if (NPC.localAI[2] == 0f && p.active && Vector2.Distance(p.Center, NPC.Center) < range && Sees(p)) {
				NPC.localAI[2] = 45f;
				SoundEngine.PlaySound(SoundID.Item13, NPC.Center);
			}
			if (NPC.localAI[2] <= 0f) return;
			NPC.velocity.X *= 0.85f;
			if (Main.netMode != NetmodeID.Server) Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Torch, 0f, -2f).noGravity = true;
			if (--NPC.localAI[2] <= 0f && Main.netMode != NetmodeID.MultiplayerClient) {
				Zone(NPC.Center, damage, color, radius, 10);
				NPC.StrikeInstantKill();
			}
		}

		/// <summary>On death, splits into this many enemies of SplitType (0 = none).</summary>
		protected virtual int SplitType => 0;
		protected virtual int SplitCount => 2;

		/// <summary>A flier's dash straight at the player (pauses its normal flight for 0.5s).</summary>
		protected void Dash(Player p, float speed) {
			NPC.velocity = (p.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * speed;
			NPC.ai[1] = 30;
			NPC.netUpdate = true;
		}

		/// <summary>A row of falling hazards centred on the player.</summary>
		protected void FallRow(Player p, int count, float spacing, int damage, int color, int warn = 50) {
			for (int i = 0; i < count; i++) Fall(p.Center.X + (i - (count - 1) / 2f) * spacing, p.Center.Y, damage, color, warn + i * 6);
		}

		/// <summary>Summons an enemy of type T unless `max` of them are already nearby.</summary>
		protected void Summon<T>(int max) where T : ModNPC {
			int type = ModContent.NPCType<T>(), count = 0;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.type == type) count++;
			}
			if (count < max) NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, type);
		}
	}
}
