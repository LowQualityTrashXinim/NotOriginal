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

namespace NotOriginal.Content.NPCs.Cinderbell
{
	/// <summary>Cinderbell: a molten bell in the Underworld, fought after Skeletron. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class Cinderbell : BossBase
	{
		private enum Attack { Toll, Pendulum, BellDrop, ResonanceCascade }

		private const int RingDamage = 30;
		private const int EmberDamage = 26;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 4;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.OnFire] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.OnFire3] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 90;
			NPC.height = 96;
			NPC.damage = 35;
			NPC.defense = 14;
			NPC.lifeMax = 6000;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.lavaImmune = true;
			NPC.value = Item.buyPrice(gold: 5);
			NPC.boss = true;
			NPC.npcSlots = 10f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss3;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.TheUnderworld,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Cinderbell"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CinderbellTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<CinderbellBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<EmberBronze>(), 1, 18, 26));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<EmberRapier>(), ModContent.ItemType<BellmouthBlunderbuss>(),
				ModContent.ItemType<MoltenChime>(), ModContent.ItemType<CinderChimeRod>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.HealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedCinderbell, -1);
		}

		private void Next() {
			SetState(((int)Current + 1) % (PhaseTwo ? 4 : 3));
		}

		private void TollRing() {
			SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.6f, Volume = 1f }, NPC.Center);
			Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<SonicRing>(), RingDamage, 0f, 1f);
			if (PhaseTwo) {
				for (int i = 0; i < 8; i++) {
					float ang = -MathHelper.Pi + MathHelper.Pi * (i + 0.5f) / 8f;
					Shoot(NPC.Bottom, ang.ToRotationVector2() * 7f, ModContent.ProjectileType<HostileEmber>(), EmberDamage);
				}
			}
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
				SoundEngine.PlaySound(SoundID.Item70 with { Pitch = -0.6f }, NPC.Center);
				for (int i = 0; i < 40; i++) {
					Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Torch, Main.rand.NextFloat(-6, 6), Main.rand.NextFloat(-6, 6), 0, default, 2f).noGravity = true;
				}
			}

			Timer++;
			float swing = 0f;
			switch (Current) {
				case Attack.Toll:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 280 : -280, -220), 7f, 0.05f);
					swing = (float)Math.Sin(Timer * 0.2f) * 0.25f;
					if (Timer == 40 || Timer == 100 || Timer == 160) {
						TollRing();
					}
					if (Timer >= 210) {
						Next();
					}
					break;

				case Attack.Pendulum: {
						Vector2 anchor = player.Center + new Vector2(0, -430);
						float angle = (float)Math.Sin(Timer * (PhaseTwo ? 0.05f : 0.04f)) * 1.1f;
						Vector2 spot = anchor + new Vector2((float)Math.Sin(angle), (float)Math.Cos(angle)) * 300f;
						HoverTo(spot, 22f, 0.25f);
						swing = -angle * 0.6f;
						if (Timer % (PhaseTwo ? 7 : 10) == 0) {
							Shoot(NPC.Bottom, new Vector2(Main.rand.NextFloat(-1f, 1f), 2f), ModContent.ProjectileType<HostileEmber>(), EmberDamage);
						}
						if (Timer >= 260) {
							Next();
						}
						break;
					}

				case Attack.BellDrop:
					DoBellDrop(player);
					break;

				case Attack.ResonanceCascade:
					NPC.velocity *= 0.9f;
					swing = (float)Math.Sin(Timer * 0.4f) * 0.3f;
					if (Timer == 30 || Timer == 46 || Timer == 62) {
						TollRing();
					}
					if (Timer >= 130) {
						Next();
					}
					break;
			}
			NPC.rotation = NPC.rotation.AngleLerp(swing, 0.2f);
			Lighting.AddLight(NPC.Center, 0.8f, 0.45f, 0.1f);
		}

		private void DoBellDrop(Player player) {
			int drops = PhaseTwo ? 3 : 2;
			if (Counter % 2 == 0) {
				if (Timer < 35) {
					HoverTo(player.Center + new Vector2(0, -380), 14f, 0.15f);
				}
				else {
					NPC.velocity *= 0.8f;
					NPC.position.X += Main.rand.NextFloat(-2f, 2f);
				}
				if (Timer >= (PhaseTwo ? 55 : 65)) {
					Timer = 0;
					Counter++;
					NPC.velocity = new Vector2((player.Center.X - NPC.Center.X) / 30f, 18f);
					NPC.netUpdate = true;
				}
			}
			else if (NPC.Center.Y > player.Center.Y + 30 || Timer >= 45) {
				SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
				TollRing();
				int count = PhaseTwo ? 12 : 8;
				for (int i = 0; i < count; i++) {
					float ang = MathHelper.Lerp(-MathHelper.Pi + 0.3f, -0.3f, i / (float)(count - 1));
					Shoot(NPC.Center, ang.ToRotationVector2() * Main.rand.NextFloat(7f, 10f), ModContent.ProjectileType<HostileEmber>(), EmberDamage);
				}
				NPC.velocity *= 0.1f;
				Timer = 0;
				Counter++;
				if (Counter >= drops * 2) {
					Next();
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
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Torch, hit.HitDirection * 2f, -1f, 0, default, 1.4f);
			}
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.5f);
	}
}
