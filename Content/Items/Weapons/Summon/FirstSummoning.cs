using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Summons a small copy of The Original that fights enemies with the boss's own attacks. Takes two minion slots.</summary>
	public class FirstSummoning : MinionStaff
	{
		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			ItemID.Sets.StaffMinionSlotsRequired[Type] = 2f;
		}

		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 150;
			Item.knockBack = 3f;
			Item.mana = 20;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<OriginMinionBuff>();
			Item.shoot = ModContent.ProjectileType<OriginMinion>();
		}
	}

	public class OriginMinionBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<OriginMinion>();
	}

	/// <summary>
	/// First Summoning: a small Original that runs the boss's attack loop against enemies instead of players.
	/// It always fights like the boss's second phase: two of its ten attacks at once (the primary and the one three after it),
	/// and like its last phase, a ring of homing shards after every attack. With no enemy near, it waits beside its owner.
	/// ai[0] = attack timer, ai[1] = primary attack. Only the owner's client spawns the attacks.
	/// </summary>
	public class OriginMinion : FloatingMinion
	{
		private const int Attacks = 10;

		protected override int BuffType => ModContent.BuffType<OriginMinionBuff>();

		public override string Texture => "NotOriginal/Content/NPCs/Original/TheOriginal";

		private ref float Timer => ref Projectile.ai[0];
		private int Primary => (int)Projectile.ai[1] % Attacks;
		private int Secondary => (Primary + 3) % Attacks;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 6;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 46;
			Projectile.height = 54;
			Projectile.minionSlots = 2f;
		}

		public override bool? CanDamage() => false;

		public override bool MinionContactDamage() => false;

		private static int Duration(int attack) => attack switch {
			0 => 70,
			1 => 110,
			2 => 70,
			3 => 100,
			4 => 60,
			5 => 80,
			6 => 70,
			7 => 90,
			8 => 100,
			_ => 80,
		};

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
			}
			Vector2 idle = IdlePosition(owner, 70f, 50f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 1100f);
			Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.55f);
			if (target == null) {
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 600f ? 20f : 9f, 16f);
				Timer = 0;
				return;
			}
			// Like the boss: hover above the target and drift side to side; close in a little for the turning beams.
			bool beams = Primary == 3 || Secondary == 3;
			Vector2 hover = beams ? target.Center + new Vector2(0, -200f) : target.Center + new Vector2((float)Math.Sin(Main.GameUpdateCount * 0.02f + Projectile.minionPos) * 220f, -260f);
			MoveTowards(hover, 16f, 14f);

			int t = (int)++Timer;
			if (Projectile.owner == Main.myPlayer) {
				Run(Primary, t, target);
				Run(Secondary, t, target);
			}
			if (t >= Math.Max(Duration(Primary), Duration(Secondary))) {
				if (Projectile.owner == Main.myPlayer) {
					// First Sin: a ring of homing shards after every attack.
					for (int i = 0; i < 8; i++) {
						Bolt((MathHelper.TwoPi * i / 8f).ToRotationVector2() * 7f, 0.3f, 9, 1, true);
					}
					int next;
					do {
						next = Main.rand.Next(Attacks);
					} while (next == Primary);
					Projectile.ai[1] = next;
					Projectile.netUpdate = true;
				}
				SoundEngine.PlaySound(SoundID.Item101 with { Volume = 0.5f }, Projectile.Center);
				Timer = 0;
			}
		}

		// ------------------------------------------------------------------ attacks (owner's client only)
		private int Dmg(float mult) => Math.Max(1, (int)(Projectile.damage * mult));

		private void Beam(Vector2 from, Vector2 to, float mult, W5Style style, int life = 16) =>
			W5.Beam(Projectile.GetSource_FromThis(), from, to, Dmg(mult), Projectile.owner, style, DamageClass.Summon, life);

		private void Burst(Vector2 at, float radius, float mult, W5Style style) =>
			W5.Burst(Projectile.GetSource_FromThis(), at, radius, Dmg(mult), 3f, Projectile.owner, style, DamageClass.Summon);

		private void Delayed(Vector2 at, int delay, float radius, float mult, W5Style style) {
			Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), at, Vector2.Zero, ModContent.ProjectileType<DelayedBurst>(), Dmg(mult), 2f, Projectile.owner,
				delay, radius, (int)style);
			p.DamageType = DamageClass.Summon;
		}

		private void Bolt(Vector2 velocity, float mult, int color, int behaviour, bool shard = false, Vector2? from = null) {
			Projectile p = W6Shoot.Bolt(Projectile.GetSource_FromThis(), from ?? Projectile.Center, velocity, Dmg(mult), 1f, Projectile.owner, color, behaviour, 0, shard);
			p.DamageType = DamageClass.Summon;
		}

		private void Run(int attack, int t, NPC target) {
			Vector2 c = target.Center;
			switch (attack) {
				case 0: // Root Eruption: pillars burst up along the ground under the target, then again shifted half a step.
					if (t == 10 || t == 40) {
						float shift = t == 40 ? 45f : 0f;
						for (int i = -2; i <= 2; i++) {
							float x = c.X + i * 90f + shift;
							if (WorldHelper.TryFindGround(x, target.Bottom.Y - 16f, out float gy)) {
								Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), new Vector2(x, gy), Vector2.Zero, ModContent.ProjectileType<EarthPillar>(),
									Dmg(0.6f), 4f, Projectile.owner);
								p.DamageType = DamageClass.Summon;
							}
						}
						SoundEngine.PlaySound(SoundID.Item8 with { Pitch = -0.6f, Volume = 0.6f }, c);
					}
					break;
				case 1: // Sonic Rings: rings ring out over the target.
					if (t % 25 == 0 && t <= 100) {
						Burst(c, 120f, 0.5f, W5Style.Music);
						SoundEngine.PlaySound(SoundID.Item103 with { Volume = 0.4f }, c);
					}
					break;
				case 2: // Ink Lines: four lines cross through the target, twice.
					if (t == 10 || t == 40) {
						float baseAngle = Main.rand.NextFloat(MathHelper.Pi);
						for (int i = 0; i < 4; i++) {
							Vector2 d = (baseAngle + i * MathHelper.PiOver4).ToRotationVector2() * 320f;
							Vector2 o = c + Main.rand.NextVector2Circular(30f, 30f);
							Beam(o - d, o + d, 0.6f, W5Style.Ink);
						}
					}
					break;
				case 3: // Frost Beams: three beams turn around the Original.
					if (t % 8 == 0 && t <= 96) {
						float a0 = (c - Projectile.Center).ToRotation() + t * 0.03f;
						for (int i = 0; i < 3; i++) {
							Vector2 d = (a0 + MathHelper.TwoPi * i / 3f).ToRotationVector2();
							Beam(Projectile.Center, Projectile.Center + d * 620f, 0.35f, W5Style.Ice, 10);
						}
					}
					break;
				case 4: // Constellation: seven stars round the target, each linked to the star three along.
					if (t == 10) {
						Vector2[] nodes = new Vector2[7];
						float offset = Main.rand.NextFloat(MathHelper.TwoPi);
						for (int i = 0; i < 7; i++) {
							nodes[i] = c + (offset + MathHelper.TwoPi * i / 7f).ToRotationVector2() * Main.rand.NextFloat(180f, 260f);
						}
						for (int i = 0; i < 7; i++) {
							Beam(nodes[i], nodes[(i + 3) % 7], 0.6f, W5Style.Star, 24);
						}
						SoundEngine.PlaySound(SoundID.Item9 with { Volume = 0.6f }, c);
					}
					break;
				case 5: // Fairy Ring: a ring of delayed bursts closes on the target, then a tighter one.
					if (t == 10 || t == 40) {
						bool inner = t == 40;
						int count = inner ? 7 : 10;
						float radius = inner ? 80f : 150f;
						float start = Main.rand.NextFloat(MathHelper.TwoPi);
						for (int i = 0; i < count; i++) {
							Delayed(c + (start + MathHelper.TwoPi * i / count).ToRotationVector2() * radius, 30, 50f, 0.5f, W5Style.Ice);
						}
						SoundEngine.PlaySound(SoundID.Item76 with { Volume = 0.6f }, c);
					}
					break;
				case 6: // Mirage Beams: five beams converge on the target, then five more from between them.
					if (t == 10 || t == 40) {
						float turn = t == 40 ? MathHelper.Pi / 5f : 0f;
						for (int i = 0; i < 5; i++) {
							Vector2 d = (turn + i * MathHelper.TwoPi / 5f).ToRotationVector2() * 320f;
							Beam(c + d, c - d, 0.6f, W5Style.Sand);
						}
						SoundEngine.PlaySound(SoundID.Item19 with { Pitch = -0.3f, Volume = 0.6f }, c);
					}
					break;
				case 7: // Chime Cross: a cross of beams from the Original, then a second turned 45 degrees.
					if (t == 15 || t == 55) {
						float start = (c - Projectile.Center).ToRotation() + (t == 55 ? MathHelper.PiOver4 : 0f);
						for (int i = 0; i < 4; i++) {
							Beam(Projectile.Center, Projectile.Center + (start + i * MathHelper.PiOver2).ToRotationVector2() * 820f, 0.6f, W5Style.Brass, 18);
						}
						SoundEngine.PlaySound(SoundID.Item35 with { Pitch = 0.2f, Volume = 0.6f }, Projectile.Center);
					}
					break;
				case 8: // Prism Cage: a box of light round the target while prism bolts pour in.
					if (t == 10) {
						const float half = 140f;
						Beam(c + new Vector2(-300f, -half), c + new Vector2(300f, -half), 0.5f, W5Style.Light, 24);
						Beam(c + new Vector2(-300f, half), c + new Vector2(300f, half), 0.5f, W5Style.Light, 24);
						Beam(c + new Vector2(-half, -300f), c + new Vector2(-half, 300f), 0.5f, W5Style.Light, 24);
						Beam(c + new Vector2(half, -300f), c + new Vector2(half, 300f), 0.5f, W5Style.Light, 24);
						SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f, Volume = 0.6f }, c);
					}
					if (t > 20 && t <= 90 && t % 10 == 0) {
						Vector2 aim = (c - Projectile.Center).SafeNormalize(Vector2.UnitY);
						int[] colors = { 10, 2, 8 };
						for (int i = -1; i <= 1; i++) {
							Bolt(aim.RotatedBy(i * 0.25f) * 11f, 0.35f, colors[i + 1], 1);
						}
					}
					break;
				default: // Mirror Walls: a wall of mirror shards sweeps across the target from one side, then the other.
					if (t == 10 || t == 50) {
						int dir = t == 10 ? 1 : -1;
						for (int i = -4; i <= 4; i++) {
							Bolt(new Vector2(dir * 14f, 0f), 0.45f, 3, 0, true, c + new Vector2(-dir * 420f, i * 40f));
						}
						SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.6f }, c);
					}
					break;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			// The boss's look at a third of its size, with its slowly cycling colour halo.
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Rectangle frame = tex.Frame(1, Main.projFrames[Type], 0, Projectile.frame);
			Vector2 pos = Projectile.Center - Main.screenPosition;
			const float scale = 0.42f;
			Color halo = Main.hslToRgb(Main.GlobalTimeWrappedHourly * 0.15f % 1f, 0.6f, 0.7f) * 0.45f;
			halo.A = 0;
			for (int i = 0; i < 4; i++) {
				Vector2 off = (MathHelper.PiOver2 * i + Main.GlobalTimeWrappedHourly).ToRotationVector2() * 2f;
				Main.EntitySpriteDraw(tex, pos + off, frame, halo, 0f, frame.Size() / 2f, scale, SpriteEffects.None, 0);
			}
			Main.EntitySpriteDraw(tex, pos, frame, Color.White, 0f, frame.Size() / 2f, scale, SpriteEffects.None, 0);
			return false;
		}
	}
}
