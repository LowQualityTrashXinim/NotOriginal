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
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Ranged;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.NPCs.Cantor
{
	/// <summary>Cantor of the Deep: early Hardmode siren fought at the Ocean. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class CantorOfTheDeep : BossBase
	{
		private enum Attack { SonicRings, TidalLances, SirenDash, Whirlpool }

		private const int RingDamage = 44;
		private const int LanceDamage = 50;
		private const int BubbleDamage = 40;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.TrailCacheLength[Type] = 6;
			NPCID.Sets.TrailingMode[Type] = 0;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 80;
			NPC.height = 110;
			NPC.damage = 55;
			NPC.defense = 22;
			NPC.lifeMax = 24000;
			NPC.HitSound = SoundID.NPCHit25;
			NPC.DeathSound = SoundID.NPCDeath28;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 8);
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.QueenSlime;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Ocean,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.CantorOfTheDeep"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CantorTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<CantorBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<SirenScale>(), 1, 20, 28));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Tidebreaker>(), ModContent.ItemType<SirensCall>(),
				ModContent.ItemType<TidalHymn>(), ModContent.ItemType<CoralSpireStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.GreaterHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedCantor, -1);
		}

		private void Next() {
			int count = PhaseTwo ? 4 : 3;
			SetState(((int)Current + 1) % count);
		}

		public override void AI() {
			if (!UpdateTarget(out Player player, 6000f)) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
			}
			if (PhaseTwo && NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				SoundEngine.PlaySound(SoundID.Item119, NPC.Center);
			}

			Timer++;
			switch (Current) {
				case Attack.SonicRings:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 340 : -340, -160), 8f, 0.05f);
					int interval = 55;
					if (Timer % interval == 0 && Counter < (PhaseTwo ? 4 : 3)) {
						SoundEngine.PlaySound(SoundID.Item103 with { Pitch = 0.3f }, NPC.Center);
						Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<SonicRing>(), RingDamage);
						Counter++;
					}
					// Phase two: each ring is followed by a second one, leaving a gap to slip through.
					if (PhaseTwo && Timer % interval == 18 && Counter >= 1 && Counter <= 4) {
						Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<SonicRing>(), RingDamage);
					}
					if (Timer >= interval * (PhaseTwo ? 4 : 3) + 60) {
						Next();
					}
					break;

				case Attack.TidalLances:
					HoverTo(player.Center + new Vector2(0, -330), 8f, 0.05f);
					if (Timer == 20 || (PhaseTwo && Timer == 70)) {
						SoundEngine.PlaySound(SoundID.Item85, player.Center);
						int lances = PhaseTwo ? 7 : 5;
						float spacing = 150f;
						float shift = Timer == 70 ? spacing / 2f : 0f;
						for (int i = 0; i < lances; i++) {
							float x = player.Center.X + (i - (lances - 1) / 2f) * spacing + shift;
							Shoot(new Vector2(x, player.Center.Y + 700f), Vector2.Zero, ModContent.ProjectileType<WaterLance>(), LanceDamage);
						}
					}
					if (Timer >= (PhaseTwo ? 70 : 20) + WaterLance.Warning + 60) {
						Next();
					}
					break;

				case Attack.SirenDash:
					DoDash(player);
					break;

				case Attack.Whirlpool:
					NPC.velocity *= 0.92f;
					// Pull the local player in. Each client does this for its own player.
					if (Main.netMode != NetmodeID.Server && Timer > 20 && Timer < 220) {
						Player local = Main.LocalPlayer;
						float dist = Vector2.Distance(local.Center, NPC.Center);
						if (!local.dead && dist < 1100f && dist > 60f) {
							local.velocity += (NPC.Center - local.Center).SafeNormalize(Vector2.Zero) * 0.28f;
						}
					}
					if (Timer > 20 && Timer < 220 && Timer % 8 == 0) {
						float ang = Timer * 0.12f;
						for (int i = 0; i < 2; i++) {
							Vector2 vel = (ang + MathHelper.Pi * i).ToRotationVector2() * 4.5f;
							Shoot(NPC.Center, vel, ModContent.ProjectileType<HostileBubble>(), BubbleDamage, 1f);
						}
					}
					if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
						Vector2 pos = NPC.Center + Main.rand.NextVector2CircularEdge(260, 260);
						Dust d = Dust.NewDustPerfect(pos, DustID.Water, (NPC.Center - pos).RotatedBy(1.2f) * 0.04f, 100, default, 1.3f);
						d.noGravity = true;
					}
					if (Timer >= 260) {
						Next();
					}
					break;
			}
			if (Current != Attack.SirenDash) {
				NPC.rotation = NPC.rotation.AngleLerp(NPC.velocity.X * 0.02f, 0.1f);
			}
			Lighting.AddLight(NPC.Center, 0.2f, 0.5f, 0.6f);
		}

		/// <summary>Counter: even = aim, odd = dash. Bubbles are left behind while dashing.</summary>
		private void DoDash(Player player) {
			int dashes = PhaseTwo ? 3 : 2;
			if (Counter % 2 == 0) {
				HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 380 : -380, -60), 14f, 0.1f);
				NPC.rotation = (player.Center - NPC.Center).ToRotation() - MathHelper.PiOver2;
				if (Timer >= (PhaseTwo ? 28 : 36)) {
					Timer = 0;
					Counter++;
					NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 22f;
					NPC.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item92, NPC.Center);
				}
			}
			else {
				NPC.rotation = NPC.velocity.ToRotation() - MathHelper.PiOver2;
				if (Timer % 4 == 0) {
					Shoot(NPC.Center, Main.rand.NextVector2Circular(1.5f, 1.5f), ModContent.ProjectileType<HostileBubble>(), BubbleDamage);
				}
				if (Timer > 22) {
					NPC.velocity *= 0.9f;
				}
				if (Timer >= 34) {
					Timer = 0;
					Counter++;
					if (Counter >= dashes * 2) {
						Next();
					}
				}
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
			int count = NPC.life <= 0 ? 60 : 4;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Water, hit.HitDirection * 2f, -1f, 0, default, 1.3f);
			}
		}

		public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (Current == Attack.SirenDash && Counter % 2 == 1) {
				Texture2D tex = TextureAssets.Npc[Type].Value;
				for (int k = 0; k < NPC.oldPos.Length; k++) {
					Vector2 pos = NPC.oldPos[k] + NPC.Size / 2f - screenPos;
					Color c = new Color(120, 220, 255, 0) * (0.4f * (NPC.oldPos.Length - k) / NPC.oldPos.Length);
					spriteBatch.Draw(tex, pos, NPC.frame, c, NPC.rotation, NPC.frame.Size() / 2f, NPC.scale, SpriteEffects.None, 0f);
				}
			}
			return true;
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.3f);
	}
}
