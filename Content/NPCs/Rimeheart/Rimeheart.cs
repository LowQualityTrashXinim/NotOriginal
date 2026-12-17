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

namespace NotOriginal.Content.NPCs.Rimeheart
{
	/// <summary>Rimeheart: a frozen crystal heart in the Snow biome, fought after a mechanical boss. See docs/DESIGN.md.</summary>
	[AutoloadBossHead]
	public class Rimeheart : BossBase
	{
		private enum Attack { IcicleRain, FrostBeams, ShardOrbit }

		private const int IcicleDamage = 60;
		private const int BeamDamage = 70;
		private const int ShardDamage = 62;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;

		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 6;
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Frostburn2] = true;
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		public override void SetDefaults() {
			NPC.width = 84;
			NPC.height = 96;
			NPC.damage = 70;
			NPC.defense = 28;
			NPC.lifeMax = 36000;
			NPC.HitSound = SoundID.NPCHit5;
			NPC.DeathSound = SoundID.NPCDeath7;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.coldDamage = true;
			NPC.value = Item.buyPrice(gold: 12);
			NPC.boss = true;
			NPC.npcSlots = 12f;
			NPC.aiStyle = -1;
			if (!Main.dedServ) {
				Music = MusicID.Boss4;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Snow,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary.Rimeheart"),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RimeheartTrophyItem>(), 10));
			npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<RimeheartBag>()));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(ModContent.ItemType<RimeShard>(), 1, 20, 28));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, ModContent.ItemType<Rimecleaver>(), ModContent.ItemType<HailstormRepeater>(),
				ModContent.ItemType<ShatterglassWand>(), ModContent.ItemType<FrostlingStaff>()));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = ItemID.GreaterHealingPotion;
		}

		public override void OnKill() {
			NPC.SetEventFlagCleared(ref DownedBossSystem.downedRimeheart, -1);
		}

		private void Next() {
			SetState(((int)Current + 1) % 3);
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
				SoundEngine.PlaySound(SoundID.Item120, NPC.Center);
			}

			Timer++;
			switch (Current) {
				case Attack.IcicleRain:
					HoverTo(player.Center + new Vector2((float)System.Math.Sin(Timer * 0.03f) * 200f, -300f), 8f, 0.05f);
					if (Timer > 15 && Timer < 175 && Timer % (PhaseTwo ? 6 : 10) == 0) {
						Vector2 spot = new Vector2(player.Center.X + Main.rand.NextFloat(-620f, 620f), player.Center.Y - 520f);
						Shoot(spot, Vector2.Zero, ModContent.ProjectileType<FallingIcicle>(), IcicleDamage);
					}
					if (Timer >= 175 + FallingIcicle.Warning + 40) {
						Next();
					}
					break;

				case Attack.FrostBeams:
					HoverTo(player.Center + new Vector2(0, -200f), 5f, 0.05f);
					if (Timer == 10) {
						int beams = PhaseTwo ? 4 : 3;
						float start = (player.Center - NPC.Center).ToRotation() + MathHelper.Pi / beams;
						for (int i = 0; i < beams; i++) {
							float dir = PhaseTwo && i % 2 == 1 ? -1f : 1f;
							Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<FrostBeam>(), BeamDamage,
								start + MathHelper.TwoPi * i / beams, NPC.whoAmI, 0.011f * dir);
						}
					}
					if (Timer >= 10 + FrostBeam.Warning + FrostBeam.Active + 30) {
						Next();
					}
					break;

				case Attack.ShardOrbit:
					HoverTo(player.Center + new Vector2(player.Center.X < NPC.Center.X ? 260 : -260, -160f), 6f, 0.05f);
					if (Timer == 10) {
						SoundEngine.PlaySound(SoundID.Item30, NPC.Center);
						for (int i = 0; i < 12; i++) {
							Shoot(NPC.Center, Vector2.Zero, ModContent.ProjectileType<OrbitShard>(), ShardDamage, NPC.whoAmI, i);
						}
					}
					if (Timer >= 10 + OrbitShard.OrbitTime + OrbitShard.HoldTime + 12 * OrbitShard.LaunchSpacing + 40) {
						Next();
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, 0.35f, 0.6f, 0.8f);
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
			int count = NPC.life <= 0 ? 70 : 4;
			for (int i = 0; i < count; i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Ice, hit.HitDirection * 2f, -1f, 0, default, 1.3f);
			}
		}

		public override Color? GetAlpha(Color drawColor) => Color.Lerp(drawColor, Color.White, 0.45f);
	}
}
