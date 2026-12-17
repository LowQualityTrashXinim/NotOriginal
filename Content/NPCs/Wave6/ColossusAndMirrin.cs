using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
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

namespace NotOriginal.Content.NPCs.Wave6
{
	/// <summary>Shared ground movement for walking bosses: walk, jump when blocked, and fly back if stuck or left far behind.</summary>
	public abstract class W6GroundBoss : W6BossBase
	{
		protected bool Grounded => NPC.velocity.Y == 0f && !NPC.noTileCollide;
		protected bool flying;

		/// <summary>Returns true while the boss is flying back toward the player (skip attacks that tick).</summary>
		protected bool HandleStuck(Player player) {
			float dist = Vector2.Distance(player.Center, NPC.Center);
			if (!flying && (dist > 1100f || (NPC.position.Y > player.position.Y + 600f))) {
				flying = true;
			}
			if (flying) {
				NPC.noTileCollide = true;
				NPC.noGravity = true;
				HoverTo(player.Center + new Vector2(0, -120f), 14f, 0.1f);
				if (dist < 360f && !Collision.SolidCollision(NPC.position, NPC.width, NPC.height)) {
					flying = false;
					NPC.noTileCollide = false;
					NPC.noGravity = false;
				}
				return true;
			}
			NPC.noTileCollide = false;
			NPC.noGravity = false;
			return false;
		}

		protected void Walk(Player player, float speed) {
			int dir = player.Center.X < NPC.Center.X ? -1 : 1;
			NPC.velocity.X = MathHelper.Lerp(NPC.velocity.X, dir * speed, 0.1f);
			if (Grounded && (NPC.collideX || player.Bottom.Y < NPC.Top.Y - 40f) && Main.rand.NextBool(8)) {
				NPC.velocity.Y = -8.5f;
			}
		}

		/// <summary>Launches the boss so that it lands near <paramref name="target"/> after about <paramref name="ticks"/> ticks.</summary>
		protected void LeapTo(Vector2 target, float ticks) {
			Vector2 d = target - NPC.Bottom;
			float gravity = 0.3f; // vanilla NPC gravity
			NPC.velocity = new Vector2(d.X / ticks, MathHelper.Clamp(d.Y / ticks - 0.5f * gravity * ticks, -16f, -6f));
		}
	}

	/// <summary>Verdant Colossus: a walking mountain of moss and bark in the Jungle, after Skeletron.</summary>
	[AutoloadBossHead]
	public class VerdantColossus : W6GroundBoss
	{
		private enum Attack { Walk, VineWhip, SeedMortar, Leap }

		protected override W6Boss BossId => W6Boss.Colossus;
		protected override int MaterialType => ModContent.ItemType<Thornhide>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Mossmaul>(), ModContent.ItemType<Thornspitter>(), ModContent.ItemType<WildgrowthTome>(), ModContent.ItemType<MosslingStaff>() };
		protected override int BagType => ModContent.ItemType<ColossusBag>();
		protected override int TrophyType => ModContent.ItemType<ColossusTrophyItem>();
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Jungle;

		private Attack Current => (Attack)(int)StateRaw;
		private bool PhaseTwo => Phase >= 1;
		private bool airborneStomp;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 96;
			NPC.height = 110;
			BossDefaults(8500, 16, 34, MusicID.Boss5, 4);
			NPC.noGravity = false;
			NPC.noTileCollide = false;
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		private void Next() {
			if (!IsServer) {
				return; // the server picks the next attack and syncs it
			}
			airborneStomp = false;
			Attack next = Current switch {
				Attack.Walk => NPC.localAI[1] % 2 == 0 ? Attack.VineWhip : Attack.SeedMortar,
				Attack.SeedMortar => PhaseTwo ? Attack.Leap : Attack.Walk,
				_ => Attack.Walk,
			};
			if (Current == Attack.Walk) {
				NPC.localAI[1]++;
			}
			SetState((int)next);
		}

