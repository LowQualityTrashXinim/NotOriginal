using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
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

namespace NotOriginal.Content.NPCs.Gloomcap
{
	/// <summary>Gloomcap Sovereign: post-Eye of Cthulhu boss of the Glowing Mushroom biome. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class GloomcapSovereign : BossBase
	{
		private enum Attack { SporeRain, CapSlam, MyceliumBolts, Bloom }

		private const int CloudDamage = 16;
		private const int SporeDamage = 18;
		private const int BoltDamage = 20;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 96;
			NPC.height = 84;
			NPC.damage = 24;
			NPC.defense = 10;
			NPC.lifeMax = 3800;
			NPC.HitSound = SoundID.NPCHit18;
			NPC.DeathSound = SoundID.NPCDeath21;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.value = Item.buyPrice(gold: 3);
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss2;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundMushroom,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.GloomcapSovereign"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<GloomcapTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<GloomcapBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<GlowcapFiber>(), 1, 18, 26));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Mycelium>(), ModContent.ItemType<Shroomshot>(),
				ModContent.ItemType<SporeWand>(), ModContent.ItemType<GlowcapStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.LesserHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedGloomcap, -1);
		}

		private void Next() {
			int count = PhaseTwo ? 4 : 3;
			SetState(((int)Current + 1) % count);
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
			}
			if (PhaseTwo && NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
				for (int i = 0; i < 40; i++) {
					Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.GlowingMushroom, Main.rand.NextFloat(-5, 5), Main.rand.NextFloat(-5, 5), 0, default, 1.5f);
				}
			}

			Timer++;
			switch (Current) {
				case Attack.SporeRain:
					HoverTo(player.Center + new Vector2((float)Math.Sin(Timer * 0.03f) * 220f, -260f), 6f, 0.05f);
					if (Timer % (PhaseTwo ? 14 : 20) == 0) {
						SoundEngine.PlaySound(SoundID.Item34 with { Volume = 0.4f, Pitch = -0.5f }, NPC.Center);
						Shoot(NPC.Bottom + new Vector2(Main.rand.NextFloat(-40, 40), -10), new Vector2(0, 0.5f), ModContent.ProjectileType<SporeCloud>(), CloudDamage);
					}
					if (Timer >= 170) {
						Next();
					}
					break;

				case Attack.CapSlam:
					DoCapSlam(player);
					break;

				case Attack.MyceliumBolts:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 300 : -300, -120), 7f, 0.06f);
					if (Timer % 45 == 0 && Counter < 3) {
						SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
						int bolts = PhaseTwo ? 5 : 3;
						Vector2 aim = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 5f;
						for (int i = 0; i < bolts; i++) {
							float rot = MathHelper.Lerp(-0.6f, 0.6f, i / (float)(bolts - 1));
							Shoot(NPC.Center, aim.RotatedBy(rot), ModContent.ProjectileType<MyceliumBolt>(), BoltDamage, 0f, player.whoAmI);
						}
						Counter++;
					}
					if (Timer >= 45 * 3 + 50) {
						Next();
					}
					break;

				case Attack.Bloom:
					HoverTo(player.Center + new Vector2(0, -300), 6f, 0.05f);
					if (Timer == 20) {
						SoundEngine.PlaySound(SoundID.Item76, NPC.Center);
						for (int i = 0; i < 4; i++) {
							Vector2 spot = player.Center + (MathHelper.PiOver4 + MathHelper.PiOver2 * i).ToRotationVector2() * 220f;
							Shoot(spot, Vector2.Zero, ModContent.ProjectileType<SporeMine>(), SporeDamage);
						}
					}
					if (Timer >= 20 + SporeMine.Fuse + 50) {
						Next();
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.03f;
			Lighting.AddLight(NPC.Center, 0.15f, 0.35f, 0.8f);
		}

		/// <summary>Counter: even = rise and shake, odd = slam. Two slams, three in phase two.</summary>
		private void DoCapSlam(Player player) {
			int slams = PhaseTwo ? 3 : 2;
			if (Counter % 2 == 0) {
				int rise = 40;
				int shake = PhaseTwo ? 18 : 26;
				if (Timer < rise) {
					HoverTo(player.Center + new Vector2(0, -360), 14f, 0.15f);
				}
				else {
					NPC.velocity *= 0.8f;
					NPC.position.X += Main.rand.NextFloat(-2f, 2f);
				}
				if (Timer >= rise + shake) {
					Timer = 0;
					Counter++;
					NPC.velocity = new Vector2((player.Center.X - NPC.Center.X) / 40f, 17f);
					NPC.netUpdate = true;
					SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.8f }, NPC.Center);
				}
			}
			else {
				bool hitBottom = NPC.Center.Y > player.Center.Y + 40 || Timer >= 45;
				if (hitBottom) {
					SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
					int count = PhaseTwo ? 12 : 8;
					for (int i = 0; i < count; i++) {
						float ang = MathHelper.Lerp(-MathHelper.Pi + 0.3f, -0.3f, i / (float)(count - 1));
						Shoot(NPC.Center, ang.ToRotationVector2() * Main.rand.NextFloat(6f, 8.5f), ModContent.ProjectileType<SporeBullet>(), SporeDamage);
					}
					NPC.velocity *= 0.1f;
					Timer = 0;
					Counter++;
					if (Counter >= slams * 2) {
						Next();
					}
				}
			}
		}

		public override void FindFrame(int frameHeight) {
			if (++NPC.frameCounter >= 8) {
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
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.GlowingMushroom, hit.HitDirection * 2f, -1f);
			}
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.35f);
	}
}
