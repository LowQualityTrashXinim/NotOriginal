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

namespace NotOriginal.Content.NPCs.Cinderbell
{
	/// <summary>Cinderbell: a molten bell in the Underworld, fought after Skeletron. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class Cinderbell : BossBase
	{
		private enum Attack { Toll, Pendulum, BellDrop, ResonanceCascade, EmberRain, ChimeCross, DeathKnell }

		private const int RingDamage = 30;
		private const int EmberDamage = 26;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool Desperate => Phase >= 2;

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
			if (!IsServer) {
				return; // the server picks the next attack and syncs it
			}
			int[] pool = PhaseTwo
				? new[] { (int)Attack.Toll, (int)Attack.Pendulum, (int)Attack.BellDrop, (int)Attack.ResonanceCascade, (int)Attack.EmberRain, (int)Attack.ChimeCross }
				: new[] { (int)Attack.Toll, (int)Attack.Pendulum, (int)Attack.BellDrop, (int)Attack.EmberRain };
			SetState(BossKit.Pick((int)Current, pool));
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

			if (!Desperate && NPC.life < NPC.lifeMax / 5 && IsServer) {
				Phase = 2;
				SetState((int)Attack.DeathKnell);
			}
			if (Desperate && NPC.localAI[1] == 0f) {
				NPC.localAI[1] = 1f;
				SoundEngine.PlaySound(SoundID.Item119 with { Pitch = -0.6f }, NPC.Center);
			}

			Timer++;
			float swing = 0f;
			switch (Current) {
				case Attack.EmberRain:
					DoEmberRain(player);
					break;

				case Attack.ChimeCross:
					DoChimeCross(player);
					swing = (float)Math.Sin(Timer * 0.3f) * 0.2f;
					break;

				case Attack.DeathKnell:
					DoDeathKnell(player);
					swing = (float)Math.Sin(Timer * 0.45f) * 0.35f;
					break;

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
				if (Timer == 35) {
					BossKit.Telegraph(NPC, NPC.Center, MathHelper.PiOver2, (PhaseTwo ? 55 : 65) - 35, HColor.Brass, 520f, true);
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

		/// <summary>Molten droplets fall around the player from above (each warned by a line), with a toll halfway through.</summary>
		private void DoEmberRain(Player player) {
			HoverTo(player.Center + new Vector2(0, -400f), 7f, 0.06f);
			if (Timer >= 20 && Timer <= 150 && Timer % (PhaseTwo ? 9 : 12) == 0) {
				BossKit.Falling(NPC, new Vector2(player.Center.X + Main.rand.NextFloat(-480f, 480f), player.Center.Y - 460f), 40, EmberDamage, HColor.Brass);
			}
			if (Timer == 90) {
				TollRing();
			}
			if (Timer >= 210) {
				Next();
			}
		}

		/// <summary>Phase two: the bell rings out a turning cross of fire beams, then a second cross turning the other way.</summary>
		private void DoChimeCross(Player player) {
			if (Timer < 20) {
				HoverTo(player.Center + new Vector2(0, -260f), 10f, 0.1f);
			}
			else {
				NPC.velocity *= 0.85f;
			}
			if (Timer == 25 || Timer == 95) {
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.2f }, NPC.Center);
				bool second = Timer == 95;
				float start = (player.Center - NPC.Center).ToRotation() + (second ? 0f : MathHelper.PiOver4);
				for (int i = 0; i < 4; i++) {
					BossKit.Beam(NPC, NPC.Center, start + i * MathHelper.PiOver2, RingDamage, HColor.Brass, second ? -0.01f : 0.01f, true, 900f);
				}
			}
			if (Timer >= 95 + HBeam.Warning + HBeam.Active + 30) {
				Next();
			}
		}

		/// <summary>Desperation (once, at 20%): the death knell. Eight tolls in quick succession while embers spiral out.</summary>
		private void DoDeathKnell(Player player) {
			HoverTo(player.Center + new Vector2(0, -280f), 4f, 0.05f);
			if (Timer >= 30 && Timer <= 30 + 7 * 32 && (Timer - 30) % 32 == 0) {
				TollRing();
			}
			if (Timer > 30 && Timer < 30 + 8 * 32 && Timer % 5 == 0) {
				for (int arm = 0; arm < 2; arm++) {
					float a = Timer * 0.07f + arm * MathHelper.Pi;
					BossKit.Shoot(NPC, NPC.Center, a.ToRotationVector2() * 6f, ModContent.ProjectileType<HostileEmber>(), EmberDamage);
				}
			}
			if (Timer >= 30 + 8 * 32 + 40) {
				Next();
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

	/// <summary>Falling ember from Cinderbell. Arcs with gravity.</summary>
	public class HostileEmber : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.hostile = true;
			Projectile.penetrate = 1;
			Projectile.timeLeft = 240;
			Projectile.tileCollide = true;
		}

		public override void AI() {
			Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + 0.16f, 11f);
			Projectile.rotation += 0.2f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.25f, 0.05f);
			if (Main.rand.NextBool(3)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1f).noGravity = true;
			}
		}

		public override void OnHitPlayer(Player target, Player.HurtInfo info) {
			target.AddBuff(BuffID.OnFire, 120);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