		private void Stomp() {
			SoundEngine.PlaySound(SoundID.Item14, NPC.Bottom);
			float speed = PhaseTwo ? 10f : 7f;
			GroundWave(NPC.Bottom + new Vector2(-40, -20), -speed, 24, HColor.Leaf);
			GroundWave(NPC.Bottom + new Vector2(40, -20), speed, 24, HColor.Leaf);
			if (Main.netMode != NetmodeID.Server) {
				Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(NPC.Center, Vector2.UnitY, 6f, 6f, 18, 1200f));
			}
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				NPC.noTileCollide = true;
				NPC.noGravity = true;
				return;
			}
			if (Phase == 0 && NPC.life < NPC.lifeMax / 2 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
				SoundEngine.PlaySound(SoundID.Roar, NPC.Center);
			}
			if (HandleStuck(player)) {
				return;
			}
			Timer++;
			switch (Current) {
				case Attack.Walk:
					if (Timer < 100) {
						Walk(player, PhaseTwo ? 4f : 3f);
					}
					else if (!airborneStomp && Grounded) {
						NPC.velocity = new Vector2(NPC.velocity.X * 0.5f, -9f);
						airborneStomp = true;
					}
					else if (airborneStomp && Grounded && Timer > 110) {
						Stomp();
						Next();
					}
					break;

				case Attack.VineWhip:
					NPC.velocity.X *= 0.85f;
					if (Timer == 20) {
						float baseAngle = (player.Center - NPC.Top).ToRotation();
						int count = PhaseTwo ? 5 : 3;
						for (int i = 0; i < count; i++) {
							Beam(NPC.Top + new Vector2(0, 20), baseAngle + (i - (count - 1) / 2f) * 0.3f, 28, HColor.Leaf, 0f, false, 760f);
						}
					}
					if (Timer > 20 + HBeam.Warning + HBeam.Active + 20) {
						Next();
					}
					break;

				case Attack.SeedMortar: {
					NPC.velocity.X *= 0.85f;
					int count = PhaseTwo ? 8 : 5;
					if (Timer % 12 == 0 && Timer <= 12 * count) {
						Vector2 target = player.Center + new Vector2(Main.rand.NextFloat(-200f, 200f), 0);
						float t = 50f;
						Vector2 d = target - NPC.Top;
						Shoot(NPC.Top, new Vector2(d.X / t, d.Y / t - 0.5f * 0.2f * t), ModContent.ProjectileType<HOrb>(), 20, HColor.Leaf, 3);
						SoundEngine.PlaySound(SoundID.Item61, NPC.Top);
					}
					if (Timer > 12 * count + 50) {
						Next();
					}
					break;
				}

				case Attack.Leap:
					if (Timer == 15 && Grounded) {
						LeapTo(player.Bottom, 50f);
						airborneStomp = true;
					}
					else if (airborneStomp && Grounded && Timer > 25) {
						Stomp();
						ShockRing(NPC.Bottom, 7f, 400f, 22, HColor.Leaf);
						Next();
					}
					else if (Timer > 160) {
						Next();
					}
					break;
			}
			NPC.spriteDirection = NPC.direction = player.Center.X < NPC.Center.X ? -1 : 1;
		}

		public override void FindFrame(int frameHeight) {
			if (System.Math.Abs(NPC.velocity.X) > 0.5f && NPC.velocity.Y == 0f) {
				base.FindFrame(frameHeight);
			}
			else {
				NPC.frame.Y = 0;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode == NetmodeID.Server) {
				return;
			}
			for (int i = 0; i < (NPC.life <= 0 ? 60 : 4); i++) {
				Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 2 == 0 ? DustID.JungleGrass : DustID.WoodFurniture, hit.HitDirection * 2f, -1f);
			}
		}
	}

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

namespace NotOriginal.Content.Items.Consumables
{
	public class MossyEffigy : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.VerdantColossus>();
		protected override bool ValidSpot(Player player) => NPC.downedBoss3 && player.ZoneJungle;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Orange;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.JungleSpores, 10).AddIngredient(ItemID.Stinger, 5).AddIngredient(ItemID.RichMahogany, 20).AddTile(TileID.Anvils).Register();
		}
	}

	public class ColossusBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.VerdantColossus>();
		protected override int MaterialType => ModContent.ItemType<Materials.Thornhide>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.Mossmaul>(), ModContent.ItemType<Weapons.Ranged.Thornspitter>(),
			ModContent.ItemType<Weapons.Magic.WildgrowthTome>(), ModContent.ItemType<Weapons.Summon.MosslingStaff>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.ColossusBark>();
	}

	public class DuelistsGauntlet : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.SerMirrin>();
		protected override bool ValidSpot(Player player) => Main.hardMode && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.LightRed;
		}

		public override void AddRecipes() {
			CreateRecipe().AddRecipeGroup(RecipeGroupID.IronBar, 10).AddIngredient(ItemID.SoulofLight, 4).AddIngredient(ItemID.SoulofNight, 4)
				.AddIngredient<Materials.EchoCrystal>(2).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class MirrinBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.SerMirrin>();
		protected override int MaterialType => ModContent.ItemType<Materials.ValorShard>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.Riposte>(), ModContent.ItemType<Weapons.Ranged.DuelistsLongbow>(),
			ModContent.ItemType<Weapons.Magic.FeintTome>(), ModContent.ItemType<Weapons.Summon.SquiresBanner>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.RiposteCharm>();
	}
}

namespace NotOriginal.Content.Tiles
{
	public class ColossusTrophy : TrophyTile { }

	public class MirrinTrophy : TrophyTile { }
}

namespace NotOriginal.Content.Items.Placeable
{
	public class ColossusTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.ColossusTrophy>();
	}

	public class MirrinTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.MirrinTrophy>();
	}
}
