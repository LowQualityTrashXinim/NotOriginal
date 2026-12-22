using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Relics
{
	/// <summary>
	/// Summon relic. Ringing it calls the Shrine Guardian; each further cast spends another minion slot to empower it
	/// (more damage, bigger). The Guardian dashes at enemies and fires orbs. Every effect below is switched on by its trophy.
	/// </summary>
	public class ShrineBell : RelicWeapon
	{
		public int kills, reviveCooldown, healCooldown;
		public int counterTarget = -1;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			ItemID.Sets.GamepadWholeScreenUseRange[Type] = true;
			ItemID.Sets.LockOnIgnoresCollision[Type] = true;
		}

		public override void SetDefaults() {
			Item.width = 28;
			Item.height = 32;
			Item.damage = 11;
			Item.DamageType = DamageClass.Summon;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.noMelee = true;
			Item.buffType = ModContent.BuffType<ShrineGuardianBuff>();
			Item.shoot = ModContent.ProjectileType<GuardianSlot>();
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 10);
			Item.UseSound = SoundID.Item35 with { Pitch = -0.2f };
		}

		/// <summary>Extra empower stacks (Original: one per 8 trophies).</summary>
		public int BonusStacks => Has(Trophy.Original) ? Count / 8 : 0;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			player.AddBuff(Item.buffType, 2);
			Projectile.NewProjectile(source, player.Center, Vector2.Zero, type, damage, knockback, player.whoAmI);
			if (player.ownedProjectileCounts[ModContent.ProjectileType<ShrineGuardian>()] == 0) {
				Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, ModContent.ProjectileType<ShrineGuardian>(), damage, knockback, player.whoAmI);
			}
			for (int i = 0; i < 30; i++) Dust.NewDustPerfect(player.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(8f, 8f), 0, default, 1.6f).noGravity = true;
			return false;
		}

		public override void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers m, Projectile proj) {
			if (Has(Trophy.Rimeheart) && target.HasBuff(ModContent.BuffType<Chilled>())) m.FinalDamage *= 1.1f;
			if (Has(Trophy.Penumbra) && !Main.dayTime) m.FinalDamage *= 1.2f;
			if (Has(Trophy.Archivist)) m.FinalDamage *= 1f + Math.Min(0.25f, kills * 0.005f);
		}

		public override void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			if (Has(Trophy.Rimeheart) && !target.boss) target.AddBuff(ModContent.BuffType<Chilled>(), 180);
			if (Has(Trophy.WallOfFlesh) && healCooldown <= 0) {
				healCooldown = 30;
				player.Heal(1);
			}
			if (Has(Trophy.QueenBee) && Main.rand.NextBool(3)) {
				int b = Projectile.NewProjectile(Fx(player), target.Center, Main.rand.NextVector2Circular(4f, 4f), ProjectileID.Bee, Math.Max(1, hit.Damage / 4), 0f, player.whoAmI);
				Main.projectile[b].DamageType = DamageClass.Summon;
			}
			if (proj != null && proj.type == ModContent.ProjectileType<GuardianOrb>() && Has(Trophy.Refractor) && proj.localAI[1] == 0f) {
				for (int i = -1; i <= 1; i++) {
					Projectile r = Projectile.NewProjectileDirect(proj.GetSource_FromThis(), target.Center, proj.velocity.RotatedBy(i * 0.6f + MathHelper.Pi) * 0.8f, proj.type, hit.Damage / 3, 0f, player.whoAmI);
					r.localAI[1] = 1f;
				}
			}
			if (proj != null && proj.type == ModContent.ProjectileType<ShrineGuardian>() && Has(Trophy.Spazmatism)) target.AddBuff(BuffID.CursedInferno, 180);
		}

		public override void OnRelicKill(Player player, NPC target, int damageDone, Projectile proj) {
			kills++;
			if (Has(Trophy.Heartbloom) && Main.rand.NextBool(3)) Item.NewItem(Fx(player), target.Hitbox, ItemID.Heart);
		}

		public override void RelicUpdate(Player player, bool held) {
			if (healCooldown > 0) healCooldown--;
			if (reviveCooldown > 0) reviveCooldown--;
			if (Has(Trophy.Rootwarden)) player.maxMinions++;
			if (Has(Trophy.Cantor) && Guardian(player) is Projectile g && g.Distance(player.Center) < 240f) player.lifeRegen += 4;
		}

		public static Projectile Guardian(Player p) {
			foreach (Projectile pr in Main.ActiveProjectiles) {
				if (pr.owner == p.whoAmI && pr.type == ModContent.ProjectileType<ShrineGuardian>()) return pr;
			}
			return null;
		}

		public override void ModifyRelicHurt(Player player, ref Player.HurtModifiers modifiers, bool held) {
			if (Has(Trophy.Colossus) && Guardian(player) != null) modifiers.FinalDamage *= 0.9f;
		}

		public override void OnRelicHurt(Player player, Player.HurtInfo info, bool held) {
			if (Has(Trophy.Mirrin) && info.DamageSource.SourceNPCIndex >= 0) counterTarget = info.DamageSource.SourceNPCIndex;
		}

		public override bool RelicPreKill(Player player, bool held) {
			Projectile g = Guardian(player);
			if (!Has(Trophy.Unwritten) || g == null || reviveCooldown > 0) return true;
			reviveCooldown = 7200;
			player.statLife = player.statLifeMax2 * 3 / 10;
			player.SetImmuneTimeForAllTypes(120);
			for (int i = 0; i < 60; i++) Dust.NewDustPerfect(g.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(12f, 12f), 0, default, 2.4f).noGravity = true;
			CombatText.NewText(player.Hitbox, new Color(255, 230, 170), "The Guardian falls in your place", true);
			player.ClearBuff(ModContent.BuffType<ShrineGuardianBuff>());
			foreach (Projectile pr in Main.ActiveProjectiles) {
				if (pr.owner == player.whoAmI && (pr.type == ModContent.ProjectileType<GuardianSlot>() || pr.type == g.type)) pr.Kill();
			}
			return false;
		}
	}

	public class ShrineGuardianBuff : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.buffNoSave[Type] = true;
			Main.buffNoTimeDisplay[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			if (player.ownedProjectileCounts[ModContent.ProjectileType<GuardianSlot>()] > 0) player.buffTime[buffIndex] = 18000;
			else {
				player.DelBuff(buffIndex);
				buffIndex--;
			}
		}
	}

	/// <summary>An invisible minion that holds one minion slot for the Guardian (the Guardian counts them).</summary>
	public class GuardianSlot : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetStaticDefaults() {
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionSacrificable[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 2;
			Projectile.minion = true;
			Projectile.minionSlots = 1f;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.friendly = false;
			Projectile.timeLeft = 2;
		}

		public override bool? CanCutTiles() => false;

		public override void AI() {
			Player p = Main.player[Projectile.owner];
			if (p.dead || !p.active) p.ClearBuff(ModContent.BuffType<ShrineGuardianBuff>());
			if (p.HasBuff(ModContent.BuffType<ShrineGuardianBuff>())) Projectile.timeLeft = 2;
			Projectile.Center = p.Center;
		}

		public override bool PreDraw(ref Color lightColor) => false;
	}

	/// <summary>The Shrine Guardian: a floating lantern spirit that dashes and fires orbs. Its trophy effects live here.</summary>
	public class ShrineGuardian : ModProjectile
	{
		int dash, orb, timer, burrow, quake;
		Vector2 lastTrail;

		public override void SetStaticDefaults() {
			Main.projFrames[Type] = 4;
			Main.projPet[Type] = true;
			ProjectileID.Sets.MinionTargettingFeature[Type] = true;
			ProjectileID.Sets.CultistIsResistantTo[Type] = true;
			ProjectileID.Sets.TrailCacheLength[Type] = 8;
			ProjectileID.Sets.TrailingMode[Type] = 2;
		}

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 36;
			Projectile.minion = true;
			Projectile.minionSlots = 0f;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
			Projectile.timeLeft = 2;
		}

		public override bool? CanCutTiles() => false;
		public override bool MinionContactDamage() => true;

		ShrineBell Bell => Main.player[Projectile.owner].GetModPlayer<RelicPlayer>().Find(ModContent.ItemType<ShrineBell>()) as ShrineBell;
		bool Has(Trophy t) => Bell is ShrineBell b && b.Has(t);

		int Stacks(Player p) => p.ownedProjectileCounts[ModContent.ProjectileType<GuardianSlot>()] + (Bell?.BonusStacks ?? 0);

		public override void AI() {
			Player p = Main.player[Projectile.owner];
			ShrineBell bell = Bell;
			if (!p.active || p.dead || !p.HasBuff(ModContent.BuffType<ShrineGuardianBuff>()) || bell == null) {
				Projectile.Kill();
				return;
			}
			Projectile.timeLeft = 2;
			timer++;
			int stacks = Math.Max(1, Stacks(p));
			Projectile.scale = 1f + 0.08f * Math.Min(10, stacks - 1);
			Projectile.originalDamage = (int)(p.GetWeaponDamage(bell.Item) * (1f + 0.5f * (stacks - 1)));
			Projectile.damage = Projectile.originalDamage;
			Projectile.localNPCHitCooldown = Has(Trophy.SkeletronPrime) ? 10 : 20;
			float speedMult = (Has(Trophy.Clockwork) ? 1.2f : 1f) * (Has(Trophy.Penumbra) && !Main.dayTime ? 1.15f : 1f);
			Lighting.AddLight(Projectile.Center, 0.9f, 0.7f, 0.35f);
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 4;
			}

			NPC target = FindTarget(p, bell);
			if (bell.counterTarget >= 0) {
				NPC c = Main.npc[bell.counterTarget];
				bell.counterTarget = -1;
				if (c.active && c.CanBeChasedBy()) {
					target = c;
					Projectile.velocity = (c.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 22f;
					dash = 20;
					Projectile.localAI[1] = 3f; // next contact hit is a x3 counter
				}
			}
			IEntitySource fx = p.GetSource_Misc("Relic");
			if (target == null) {
				Idle(p);
			}
			else {
				Fight(p, bell, target, stacks, speedMult, fx);
			}
			Passive(p, bell, target, fx);
			Projectile.rotation = Projectile.velocity.X * 0.03f;
			Projectile.spriteDirection = Projectile.velocity.X >= 0f ? 1 : -1;
		}

		NPC FindTarget(Player p, ShrineBell bell) {
			if (p.HasMinionAttackTargetNPC) {
				NPC n = Main.npc[p.MinionAttackTargetNPC];
				if (n.CanBeChasedBy() && n.Distance(p.Center) < 1400f) return n;
			}
			Vector2 from = Has(Trophy.Cartographer) ? Main.MouseWorld : Projectile.Center;
			List<NPC> near = SpellGearPlayer.Near(from, 60f);
			foreach (NPC n in near) {
				if (n.Distance(p.Center) < 1100f) return n;
			}
			return null;
		}

		void Idle(Player p) {
			Vector2 home = p.Center + new Vector2(-p.direction * 50f, -60f + (float)Math.Sin(timer * 0.05f) * 8f);
			Vector2 to = home - Projectile.Center;
			if (to.Length() > 1600f) Projectile.Center = home;
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, to * 0.08f, 0.15f);
		}

		void Fight(Player p, ShrineBell bell, NPC target, int stacks, float speedMult, IEntitySource fx) {
			Vector2 to = target.Center - Projectile.Center;
			if (Has(Trophy.Plantera) && to.Length() > 320f && timer % 90 == 0) {
				for (float t = 0f; t < 1f; t += 0.05f) Dust.NewDustPerfect(Vector2.Lerp(Projectile.Center, target.Center, t), DustID.JungleGrass, Vector2.Zero, 0, default, 1.4f).noGravity = true;
				Projectile.Center = target.Center - to.SafeNormalize(Vector2.UnitX) * 60f;
				to = target.Center - Projectile.Center;
			}
			if (Has(Trophy.Matriarch) && timer % 180 == 0) {
				Projectile.Center = target.Center + new Vector2(-Math.Sign(to.X == 0 ? 1 : to.X) * 0f + target.direction * -70f, -20f);
				for (int i = 0; i < 16; i++) Dust.NewDustPerfect(Projectile.Center, DustID.Sand, Main.rand.NextVector2Circular(4f, 4f)).noGravity = true;
			}
			if (Has(Trophy.Burrowmother) && ++burrow >= 240) {
				burrow = 0;
				Projectile.Center = target.Bottom + new Vector2(0f, 30f);
				Projectile.velocity = new Vector2(0f, -18f);
				dash = 18;
				W5.Burst(fx, target.Bottom, 64f, Projectile.damage, 5f, Projectile.owner, W5Style.Sand, DamageClass.Summon);
			}
			if (dash > 0) {
				dash--;
				if (Has(Trophy.Herald) && Vector2.Distance(lastTrail, Projectile.Center) > 40f) {
					lastTrail = Projectile.Center;
					W5.Burst(fx, Projectile.Center, 28f, Math.Max(1, Projectile.damage / 4), 1f, Projectile.owner, W5Style.Star, DamageClass.Summon);
				}
				if (dash == 0) EndDash(fx);
				return;
			}
			// Hover beside the target, then dash through it.
			Vector2 hover = target.Center + new Vector2(-Math.Sign(to.X) * 140f, -80f);
			Projectile.velocity = Vector2.Lerp(Projectile.velocity, (hover - Projectile.Center) * 0.07f, 0.12f);
			int dashRate = (int)(60 / speedMult);
			if (timer % dashRate == 0) {
				Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 17f * speedMult;
				dash = 16;
				SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.3f, Volume = 0.6f }, Projectile.Center);
				if (Has(Trophy.QueenSlime)) {
					for (int i = 0; i < 4; i++) Shoot(fx, Projectile.Center, Projectile.velocity.RotatedBy(MathHelper.PiOver2 * i + 0.785f) * 0.6f, Projectile.damage / 3, W5Style.Petal, 0);
				}
				if (Has(Trophy.BrainOfCthulhu)) {
					for (int i = -1; i <= 1; i += 2) {
						Vector2 from = target.Center + Projectile.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(i * 1.2f) * -160f;
						W5.Beam(fx, from, target.Center, Math.Max(1, Projectile.damage / 5), Projectile.owner, W5Style.Void, DamageClass.Summon, 12);
					}
				}
				if (Has(Trophy.Spazmatism)) {
					for (int i = -1; i <= 1; i++) Shoot(fx, Projectile.Center, Projectile.velocity.RotatedBy(i * 0.25f) * 0.7f, Projectile.damage / 3, W5Style.Leaf, 0);
				}
			}
			int orbRate = (int)(75 / speedMult);
			if (++orb >= orbRate) {
				orb = 0;
				if (Has(Trophy.Deerclops)) {
					W5.Beam(fx, target.Bottom + new Vector2(0f, 60f), target.Center - new Vector2(0f, 60f), Projectile.damage, Projectile.owner, W5Style.Void, DamageClass.Summon, 16);
				}
				else {
					Vector2 v = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f;
					Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, v, ModContent.ProjectileType<GuardianOrb>(), Projectile.damage * 3 / 4, 2f, Projectile.owner);
					if (Has(Trophy.Mimesis) && stacks >= 4) {
						Vector2 from = target.Center * 2f - Projectile.Center;
						Projectile.NewProjectile(Projectile.GetSource_FromThis(), from, (target.Center - from).SafeNormalize(Vector2.UnitX) * 12f, ModContent.ProjectileType<GuardianOrb>(), Projectile.damage * 3 / 8, 2f, Projectile.owner);
					}
				}
			}
			Every(240, () => { if (Has(Trophy.Destroyer)) Shoot(fx, Projectile.Center, new Vector2(0f, -6f), Projectile.damage / 2, W5Style.Fire, 1); });
			Every(120, () => {
				if (!Has(Trophy.Retinazer)) return;
				List<NPC> near = SpellGearPlayer.Near(Projectile.Center, 50f);
				if (near.Count > 0) W5.Beam(fx, Projectile.Center, near[near.Count - 1].Center, Projectile.damage, Projectile.owner, W5Style.Fire, DamageClass.Summon, 14);
			});
			Every(180, () => { if (Has(Trophy.Skeletron)) Shoot(fx, target.Center - new Vector2(0f, 300f), new Vector2(0f, 12f), Projectile.damage, W5Style.Bone, 3); });
			Every(180, () => { if (Has(Trophy.EmpressOfLight)) for (int i = -2; i <= 2; i++) Shoot(fx, Projectile.Center, (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX).RotatedBy(i * 0.2f) * 11f, Projectile.damage / 2, W5Style.Petal, 0); });
			Every(300, () => {
				if (!Has(Trophy.Golem)) return;
				Projectile.velocity = new Vector2(0f, 20f);
				dash = 12;
				quake = 1;
			});
			Every(300, () => { if (Has(Trophy.Sovereign)) W5.Beam(fx, target.Center - new Vector2(Main.rand.NextFloat(-60f, 60f), 700f), target.Center + new Vector2(0f, 60f), Projectile.damage * 3 / 2, Projectile.owner, W5Style.Sand, DamageClass.Summon, 20); });
			Every(360, () => {
				if (!Has(Trophy.LunaticCultist)) return;
				Vector2 from = Projectile.Center;
				foreach (NPC n in SpellGearPlayer.Near(target.Center, 20f)) {
					W5.Beam(fx, from, n.Center, Projectile.damage, Projectile.owner, W5Style.Electric, DamageClass.Summon, 12);
					from = n.Center;
					if (from == n.Center && Main.rand.NextBool(3)) break;
				}
			});
			Every(480, () => {
				if (!Has(Trophy.MoonLord)) return;
				Vector2 dir = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX);
				W5.Beam(fx, Projectile.Center, Projectile.Center + dir * 1200f, Projectile.damage * 3, Projectile.owner, W5Style.Lunar, DamageClass.Summon, 36);
			});
			Every(600, () => {
				if (!Has(Trophy.DukeFishron)) return;
				Projectile t = Projectile.NewProjectileDirect(fx, target.Center, Vector2.Zero, ModContent.ProjectileType<CardTornado>(), Projectile.damage / 2, 0f, Projectile.owner, (int)W5Style.Water);
				t.timeLeft = 180;
				t.DamageType = DamageClass.Summon;
			});
			Every(300, () => { if (Has(Trophy.Cinderbell)) W5.Burst(fx, Projectile.Center, 112f, Projectile.damage, 5f, Projectile.owner, W5Style.Brass, DamageClass.Summon); });
			Every(60, () => {
				if (!Has(Trophy.EyeOfCthulhu)) return;
				Vector2 eye = Projectile.Center + (timer * 0.05f).ToRotationVector2() * 40f;
				Shoot(fx, eye, (target.Center - eye).SafeNormalize(Vector2.UnitX) * 10f, Projectile.damage / 3, W5Style.Fire, 0);
			});
		}

		void Every(int ticks, Action a) {
			if (timer % ticks == 0 && Projectile.owner == Main.myPlayer) a();
		}

		void EndDash(IEntitySource fx) {
			if (Has(Trophy.KingSlime)) W5.Burst(fx, Projectile.Center, 48f, Math.Max(1, Projectile.damage * 2 / 5), 3f, Projectile.owner, W5Style.Water, DamageClass.Summon);
			if (Has(Trophy.EaterOfWorlds)) {
				Vector2 at = Projectile.Center;
				int d = Math.Max(1, Projectile.damage / 3);
				Main.player[Projectile.owner].GetModPlayer<CardPlayer>().Delay(60, () => W5.Burst(fx, at, 40f, d, 2f, Projectile.owner, W5Style.Spore, DamageClass.Summon));
			}
			if (quake == 1) {
				quake = 0;
				for (int i = -2; i <= 2; i++) W5.Burst(fx, Projectile.Center + new Vector2(i * 56f, 20f), 40f, Projectile.damage, 6f, Projectile.owner, W5Style.Brass, DamageClass.Summon);
				if (Projectile.owner == Main.myPlayer) Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(Projectile.Center, Vector2.UnitY, 6f, 8f, 12, 800f, "Relic"));
			}
		}

		void Passive(Player p, ShrineBell bell, NPC target, IEntitySource fx) {
			if (Projectile.owner != Main.myPlayer) return;
			if (timer % 30 == 0) {
				if (Has(Trophy.Gloomcap)) foreach (NPC n in SpellGearPlayer.Near(Projectile.Center, 5f)) n.AddBuff(BuffID.Poisoned, 120);
				if (Has(Trophy.Lanternkeeper)) foreach (NPC n in SpellGearPlayer.Near(Projectile.Center, 6f)) n.AddBuff(BuffID.OnFire, 120);
			}
		}

		void Shoot(IEntitySource fx, Vector2 at, Vector2 v, int damage, W5Style style, int behaviour) {
			Projectile b = Projectile.NewProjectileDirect(fx, at, v, ModContent.ProjectileType<CardBolt>(), Math.Max(1, damage), 2f, Projectile.owner, (int)style, behaviour, 0f);
			b.DamageType = DamageClass.Summon;
			b.tileCollide = false;
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) {
			if (Projectile.localAI[1] == 3f) {
				Projectile.localAI[1] = 0f;
				modifiers.FinalDamage *= 3f;
				CombatText.NewText(target.Hitbox, new Color(200, 210, 255), "Counter!");
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			int fh = tex.Height / Main.projFrames[Type];
			Rectangle frame = new Rectangle(0, fh * Projectile.frame, tex.Width, fh);
			Vector2 origin = new Vector2(tex.Width / 2f, fh / 2f);
			SpriteEffects fx = Projectile.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
			for (int i = Projectile.oldPos.Length - 1; i >= 0; i--) {
				float f = 1f - i / (float)Projectile.oldPos.Length;
				Main.EntitySpriteDraw(tex, Projectile.oldPos[i] + Projectile.Size / 2f - Main.screenPosition, frame, new Color(255, 200, 110, 0) * (0.35f * f), Projectile.rotation, origin, Projectile.scale * (0.9f + 0.1f * f), fx);
			}
			float pulse = 1f + 0.06f * (float)Math.Sin(Main.GlobalTimeWrappedHourly * 5f);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, new Color(255, 210, 120, 0) * 0.5f, Projectile.rotation, origin, Projectile.scale * 1.15f * pulse, fx);
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, origin, Projectile.scale, fx);
			return false;
		}
	}

	/// <summary>The Guardian's lantern orb: a slow, bright homing orb.</summary>
	public class GuardianOrb : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HOrb";

		public override void SetDefaults() {
			Projectile.width = Projectile.height = 16;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 150;
			Projectile.tileCollide = false;
			Projectile.minion = false;
		}

		public override void AI() {
			NPC t = null;
			float best = 600f;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.CanBeChasedBy() && n.Distance(Projectile.Center) < best) {
					best = n.Distance(Projectile.Center);
					t = n;
				}
			}
			if (t != null) Projectile.velocity = Vector2.Lerp(Projectile.velocity, (t.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 12f, 0.07f);
			Lighting.AddLight(Projectile.Center, 0.8f, 0.6f, 0.3f);
			Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, -Projectile.velocity * 0.15f, 0, default, 1.2f).noGravity = true;
		}

		public override void OnKill(int timeLeft) {
			for (int i = 0; i < 12; i++) Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2CircularEdge(4f, 4f), 0, default, 1.3f).noGravity = true;
		}

		public override bool PreDraw(ref Color lightColor) {
			HColor.DrawGlow(Projectile, new Color(255, 200, 110));
			return false;
		}
	}
}
