using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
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

namespace NotOriginal.Content.NPCs.SerMirrin
{
	/// <summary>
	/// Ser Mirrin, the Echo Duelist. An echo of a knight, fought underground in Hardmode. He copies the class of the weapon you're holding
	/// and every few attacks raises his guard: hit him then and he takes little damage and counters.
	/// </summary>
	[AutoloadBossHead]
	public class SerMirrin : W6GroundBoss
	{
		private enum Attack { Approach, Strike, Guard, Counter }
		private enum Stance { Blade, Bow, Magic, Banner }

		protected override W6Boss BossId => W6Boss.Mirrin;
		protected override int MaterialType => ModContent.ItemType<ValorShard>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Riposte>(), ModContent.ItemType<DuelistsLongbow>(), ModContent.ItemType<FeintTome>(), ModContent.ItemType<SquiresBanner>() };
		protected override int BagType => ModContent.ItemType<MirrinBag>();
		protected override int TrophyType => ModContent.ItemType<MirrinTrophyItem>();
		protected override int HealPotion => ItemID.GreaterHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Underground;
		protected override Color? DialogueColor => new Color(190, 205, 240);

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private Stance stance;
		private int attacksDone;
		private bool counterQueued;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 36;
			NPC.height = 58;
			BossDefaults(26000, 26, 60, MusicID.Boss2, 8);
			NPC.noGravity = false;
			NPC.noTileCollide = false;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath6;
		}

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write((byte)stance);
			writer.Write((byte)attacksDone);
			writer.Write(counterQueued);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			stance = (Stance)reader.ReadByte();
			attacksDone = reader.ReadByte();
			counterQueued = reader.ReadBoolean();
		}

		private static Stance StanceFor(Player player) {
			DamageClass c = player.HeldItem.DamageType;
			if (c.CountsAsClass(DamageClass.Melee)) return Stance.Blade;
			if (c.CountsAsClass(DamageClass.Ranged)) return Stance.Bow;
			if (c.CountsAsClass(DamageClass.Magic)) return Stance.Magic;
			if (c.CountsAsClass(DamageClass.Summon)) return Stance.Banner;
			return (Stance)Main.rand.Next(4);
		}

		private float PreferredDistance => stance switch {
			Stance.Blade => 90f,
			Stance.Bow => 420f,
			Stance.Magic => 300f,
			_ => 250f,
		};

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				Say("Spawn");
			}
			if (!UpdateTarget(out Player player)) {
				NPC.noTileCollide = true;
				NPC.noGravity = true;
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
				Say("Phase");
			}
			if (counterQueued && Current == Attack.Guard && IsServer) {
				counterQueued = false;
				Say("Parry");
				SetState((int)Attack.Counter);
			}
			if (Current != Attack.Counter && Current != Attack.Strike && HandleStuck(player)) {
				return;
			}
			Timer++;
			int dir = player.Center.X < NPC.Center.X ? -1 : 1;
			switch (Current) {
				case Attack.Approach:
					if (Timer == 1 && IsServer) {
						stance = StanceFor(player);
						NPC.netUpdate = true;
					}
					float dist = System.Math.Abs(player.Center.X - NPC.Center.X);
					float want = PreferredDistance;
					NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, (dist > want ? dir : -dir) * (PhaseTwo ? 5f : 4f), 0.12f);
					if (Grounded && (NPC.collideX || player.Bottom.Y < NPC.Top.Y - 60f) && Timer % 20 == 0) {
						NPC.velocity.Y = -9f;
					}
					if (Timer > (PhaseTwo ? 30 : 45)) {
						SetState((int)Attack.Strike);
					}
					break;

				case Attack.Strike:
					Strike(player, dir);
					break;

				case Attack.Guard:
					NPC.velocity.X *= 0.8f;
					if (Main.netMode != NetmodeID.Server && Main.rand.NextBool(2)) {
						Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, DustID.Silver, 0, -1f, 100, default, 1.2f).noGravity = true;
					}
					if (Timer > 75) {
						SetState((int)Attack.Approach);
					}
					break;

				case Attack.Counter:
					NPC.noGravity = true;
					if (Timer == 1) {
						NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 17f;
						SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
						Ring(NPC.Center, 12, 9f, 46, HColor.Steel, 0f, 0, true);
					}
					if (Timer > 24) {
						NPC.noGravity = false;
						NPC.velocity *= 0.3f;
						SetState((int)Attack.Approach);
					}
					break;
			}
			NPC.spriteDirection = NPC.direction = dir;
		}

		private void FinishStrike() {
			attacksDone++;
			NPC.noGravity = false;
			bool guard = attacksDone % (PhaseTwo ? 2 : 3) == 0;
			SetState((int)(guard ? Attack.Guard : Attack.Approach));
		}

		private void Strike(Player player, int dir) {
			int speedup = PhaseTwo ? 6 : 0;
			switch (stance) {
				case Stance.Blade: {
					int cycle = 40 - speedup;
					int phase = (int)Timer % cycle;
					NPC.noGravity = true;
					if (phase == 1) {
						NPC.velocity = Vector2.Zero;
					}
					else if (phase == 16 - speedup / 2) {
						NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 15f;
						SoundEngine.PlaySound(SoundID.Item1, NPC.Center);
					}
					else if (phase == cycle - 1) {
						Vector2 perp = NPC.velocity.SafeNormalize(Vector2.UnitX).RotatedBy(MathHelper.PiOver2);
						for (int s = -1; s <= 1; s += 2) {
							Shoot(NPC.Center, perp * 7f * s, ModContent.ProjectileType<HShard>(), 40, HColor.Steel);
						}
						NPC.velocity *= 0.2f;
					}
					if (Timer >= cycle * 3) {
						FinishStrike();
					}
					break;
				}
				case Stance.Bow:
					if (Timer == 1 && Grounded) {
						NPC.velocity = new Vector2(-dir * 8f, -7f);
					}
					if (Timer == 30 || Timer == 50 - speedup || Timer == 70 - speedup * 2) {
						Fan(NPC.Center, player.Center, 5, 0.5f, 12f, 42, HColor.Steel);
						SoundEngine.PlaySound(SoundID.Item5, NPC.Center);
					}
					if (Timer > 90) {
						FinishStrike();
					}
					break;
				case Stance.Magic:
					NPC.velocity.X *= 0.85f;
					if (Timer == 20 || Timer == 70 - speedup) {
						Ring(NPC.Center, PhaseTwo ? 8 : 6, 6f, 44, HColor.Holy, Main.rand.NextFloat(MathHelper.TwoPi), 4);
						SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
					}
					if (Timer > 110) {
						FinishStrike();
					}
					break;
				case Stance.Banner:
					NPC.velocity.X *= 0.85f;
					if (Timer == 20) {
						for (int k = -1; k <= 1; k += 2) {
							float angle = MathHelper.PiOver4 * k + (k < 0 ? MathHelper.Pi : 0f);
							Vector2 start = player.Center - angle.ToRotationVector2() * 1000f;
							Beam(start, angle, 46, HColor.Steel, 0f, false, 2000f);
						}
						for (int z = 0; z < (PhaseTwo ? 4 : 3); z++) {
							Zone(player.Center + Main.rand.NextVector2Circular(260f, 160f), 70f, 60, 46, HColor.Steel);
						}
					}
					if (Timer > 20 + HBeam.Warning + HBeam.Active + 15) {
						FinishStrike();
					}
					break;
			}
		}

		public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) {
			if (Current == Attack.Guard) {
				modifiers.FinalDamage *= 0.2f;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Current == Attack.Guard && Timer > 5) {
				counterQueued = true; // HitEffect also runs on the server, which then starts the counter
			}
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			for (int i = 0; i < (NPC.life <= 0 ? 40 : 3); i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Silver, hit.HitDirection * 2f, -1f);
			}
		}

		public override Color? GetAlpha(Color drawColor) => Current == Attack.Guard ? Color.Lerp(drawColor, new Color(220, 230, 255), 0.6f) : null;
	}
}
