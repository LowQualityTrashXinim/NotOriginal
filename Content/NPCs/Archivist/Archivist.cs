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

namespace NotOriginal.Content.NPCs.Archivist
{
	/// <summary>
	/// The Archivist: post-Plantera Dungeon boss. In phase two ("Recollection") every projectile it fires is recorded
	/// and replayed as a purple echo <see cref="ReplayDelay"/> ticks later. See docs/DESIGN.md.
	/// </summary>
	[AutoloadBossHead]
	public class Archivist : BossBase
	{
		private enum Attack { PageStorm, InkLines, Rewrite, MarginNotes, Redaction, BurnTheArchive }

		private const int PageDamage = 70;
		private const int LineDamage = 85;
		private const int GlyphDamage = 75;
		private const int ReplayDelay = 75;

		private struct Recorded
		{
			public int Tick;
			public Vector2 Position;
			public Vector2 Velocity;
			public int Type;
			public int Damage;
			public float Ai0;
			public float Ai1;
		}

		// Server-side only: the projectiles spawned replay themselves, so this never needs syncing.
		private readonly List<Recorded> recording = new List<Recorded>();
		private int aiTicks;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool Desperate => Phase >= 2;

		/// <summary>Where Margin Notes and Redaction are written (the player's position when the attack starts; synced).</summary>
		private Vector2 noteOrigin;

		public override void SendExtraAI(BinaryWriter writer) => writer.WriteVector2(noteOrigin);

		public override void ReceiveExtraAI(BinaryReader reader) => noteOrigin = reader.ReadVector2();
		private static readonly Color TextColor = new Color(210, 180, 255);

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
		}

