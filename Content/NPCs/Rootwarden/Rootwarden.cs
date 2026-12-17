using System;
using System.Collections.Generic;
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
using NotOriginal.Content.Items.Consumables;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Items.Placeable;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.NPCs.Rootwarden
{
	/// <summary>
	/// The Rootwarden: the first boss of the mod, meant to be fought before King Slime.
	/// A floating wooden mask that guards the forest during the day.
	/// See docs/DESIGN.md for the attack list.
	/// </summary>
	[AutoloadBossHead]
	public class Rootwarden : ModNPC
	{
		private enum Attack
		{
			SeedVolley,
			BarkCharge,
			RootEruption,
			LeafStorm,
		}

		// Normal-mode damage of each projectile. Hostile projectile damage gets scaled by difficulty, so we halve it when spawning.
		private const int SeedDamage = 12;
		private const int SpikeDamage = 18;
		private const int LeafDamage = 10;

		private Attack CurrentAttack {
			get => (Attack)(int)NPC.ai[0];
			set => NPC.ai[0] = (int)value;
		}
		private ref float Timer => ref NPC.ai[1];
		private ref float Counter => ref NPC.ai[2];
		private bool PhaseTwo {
			get => NPC.ai[3] == 1f;
			set => NPC.ai[3] = value ? 1f : 0f;
		}

		/// <summary>0..1, how strongly the eyes glow (charge telegraph). Visual only.</summary>
		private float glow;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 8;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.TrailCacheLength[Type] = 6;
			NPCID.Sets.TrailingMode[Type] = 0;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 76;
			NPC.height = 84;
			NPC.damage = 15;
			NPC.defense = 5;
			NPC.lifeMax = 1400;
			NPC.HitSound = SoundID.NPCHit30;
			NPC.DeathSound = SoundID.NPCDeath33;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 1);
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss1;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface,
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.DayTime,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Rootwarden"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RootwardenTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<RootwardenBag>()));

			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Heartwood>(), 1, 12, 18));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1,
				ModContent.ItemType<Thornlash>(),
				ModContent.ItemType<Barkbow>(),
				ModContent.ItemType<SproutlingStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.LesserHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedRootwarden, -1);
		}

		public override bool CanHitPlayer(Player target, ref int cooldownSlot) {
			cooldownSlot = ImmunityCooldownID.Bosses;
			return true;
		}

		public override void AI() {
			if (NPC.target < 0 || NPC.target == 255 || Main.player[NPC.target].dead || !Main.player[NPC.target].active) {
				NPC.TargetClosest();
			}
			Player player = Main.player[NPC.target];

			// Leave if everyone is dead, the player ran far away, or night fell.
			if (player.dead || !player.active || Vector2.Distance(player.Center, NPC.Center) > 4500f || !Main.dayTime) {
				NPC.velocity.Y -= 0.15f;
				NPC.EncourageDespawn(10);
				glow = 0f;
				return;
			}

			if (!PhaseTwo && NPC.life < NPC.lifeMax / 2 && Main.netMode != NetmodeID.MultiplayerClient) {
				PhaseTwo = true;
				NPC.netUpdate = true;
			}
			if (PhaseTwo && NPC.localAI[0] == 0f) {
				// Runs once on every client when phase two starts.
				NPC.localAI[0] = 1f;
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
				for (int i = 0; i < 40; i++) {
					Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Grass, Main.rand.NextFloat(-6, 6), Main.rand.NextFloat(-6, 6), 0, default, 1.4f);
				}
			}

			Timer++;
			glow = Math.Max(0f, glow - 0.05f);
			switch (CurrentAttack) {
				case Attack.SeedVolley:
					DoSeedVolley(player);
					break;
				case Attack.BarkCharge:
					DoBarkCharge(player);
					break;
				case Attack.RootEruption:
					DoRootEruption(player);
					break;
				case Attack.LeafStorm:
					DoLeafStorm(player);
					break;
			}

			if (CurrentAttack != Attack.BarkCharge || Counter % 2 == 0) {
				NPC.rotation = NPC.velocity.X * 0.03f;
			}
			NPC.spriteDirection = NPC.direction = player.Center.X > NPC.Center.X ? 1 : -1;
			Lighting.AddLight(NPC.Center, 0.2f, 0.45f + glow * 0.3f, 0.15f);
		}

		private void NextAttack() {
			Timer = 0;
			Counter = 0;
			Attack next = CurrentAttack + 1;
			int count = PhaseTwo ? 4 : 3;
			if ((int)next >= count) {
				next = Attack.SeedVolley;
			}
			CurrentAttack = next;
			NPC.netUpdate = true;
		}

		private void HoverTo(Vector2 destination, float speed, float accel) {
			Vector2 desired = destination - NPC.Center;
			float dist = desired.Length();
			desired = desired.SafeNormalize(Vector2.Zero) * Math.Min(speed, dist / 10f + 1f);
			NPC.velocity = Vector2.Lerp(NPC.velocity, desired, accel);
		}

		private void DoSeedVolley(Player player) {
			float wobble = (float)Math.Sin(Timer * 0.04f) * 140f;
			HoverTo(player.Center + new Vector2(wobble, -230f), PhaseTwo ? 9f : 7f, 0.06f);

			int interval = PhaseTwo ? 40 : 50;
			if (Timer % interval == 0) {
				SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int seeds = PhaseTwo ? 5 : 3;
					float spread = MathHelper.ToRadians(PhaseTwo ? 40 : 28);
					Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * (PhaseTwo ? 8.5f : 7f);
					for (int i = 0; i < seeds; i++) {
						float rot = MathHelper.Lerp(-spread / 2, spread / 2, i / (float)(seeds - 1));
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, 20), aim.RotatedBy(rot),
							ModContent.ProjectileType<RootThorn>(), SeedDamage / 2, 1f, Main.myPlayer);
					}
				}
				Counter++;
			}
			if (Counter >= 3 && Timer % interval == interval / 2) {
				NextAttack();
			}
		}

		private void DoBarkCharge(Player player) {
			int telegraph = PhaseTwo ? 32 : 42;
			int dashLength = 34;
			int dashes = PhaseTwo ? 3 : 2;
			// Counter: even = telegraphing, odd = dashing. Each dash adds 2.
			bool telegraphing = Counter % 2 == 0;
			if (telegraphing) {
				// Back off a little and glow.
				Vector2 away = NPC.Center + (NPC.Center - player.Center).SafeNormalize(Vector2.UnitY) * 40f;
				HoverTo(away, 3f, 0.1f);
				glow = Math.Min(1f, Timer / (float)telegraph);
				if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
					Dust d = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2CircularEdge(50, 50), DustID.GreenTorch, Vector2.Zero, 0, default, 1.5f);
					d.velocity = (NPC.Center - d.position) * 0.08f;
					d.noGravity = true;
				}
				if (Timer >= telegraph) {
					Timer = 0;
					Counter++;
					if (Main.netMode != NetmodeID.MultiplayerClient) {
						NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * (PhaseTwo ? 13.5f : 11f);
						NPC.netUpdate = true;
					}
					SoundEngine.PlaySound(SoundID.Item74 with { Pitch = -0.3f }, NPC.Center);
				}
			}
			else {
				glow = 1f;
				NPC.rotation += 0.25f * NPC.direction;
				if (Timer > dashLength - 10) {
					NPC.velocity *= 0.9f;
				}
				if (Timer >= dashLength) {
					Timer = 0;
					Counter++;
					NPC.rotation = 0f;
					if (Counter >= dashes * 2) {
						NextAttack();
					}
				}
			}
		}

		private void DoRootEruption(Player player) {
			HoverTo(player.Center + new Vector2(0, -320f), 8f, 0.06f);
			if (Timer == 25) {
				SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.5f }, NPC.Center);
				if (Main.netMode != NetmodeID.MultiplayerClient) {
					int spikes = PhaseTwo ? 5 : 3;
					float spacing = PhaseTwo ? 110f : 150f;
					for (int i = 0; i < spikes; i++) {
						float offset = (i - (spikes - 1) / 2f) * spacing;
						// Lead the player slightly so standing still is not the answer, and moving is.
						float x = player.Center.X + player.velocity.X * 20f + offset;
						if (TryFindGround(x, player.Bottom.Y, out float groundY)) {
							Vector2 bottom = new Vector2(x, groundY);
							Projectile.NewProjectile(NPC.GetSource_FromAI(), bottom - new Vector2(0, 56), Vector2.Zero,
								ModContent.ProjectileType<RootSpike>(), SpikeDamage / 2, 2f, Main.myPlayer);
						}
					}
				}
			}
			if (Timer >= 25 + RootSpike.Warning + 60) {
				NextAttack();
			}
		}

		/// <summary>Finds the top of the first solid tile at or below <paramref name="startY"/> (searches 25 tiles down, 10 up).</summary>
		private static bool TryFindGround(float worldX, float startY, out float groundY) {
			int tx = (int)(worldX / 16f);
			int startTy = (int)(startY / 16f) - 10;
			for (int ty = startTy; ty < startTy + 35; ty++) {
				if (!WorldGen.InWorld(tx, ty, 2)) {
					break;
				}
				Tile tile = Main.tile[tx, ty];
				Tile above = Main.tile[tx, ty - 1];
				if (tile.HasTile && (Main.tileSolid[tile.TileType] || Main.tileSolidTop[tile.TileType]) && !tile.IsActuated
					&& !(above.HasTile && Main.tileSolid[above.TileType] && !above.IsActuated)) {
					groundY = ty * 16f;
					return true;
				}
			}
			groundY = 0f;
			return false;
		}

		private void DoLeafStorm(Player player) {
			HoverTo(player.Center + new Vector2((float)Math.Sin(Timer * 0.03f) * 260f, -280f), 7f, 0.05f);
			if (Timer > 20 && Timer < 200 && Timer % 6 == 0 && Main.netMode != NetmodeID.MultiplayerClient) {
				Vector2 spawn = new Vector2(player.Center.X + Main.rand.NextFloat(-760f, 760f), player.Center.Y - 620f);
				Projectile.NewProjectile(NPC.GetSource_FromAI(), spawn, new Vector2(0, Main.rand.NextFloat(2.4f, 3.4f)),
					ModContent.ProjectileType<FallingLeaf>(), LeafDamage / 2, 0f, Main.myPlayer, 0f, Main.rand.NextFloat(0f, 6.28f));
			}
			if (Timer >= 240) {
				NextAttack();
			}
		}

		public override void FindFrame(int frameHeight) {
			int start = PhaseTwo ? 4 : 0;
			NPC.frameCounter++;
			if (NPC.frameCounter >= 7) {
				NPC.frameCounter = 0;
				NPC.frame.Y += frameHeight;
			}
			if (NPC.frame.Y < start * frameHeight || NPC.frame.Y >= (start + 4) * frameHeight) {
				NPC.frame.Y = start * frameHeight;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			int count = NPC.life <= 0 ? 50 : 4;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 3 == 0 ? DustID.Grass : DustID.WoodFurniture, hit.HitDirection * 2f, -1f);
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			// Motion trail while charging.
			if (CurrentAttack == Attack.BarkCharge && Counter % 2 == 1) {
				Texture2D tex = TextureAssets.Npc[Type].Value;
				Vector2 origin = NPC.frame.Size() / 2f;
				SpriteEffects fx = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
				for (int k = 0; k < NPC.oldPos.Length; k++) {
					Vector2 pos = NPC.oldPos[k] + NPC.Size / 2f - screenPos + new Vector2(0, NPC.gfxOffY);
					Color c = new Color(120, 255, 120, 0) * (0.4f * (NPC.oldPos.Length - k) / NPC.oldPos.Length);
					spriteBatch.Draw(tex, pos, NPC.frame, c, NPC.rotation, origin, NPC.scale, fx, 0f);
				}
			}
			return true;
		}
	}
}
