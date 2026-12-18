using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.Graphics.CameraModifiers;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.NPCs.Original
{
	/// <summary>
	/// The Original: the post-Mimesis final boss. Every other boss in the mod copied it, so it fights with the "originals"
	/// of their signature attacks. Phase 2 (50%) runs two attacks at once; phase 3 (15%, "First Sin") adds homing shards
	/// after every attack. See docs/DESIGN.md.
	/// </summary>
	[AutoloadBossHead]
	public class TheOriginal : BossBase
	{
		private enum Original {
			RootEruption, SonicRings, InkLines, FrostBeams, Constellation, MirrorWalls,
			// The originals of the attacks the other bosses gained in the rework.
			FairyRing, MirageBeams, ChimeCross, PrismCage,
			Count,
		}

		private const int StateIntro = 100;
		private const int StatePhaseShift = 101;

		private const int SpikeDamage = 190;
		private const int RingDamage = 170;
		private const int LineDamage = 200;
		private const int BeamDamage = 190;
		private const int LinkDamage = 200;
		private const int WallDamage = 190;
		private const int ShardDamage = 160;
		private static readonly Color TextColor = new Color(235, 235, 235);

		private int nextAttack;

		private bool InAttack => StateRaw < (int)Original.Count;
		private Original Primary => (Original)(int)StateRaw;
		private Original Secondary => (Original)(((int)StateRaw + 3) % (int)Original.Count);

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.TrailCacheLength[Type] = 6;
			NPCID.Sets.TrailingMode[Type] = 0;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
		}

		public override void SetDefaults() {
			NPC.width = 90;
			NPC.height = 120;
			NPC.damage = 200;
			NPC.defense = 100;
			NPC.lifeMax = 480000;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath59;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(platinum: 1);
			NPC.boss = true;
			NPC.npcSlots = 20f;
			NPC.aiStyle = -1;
			NPC.dontTakeDamage = true;
			if (!Main.dedServ) {
				Music = MusicID.OtherworldlyLunarBoss;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime,
				new MoonLordPortraitBackgroundProviderBestiaryInfoElement(),
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.TheOriginal"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<OriginalTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<OriginalBag>()));
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Note>(), 4));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<OriginFragment>(), 1, 24, 32));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<TheFirstBlade>(), ModContent.ItemType<PrimordialBow>(),
				ModContent.ItemType<CodexOfFirsts>(), ModContent.ItemType<FirstSummoning>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.SuperHealingPotion;
		}

		public override void OnKill() {
			BossText.Say("Mods.NotOriginal.NPCs.TheOriginal.Dialogue.Death", TextColor);
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedOriginal, -1);
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
			cooldownSlot = ImmunityCooldownID.Bosses;
			return InAttack;
		}

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write((byte)nextAttack);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			nextAttack = reader.ReadByte();
		}

		public override void AI() {
			if (!UpdateTarget(out Player player, 6000f)) {
				return;
			}
			// NPC.NewNPC overwrites ai[] after SetDefaults, so the intro has to be started here, on the first tick.
			if (NPC.localAI[2] == 0f) {
				NPC.localAI[2] = 1f;
				if (IsServer) {
					SetState(StateIntro);
				}
			}
			Timer++;
			if (StateRaw == StateIntro) {
				DoIntro(player);
			}
			else if (StateRaw == StatePhaseShift) {
				DoPhaseShift(player);
			}
			else {
				DoAttacks(player);
			}
			NPC.rotation = NPC.rotation.AngleLerp(NPC.velocity.X * 0.015f, 0.1f);
			Lighting.AddLight(NPC.Center, 0.8f, 0.8f, 0.8f);
		}

		private void DoIntro(Player player) {
			NPC.dontTakeDamage = true;
			NPC.alpha = (int)MathHelper.Lerp(255, 0, Math.Min(1f, Timer / 90f));
			HoverTo(player.Center + new Vector2(0, -340), 6f, 0.05f);
			if (Timer == 1) {
				SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
				BossText.Say("Mods.NotOriginal.NPCs.TheOriginal.Dialogue.Spawn", TextColor);
			}
			if (Timer >= 150) {
				NPC.alpha = 0;
				NPC.dontTakeDamage = false;
				StartNextAttack();
			}
		}

		private void DoPhaseShift(Player player) {
			NPC.dontTakeDamage = true;
			NPC.velocity *= 0.9f;
			if (Timer == 1) {
				SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
				BossText.Say(Phase >= 2 ? "Mods.NotOriginal.NPCs.TheOriginal.Dialogue.Phase3" : "Mods.NotOriginal.NPCs.TheOriginal.Dialogue.Phase2", TextColor);
			}
			if (Timer == 90 && Main.netMode != NetmodeID.Server) {
				Main.instance.CameraModifiers.Add(new PunchCameraModifier(NPC.Center, Vector2.UnitX, 14f, 8f, 30, 2000f, "TheOriginal"));
				for (int i = 0; i < 80; i++) {
					Dust.NewDustPerfect(NPC.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(14, 14), 0, Main.hslToRgb(Main.rand.NextFloat(), 0.6f, 0.8f), 1.6f).noGravity = true;
				}
			}
			if (Timer >= 110) {
				NPC.dontTakeDamage = false;
				StartNextAttack();
			}
		}

		/// <summary>Starts the queued attack and queues the next one at random (never the same twice in a row). Server only; synced.</summary>
		private void StartNextAttack() {
			if (!IsServer) {
				return;
			}
			SetState(nextAttack);
			int[] all = new int[(int)Original.Count];
			for (int i = 0; i < all.Length; i++) {
				all[i] = i;
			}
			nextAttack = BossKit.Pick(nextAttack, all);
		}

		/// <summary>The Fairy Ring's gap (server only: only the server spawns the zones).</summary>
		private float ringGap;

		private static int Duration(Original attack) => attack switch {
			Original.RootEruption => 180,
			Original.SonicRings => 240,
			Original.InkLines => 190,
			Original.FrostBeams => 225,
			Original.Constellation => 130,
			Original.FairyRing => 190,
			Original.MirageBeams => 175,
			Original.ChimeCross => 200,
			Original.PrismCage => 150,
			_ => 210,
		};

		private void DoAttacks(Player player) {
			bool dual = Phase >= 1;
			// Movement follows the primary attack: close in for beams, otherwise hover above and drift.
			if (Primary == Original.FrostBeams || (dual && Secondary == Original.FrostBeams)) {
				HoverTo(player.Center + new Vector2(0, -230), 6f, 0.05f);
			}
			else {
				HoverTo(player.Center + new Vector2((float)Math.Sin(Timer * 0.02f) * 260f, -360f), 8f, 0.05f);
			}

			int t = (int)Timer;
			RunAttack(Primary, t, player);
			if (dual) {
				RunAttack(Secondary, t, player);
			}

			int duration = Duration(Primary);
			if (dual) {
				duration = Math.Max(duration, Duration(Secondary));
			}
			if (t >= duration) {
				if (Phase >= 2) {
					// First Sin: homing shards after every attack. (Clients wait here for the server's next state, so play the sound once.)
					if (t == duration) {
						SoundEngine.PlaySound(SoundID.Item101, NPC.Center);
					}
					for (int i = 0; i < 10; i++) {
						Shoot(NPC.Center, (MathHelper.TwoPi * i / 10f).ToRotationVector2() * 6f, ModContent.ProjectileType<HomingShard>(), ShardDamage, 0f, player.whoAmI);
					}
				}
				if (IsServer && Phase == 0 && NPC.life < NPC.lifeMax * 0.5f) {
					Phase = 1;
					SetState(StatePhaseShift);
				}
				else if (IsServer && Phase == 1 && NPC.life < NPC.lifeMax * 0.15f) {
					Phase = 2;
					SetState(StatePhaseShift);
				}
				else {
					StartNextAttack();
				}
			}
		}

		private void RunAttack(Original attack, int t, Player player) {
			switch (attack) {
				case Original.RootEruption:
					if (t == 20 || t == 80) {
						SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.6f }, player.Center);
						float shift = t == 80 ? 60f : 0f;
						for (int i = -3; i <= 3; i++) {
							float x = player.Center.X + i * 120f + shift;
							float groundY = WorldHelper.TryFindGround(x, player.Bottom.Y, out float g) ? g : player.Bottom.Y + 140f;
							Shoot(new Vector2(x, groundY - 56f), Vector2.Zero, ModContent.ProjectileType<RootSpike>(), SpikeDamage);
						}
					}
					break;

				case Original.SonicRings:
					if (t % 45 == 0 && t <= 180) {
						SoundEngine.PlaySound(SoundID.Item103 with { Pitch = 0.1f }, NPC.Center);
						Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<SonicRing>(), RingDamage);
					}
					break;

				case Original.InkLines:
					if (t == 15 || t == 75) {
						float baseAngle = Main.rand.NextFloat(MathHelper.Pi);
						for (int i = 0; i < 4; i++) {
							Shoot(player.Center + Main.rand.NextVector2Circular(90f, 90f), Vector2.Zero, ModContent.ProjectileType<InkLine>(), LineDamage,
								baseAngle + i * MathHelper.PiOver4);
						}
					}
					break;

				case Original.FrostBeams:
					if (t == 10) {
						float start = (player.Center - NPC.Center).ToRotation() + MathHelper.Pi / 3f;
						for (int i = 0; i < 3; i++) {
							Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<FrostBeam>(), BeamDamage,
								start + MathHelper.TwoPi * i / 3f, NPC.whoAmI, i % 2 == 0 ? 0.012f : -0.012f);
						}
					}
					break;

				case Original.Constellation:
					if (t == 15 && IsServer) {
						const int nodes = 7;
						List<Vector2> points = new List<Vector2>();
						float offset = Main.rand.NextFloat(MathHelper.TwoPi);
						for (int i = 0; i < nodes; i++) {
							float ang = offset + MathHelper.TwoPi * i / nodes;
							points.Add(player.Center + ang.ToRotationVector2() * Main.rand.NextFloat(260f, 380f));
						}
						for (int i = 0; i < nodes; i++) {
							Vector2 b = points[(i + 3) % nodes];
							Shoot(points[i], Vector2.Zero, ModContent.ProjectileType<StarLink>(), LinkDamage, b.X, b.Y);
						}
					}
					break;

				case Original.FairyRing:
					// Gloomcap's original: two rings of zones close on the player, each with one gap, the second gap opposite the first.
					if ((t == 20 || t == 80) && IsServer) {
						bool inner = t == 80;
						if (!inner) {
							ringGap = Main.rand.NextFloat(MathHelper.TwoPi);
						}
						int count = inner ? 10 : 16;
						float radius = inner ? 160f : 300f;
						float gap = inner ? ringGap + MathHelper.Pi : ringGap;
						for (int i = 0; i < count; i++) {
							float a = gap + MathHelper.TwoPi * (i + 1) / (count + 1);
							BossKit.Zone(NPC, player.Center + a.ToRotationVector2() * radius, 55f, 60, SpikeDamage, HColor.Ice);
						}
					}
					if (t == 20 || t == 80) {
						SoundEngine.PlaySound(SoundID.Item76, player.Center);
					}
					break;

				case Original.MirageBeams:
					// The Matriarch's original: five beams converge on the player, then five more from between them.
					if (t == 20 || t == 70) {
						SoundEngine.PlaySound(SoundID.Item19 with { Pitch = -0.3f }, player.Center);
						float turn = t == 70 ? MathHelper.Pi / 5f : 0f;
						for (int i = 0; i < 5; i++) {
							Vector2 from = player.Center + (turn + i * MathHelper.TwoPi / 5f).ToRotationVector2() * 360f;
							BossKit.Beam(NPC, from, (player.Center - from).ToRotation(), BeamDamage, HColor.Sand, 0f, false, 720f);
						}
					}
					break;

				case Original.ChimeCross:
					// Cinderbell's original: a turning cross of beams, then a second turning the other way.
					if (t == 25 || t == 100) {
						SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.2f }, NPC.Center);
						bool second = t == 100;
						float start = (player.Center - NPC.Center).ToRotation() + (second ? 0f : MathHelper.PiOver4);
						for (int i = 0; i < 4; i++) {
							BossKit.Beam(NPC, NPC.Center, start + i * MathHelper.PiOver2, RingDamage, HColor.Brass, second ? -0.01f : 0.01f, true, 1000f);
						}
					}
					break;

				case Original.PrismCage:
					// Refractor's original: a box of light round the player while prism bolts pour in.
					if (t == 15) {
						SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f }, player.Center);
						const float half = 240f;
						BossKit.LineThrough(NPC, player.Center + new Vector2(0, -half), 0f, LinkDamage, HColor.Holy, 600f);
						BossKit.LineThrough(NPC, player.Center + new Vector2(0, half), 0f, LinkDamage, HColor.Holy, 600f);
						BossKit.LineThrough(NPC, player.Center + new Vector2(-half, 0), MathHelper.PiOver2, LinkDamage, HColor.Holy, 600f);
						BossKit.LineThrough(NPC, player.Center + new Vector2(half, 0), MathHelper.PiOver2, LinkDamage, HColor.Holy, 600f);
					}
					if (t > 25 && t < 15 + HBeam.Warning + HBeam.Active && t % 12 == 0) {
						Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY);
						for (int i = -1; i <= 1; i++) {
							Shoot(NPC.Center, aim.RotatedBy(i * 0.25f) * 7f, ModContent.ProjectileType<PrismBolt>(), ShardDamage, 0f, (t / 12 + i + 3) % 3);
						}
					}
					break;

				case Original.MirrorWalls:
					if ((t == 20 || t == 100) && IsServer) {
						SoundEngine.PlaySound(SoundID.Item27, player.Center);
						int dir = t == 20 ? 1 : -1;
						float x = player.Center.X - dir * 1000f;
						float gap = player.Center.Y + Main.rand.NextFloat(-160f, 160f);
						for (float y = player.Center.Y - 700f; y <= player.Center.Y + 700f; y += 44f) {
							if (Math.Abs(y - gap) >= 85f) {
								Shoot(new Vector2(x, y), new Vector2(dir * 1.2f, 0f), ModContent.ProjectileType<WallShard>(), WallDamage);
							}
						}
					}
					break;
			}
		}

		public override void FindFrame(int frameHeight) {
			if (++NPC.frameCounter >= 6) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			int count = NPC.life <= 0 ? 100 : 3;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.RainbowMk2, hit.HitDirection * 2f, -1f, 0, Main.hslToRgb(Main.rand.NextFloat(), 0.5f, 0.85f), 1.3f);
			}
			if (NPC.life <= 0) {
				Main.instance.CameraModifiers.Add(new PunchCameraModifier(NPC.Center, Vector2.UnitY, 24f, 6f, 40, 2500f, "TheOriginalDeath"));
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			// A faint, slowly cycling colour halo: everything else in the mod copied its colours from here.
			Texture2D tex = TextureAssets.Npc[Type].Value;
			Color halo = Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.15f % 1f, 0.6f, 0.7f) * 0.35f * NPC.Opacity;
			halo.A = 0;
			for (int i = 0; i < 4; i++) {
				Vector2 off = (MathHelper.PiOver2 * i + Main.GlobalTimeWrappedHourly).ToRotationVector2() * 4f;
				spriteBatch.Draw(tex, NPC.Center + off - screenPos, NPC.frame, halo, NPC.rotation, NPC.frame.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
			}
			spriteBatch.Draw(tex, NPC.Center - screenPos, NPC.frame, Color.White * NPC.Opacity, NPC.rotation, NPC.frame.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
			return false;
		}
	}
}