		public override void SetDefaults() {
			NPC.width = 70;
			NPC.height = 110;
			NPC.damage = 85;
			NPC.defense = 34;
			NPC.lifeMax = 46000;
			NPC.HitSound = SoundID.NPCHit54;
			NPC.DeathSound = SoundID.NPCDeath52;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 15);
			NPC.boss = true;
			NPC.npcSlots = 12f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Plantera;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheDungeon,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Archivist"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ArchivistTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<ArchivistBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<ArchiveFragment>(), 1, 20, 28));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<LexiconGlaive>(), ModContent.ItemType<QuillRepeater>(),
				ModContent.ItemType<UnfinishedManuscript>(), ModContent.ItemType<Erratum>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.GreaterHealingPotion;
		}

		public override void OnKill() {
			BossText.Say("Mods.NotOriginal.NPCs.Archivist.Dialogue.Death", TextColor);
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedArchivist, -1);
		}

		protected override int Shoot(Vector2 position, Vector2 velocity, int type, int normalDamage, float ai0 = 0f, float ai1 = 0f, float ai2 = 0f) {
			if (PhaseTwo && IsServer) {
				recording.Add(new Recorded { Tick = aiTicks + ReplayDelay, Position = position, Velocity = velocity, Type = type, Damage = normalDamage, Ai0 = ai0, Ai1 = ai1 });
			}
			return base.Shoot(position, velocity, type, normalDamage, ai0, ai1, ai2);
		}

		private void ReplayDue() {
			for (int i = recording.Count - 1; i >= 0; i--) {
				Recorded r = recording[i];
				if (r.Tick <= aiTicks) {
					base.Shoot(r.Position, r.Velocity, r.Type, r.Damage, r.Ai0, r.Ai1, 1f); // ai2 = 1: echo
					recording.RemoveAt(i);
				}
			}
		}

		/// <summary>The server picks the next attack at random (never the same one twice in a row).</summary>
		private void Next() {
			if (!IsServer) {
				return;
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.PageStorm, (int)Attack.InkLines, (int)Attack.Rewrite, (int)Attack.MarginNotes, (int)Attack.Redaction }
				: new[] { (int)Attack.PageStorm, (int)Attack.InkLines, (int)Attack.Rewrite, (int)Attack.MarginNotes };
			SetState(BossKit.Pick((int)Current, pool));
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				NPC.alpha = 0;
				return;
			}
			aiTicks++;
			if (IsServer) {
				ReplayDue();
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
			}
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				BossText.Say("Mods.NotOriginal.NPCs.Archivist.Dialogue.Spawn", TextColor);
			}
			if (PhaseTwo && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
				BossText.Say("Mods.NotOriginal.NPCs.Archivist.Dialogue.Phase2", TextColor);
			}

			if (!Desperate && NPC.life < NPC.lifeMax / 5 && IsServer) {
				Phase = 2;
				NPC.alpha = 0;
				NPC.dontTakeDamage = false;
				SetState((int)Attack.BurnTheArchive);
			}
			if (Desperate && NPC.localAI[2] == 0f) {
				NPC.localAI[2] = 1f;
				SoundEngine.PlaySound(SoundID.Item119 with { Pitch = -0.4f }, NPC.Center);
				BossText.Say("Mods.NotOriginal.NPCs.Archivist.Dialogue.Desperate", TextColor);
			}

			Timer++;
			switch (Current) {
				case Attack.MarginNotes:
					DoMarginNotes(player);
					break;
				case Attack.Redaction:
					DoRedaction(player);
					break;
				case Attack.BurnTheArchive:
					DoBurnTheArchive(player);
					break;
				case Attack.PageStorm:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 340 : -340, -100 + (float)Math.Sin(Timer * 0.05f) * 80f), 9f, 0.06f);
					if (Timer % 32 == 0 && Counter < 4) {
						SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
						Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 11f;
						for (int i = -2; i <= 2; i++) {
							Shoot(NPC.Center, aim.RotatedBy(i * 0.22f), ModContent.ProjectileType<FlyingPage>(), PageDamage);
						}
						Counter++;
					}
					if (Timer >= 32 * 4 + 40) {
						Next();
					}
					break;

				case Attack.InkLines:
					HoverTo(player.Center + new Vector2(0, -320), 8f, 0.05f);
					if (Timer == 15) {
						int lines = PhaseTwo ? 4 : 3;
						float baseAngle = Main.rand.NextFloat(MathHelper.Pi);
						for (int i = 0; i < lines; i++) {
							float angle = baseAngle + i * MathHelper.Pi / lines;
							Vector2 offset = Main.rand.NextVector2Circular(80f, 80f);
							Shoot(player.Center + offset, Vector2.Zero, ModContent.ProjectileType<InkLine>(), LineDamage, angle);
						}
					}
					if (Timer >= 15 + InkLine.Warning + 50) {
						Next();
					}
					break;

				case Attack.Rewrite:
					DoRewrite(player);
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, 0.4f, 0.3f, 0.55f);
		}

		/// <summary>Fade out, reappear beside the player, release a ring of glyphs. Three times.</summary>
		private void DoRewrite(Player player) {
			const int fade = 20;
			NPC.velocity *= 0.85f;
			if (Timer <= fade) {
				NPC.alpha = (int)(255 * Timer / fade);
				NPC.dontTakeDamage = true;
			}
			else if (Timer == fade + 1) {
				if (IsServer) {
					NPC.Center = player.Center + Main.rand.NextFloat(MathHelper.TwoPi).ToRotationVector2() * 320f;
					NPC.velocity = Vector2.Zero;
					NPC.netUpdate = true;
				}
			}
			else if (Timer <= fade * 2 + 1) {
				NPC.alpha = (int)(255 * (1f - (Timer - fade - 1) / fade));
			}
			else if (Timer == fade * 2 + 10) {
				NPC.alpha = 0;
				NPC.dontTakeDamage = false;
				SoundEngine.PlaySound(SoundID.Item117, NPC.Center);
				int count = PhaseTwo ? 20 : 16;
				float offset = Main.rand.NextFloat(MathHelper.TwoPi);
				for (int i = 0; i < count; i++) {
					Vector2 vel = (offset + MathHelper.TwoPi * i / count).ToRotationVector2() * 2f;
					Shoot(NPC.Center, vel, ModContent.ProjectileType<InkGlyph>(), GlyphDamage);
				}
			}
			else if (Timer >= fade * 2 + 50) {
				Timer = 0;
				Counter++;
				if (Counter >= 3) {
					Next();
				}
			}
		}

		/// <summary>Ink is written across two lines of the page: the player's row left to right, the row above right to left.</summary>
		private void DoMarginNotes(Player player) {
			HoverTo(player.Center + new Vector2(0, -330), 8f, 0.05f);
			if (Timer == 1 && IsServer) {
				noteOrigin = player.Center;
				NPC.netUpdate = true;
			}
			const int Cells = 10;
			int step = PhaseTwo ? 7 : 9;
			if (Timer >= 15 && Timer < 15 + Cells * step && (Timer - 15) % step == 0) {
				int k = (int)(Timer - 15) / step;
				float x0 = noteOrigin.X - (Cells - 1) * 50f;
				BossKit.Zone(NPC, new Vector2(x0 + k * 100f, noteOrigin.Y), 55f, 40, GlyphDamage, HColor.Ink);
				BossKit.Zone(NPC, new Vector2(x0 + (Cells - 1 - k) * 100f, noteOrigin.Y - 130f), 55f, 40, GlyphDamage, HColor.Ink);
				if (k % 3 == 0) {
					SoundEngine.PlaySound(SoundID.Item8 with { Volume = 0.5f, Pitch = -0.3f }, noteOrigin);
				}
			}
			if (Timer >= 15 + Cells * step + 80) {
				Next();
			}
		}

		/// <summary>Phase two: black bars of redaction strike across the page from the top down, one after another.</summary>
		private void DoRedaction(Player player) {
			HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 380 : -380, -200), 8f, 0.05f);
			if (Timer == 1 && IsServer) {
				noteOrigin = player.Center;
				NPC.netUpdate = true;
			}
			for (int k = 0; k < 5; k++) {
				if (Timer == 20 + k * 20) {
					SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.5f }, NPC.Center);
					BossKit.LineThrough(NPC, new Vector2(noteOrigin.X, noteOrigin.Y - 300f + k * 150f), 0f, LineDamage, HColor.Ink);
				}
			}
			if (Timer >= 20 + 4 * 20 + HBeam.Warning + HBeam.Active + 30) {
				Next();
			}
		}

		/// <summary>Desperation (once, at 20%): the Archivist burns its archive. Burning pages fall, crossed ink lines cut through you, and pages fly.</summary>
		private void DoBurnTheArchive(Player player) {
			NPC.alpha = 0;
			NPC.dontTakeDamage = false;
			HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 340 : -340, -160), 7f, 0.05f);
			if (Timer > 20 && Timer < 300 && Timer % 8 == 0) {
				BossKit.Falling(NPC, new Vector2(player.Center.X + Main.rand.NextFloat(-560f, 560f), player.Center.Y - 480f), 40, PageDamage, HColor.Ink);
			}
			if (Timer == 60 || Timer == 150 || Timer == 240) {
				float baseAngle = Main.rand.NextFloat(MathHelper.Pi);
				for (int i = 0; i < 3; i++) {
					Shoot(player.Center, Vector2.Zero, ModContent.ProjectileType<InkLine>(), LineDamage, baseAngle + i * MathHelper.Pi / 3f);
				}
			}
			if (Timer % 50 == 25 && Timer < 300) {
				Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 11f;
				for (int i = -2; i <= 2; i++) {
					Shoot(NPC.Center, aim.RotatedBy(i * 0.22f), ModContent.ProjectileType<FlyingPage>(), PageDamage);
				}
			}
			if (Timer >= 340) {
				Next();
			}
		}

		public override void FindFrame(int frameHeight) {
			if (++NPC.frameCounter >= 7) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Main.npcFrameCount[Type]);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			int count = NPC.life <= 0 ? 60 : 3;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Shadowflame, hit.HitDirection * 2f, -1f);
			}
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.3f) * NPC.Opacity;
	}

	/// <summary>A fast, straight page.</summary>
	public class FlyingPage : ArchivistProjectile
	{
		public override void SetStaticDefaults() {
			ProjectileID.Sets.TrailCacheLength[Type] = 5;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			Projectile.width = 16;
			Projectile.height = 16;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 200;
		}

		public override void AI() {
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, Tint(Color.Lerp(lightColor, Color.White, 0.5f)), 0.35f, 0.08f);
			return false;
		}
	}

	/// <summary>Glyph from Rewrite: drifts out slowly, then accelerates.</summary>
	public class InkGlyph : ArchivistProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 18;
			Projectile.height = 18;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 240;
		}

		public override void AI() {
			Projectile.localAI[0]++;
			if (Projectile.localAI[0] > 30 && Projectile.velocity.Length() < 12f) {
				Projectile.velocity *= 1.05f;
			}
			Projectile.rotation += 0.08f;
			Lighting.AddLight(Projectile.Center, 0.3f, 0.2f, 0.4f);
		}

		public override Color? GetAlpha(Color lightColor) => Tint(Color.White);
	}
}
