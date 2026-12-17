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

namespace NotOriginal.Content.NPCs.Wave6
{
	/// <summary>Drops only when the other half of a boss pair is gone.</summary>
	public class LastOfPairCondition : IItemDropRuleCondition
	{
		private readonly int other;

		public LastOfPairCondition(int other) {
			this.other = other;
		}

		public bool CanDrop(DropAttemptInfo info) => !NPC.AnyNPCs(other);
		public bool CanShowItemDropInUI() => true;
		public string GetConditionDescription() => null;
	}

	/// <summary>Tick and Tock share this: loot and the defeated flag come from whichever dies last, and the survivor overwinds.</summary>
	public abstract class ClockworkBase : W6BossBase
	{
		protected abstract int PartnerType { get; }
		protected override W6Boss BossId => W6Boss.Clockwork;
		protected override int MaterialType => ModContent.ItemType<CogAlloy>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Gearsaw>(), ModContent.ItemType<Escapement>(), ModContent.ItemType<ChronoSpark>(), ModContent.ItemType<ClockworkSentryRod>() };
		protected override int BagType => ModContent.ItemType<ClockworkBag>();
		protected override int TrophyType => ModContent.ItemType<ClockworkTrophyItem>();
		protected override int HealPotion => ItemID.GreaterHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime;

		protected bool Overwound => !NPC.AnyNPCs(PartnerType);
		/// <summary>Ticks per beat. Both halves fire on the same game-clock beat.</summary>
		protected int Beat => Overwound ? 30 : 60;
		protected bool OnBeat => Main.GameUpdateCount % Beat == 0;

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			LastOfPairCondition last = new LastOfPairCondition(PartnerType);
			npcLoot.Add(ItemDropRule.ByCondition(last, TrophyType, 10));
			npcLoot.Add(ItemDropRule.BossBagByCondition(last, BagType));
			LeadingConditionRule rule = new LeadingConditionRule(last);
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(MaterialType, 1, MaterialMin, MaterialMax));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, Weapons));
			rule.OnSuccess(notExpert);
			npcLoot.Add(rule);
		}

		public override void OnKill() {
			if (!NPC.AnyNPCs(PartnerType)) {
				Wave6Downed.Mark(BossId);
			}
		}

		public override void BossLoot(ref int potionType) {
			potionType = HealPotion;
		}
	}

	/// <summary>Tick: the fast half. Dashes, then circles you and fires on the beat.</summary>
	[AutoloadBossHead]
	public class ClockworkTick : ClockworkBase
	{
		protected override int PartnerType => ModContent.NPCType<ClockworkTock>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 44;
			NPC.height = 44;
			BossDefaults(22000, 30, 55, MusicID.Boss3, 10);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				if (IsServer && !NPC.AnyNPCs(PartnerType)) {
					NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y - 200, PartnerType, 0, 0, 0, 0, 0, NPC.target);
				}
			}
			if (!UpdateTarget(out Player player)) {
				return;
			}
			Timer++;
			if (StateRaw == 0) {
				// Three dashes.
				int windup = Overwound ? 16 : 24;
				int cycle = windup + 28;
				int phase = (int)Timer % cycle;
				if (phase < windup) {
					HoverTo(player.Center + (NPC.Center - player.Center).SafeNormalize(Vector2.UnitX) * 320f, 12f, 0.12f);
				}
				else if (phase == windup) {
					NPC.velocity = (player.Center - NPC.Center).SafeNormalize(Vector2.UnitX) * 17f;
					SoundEngine.PlaySound(SoundID.Item23 with { Pitch = 0.4f }, NPC.Center);
				}
				if (Timer >= cycle * 3) {
					SetState(1);
				}
			}
			else {
				// Circle and fire on the beat.
				float angle = Timer * 0.03f;
				HoverTo(player.Center + angle.ToRotationVector2() * 320f, 16f, 0.15f);
				if (OnBeat) {
					Fan(NPC.Center, player.Center, Overwound ? 5 : 3, 0.5f, 10f, 46, HColor.Brass);
					SoundEngine.PlaySound(SoundID.Item17 with { Pitch = 0.6f }, NPC.Center);
				}
				if (Timer > 240) {
					SetState(0);
				}
			}
			NPC.rotation += 0.2f + NPC.velocity.Length() * 0.02f;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 30 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Copper, hit.HitDirection * 2f, -1f);
				}
			}
		}
	}

	/// <summary>Tock: the slow half. Hangs above you and sends out a shockwave every beat, with sweeping hands every third.</summary>
	[AutoloadBossHead]
	public class ClockworkTock : ClockworkBase
	{
		protected override int PartnerType => ModContent.NPCType<ClockworkTick>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 84;
			NPC.height = 84;
			BossDefaults(22000, 34, 55, MusicID.Boss3, 10);
			NPC.HitSound = SoundID.NPCHit4;
			NPC.DeathSound = SoundID.NPCDeath14;
		}

		public override void AI() {
			if (!UpdateTarget(out Player player)) {
				return;
			}
			HoverTo(player.Center + new Vector2((float)System.Math.Sin(Main.GameUpdateCount * 0.01f) * 160f, -280f), 6f, 0.04f);
			if (OnBeat) {
				Counter++;
				ShockRing(NPC.Center, 6f, 900f, 45, HColor.Brass);
				SoundEngine.PlaySound(SoundID.Item35 with { Pitch = -0.6f }, NPC.Center);
				if (Counter % 3 == 0) {
					float a = (player.Center - NPC.Center).ToRotation();
					Beam(NPC.Center, a - 0.8f, 50, HColor.Brass, 0.012f, true, 1200f);
					Beam(NPC.Center, a + 0.8f, 50, HColor.Brass, -0.012f, true, 1200f);
				}
				if (Overwound) {
					Ring(NPC.Center, 8, 6f, 44, HColor.Brass, Counter * 0.3f);
				}
			}
			NPC.rotation = 0f;
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 40 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.Copper, hit.HitDirection * 2f, -1f);
				}
			}
		}
	}

	/// <summary>
	/// Heartbloom: a giant flower heart in the Underground Jungle, after Plantera. Pollen pods orbit it; while any pod lives,
	/// the heart takes only 10% damage. New pods grow at 66% and 33% life.
	/// </summary>
	[AutoloadBossHead]
	public class Heartbloom : W6BossBase
	{
		private enum Attack { ThornLash, PollenBurst, RootSpikes }

		protected override W6Boss BossId => W6Boss.Heartbloom;
		protected override int MaterialType => ModContent.ItemType<BloomCore>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Petalstorm>(), ModContent.ItemType<PollenCannon>(), ModContent.ItemType<BloomheartStaff>(), ModContent.ItemType<PodStaff>() };
		protected override int BagType => ModContent.ItemType<HeartbloomBag>();
		protected override int TrophyType => ModContent.ItemType<HeartbloomTrophyItem>();
		protected override int HealPotion => ItemID.GreaterHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.UndergroundJungle;

		private Attack Current => (Attack)(int)StateRaw;

		public bool Shielded {
			get {
				foreach (NPC n in Main.ActiveNPCs) {
					if (n.type == ModContent.NPCType<PollenPod>() && (int)n.ai[0] == NPC.whoAmI) {
						return true;
					}
				}
				return false;
			}
		}

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 110;
			NPC.height = 110;
			BossDefaults(52000, 34, 80, MusicID.Plantera, 15);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
		}

		private void SpawnPods() {
			if (!IsServer) {
				return;
			}
			for (int i = 0; i < 4; i++) {
				NPC.NewNPC(NPC.GetSource_FromAI(), (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<PollenPod>(), 0, NPC.whoAmI, i);
			}
			SoundEngine.PlaySound(SoundID.Item76, NPC.Center);
		}

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				SpawnPods();
			}
			if (!UpdateTarget(out Player player)) {
				return;
			}
			// Phase counts pod waves already grown: 0 at start, 1 at 66%, 2 at 33%.
			if (IsServer && ((Phase == 0 && NPC.life < NPC.lifeMax * 0.66f) || (Phase == 1 && NPC.life < NPC.lifeMax * 0.33f))) {
				Phase++;
				NPC.netUpdate = true;
				SpawnPods();
			}
			HoverTo(player.Center + new Vector2(0, -160f), 3f, 0.03f);
			Timer++;
			bool late = Phase >= 2;
			switch (Current) {
				case Attack.ThornLash:
					if (Timer == 20) {
						int beams = late ? 6 : 4;
						float start = Main.rand.NextFloat(MathHelper.TwoPi);
						for (int i = 0; i < beams; i++) {
							Beam(NPC.Center, start + MathHelper.TwoPi * i / beams, 70, HColor.Leaf, i % 2 == 0 ? 0.012f : -0.012f, true, 1100f);
						}
					}
					if (Timer > 20 + HBeam.Warning + HBeam.Active + 30) {
						SetState((int)Attack.PollenBurst);
					}
					break;

				case Attack.PollenBurst:
					if (Timer == 20 || Timer == 50 || Timer == 80) {
						Ring(NPC.Center, 16, 6f + Timer / 40f, 64, HColor.Petal, Timer * 0.02f);
						SoundEngine.PlaySound(SoundID.Item17, NPC.Center);
					}
					if (Timer > 120) {
						SetState((int)Attack.RootSpikes);
					}
					break;

				case Attack.RootSpikes:
					if (Timer == 15) {
						int count = late ? 8 : 6;
						for (int i = 0; i < count; i++) {
							Vector2 spot = new Vector2(player.Center.X + (i - (count - 1) / 2f) * 110f, player.Center.Y + 10f);
							Zone(spot, 60f, 45 + i * 6, 70, HColor.Leaf);
						}
					}
					if (Timer > 120) {
						SetState((int)Attack.ThornLash);
					}
					break;
			}
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, 0.6f, 0.3f, 0.45f);
			if (Main.netMode != NetmodeID.Server && Shielded && Main.rand.NextBool(3)) {
				Vector2 off = Main.rand.NextVector2CircularEdge(80f, 80f);
				Dust.NewDustPerfect(NPC.Center + off, DustID.PinkFairy, Vector2.Zero, 100, default, 1f).noGravity = true;
			}
		}

		public override void ModifyIncomingHit(ref NPC.HitModifiers modifiers) {
			if (Shielded) {
				modifiers.FinalDamage *= 0.1f;
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, i % 2 == 0 ? DustID.PinkFairy : DustID.JungleGrass, hit.HitDirection * 2f, -1f);
				}
			}
		}
	}

	/// <summary>A pollen pod that orbits the Heartbloom (ai[0] = heart, ai[1] = slot) and spits petals.</summary>
	public class PollenPod : ModNPC
	{
		public override void SetStaticDefaults() {
			Main.npcFrameCount[Type] = 2;
			NPCID.Sets.NPCBestiaryDrawModifiers value = new NPCID.Sets.NPCBestiaryDrawModifiers { Hide = true };
			NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, value);
		}

		public override void SetDefaults() {
			NPC.width = 34;
			NPC.height = 34;
			NPC.lifeMax = 2500;
			NPC.defense = 20;
			NPC.damage = 60;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			NPC.aiStyle = -1;
		}

		public override void AI() {
			int heart = (int)NPC.ai[0];
			if (heart < 0 || heart >= Main.maxNPCs || !Main.npc[heart].active || Main.npc[heart].type != ModContent.NPCType<Heartbloom>()) {
				NPC.active = false;
				return;
			}
			NPC parent = Main.npc[heart];
			float angle = Main.GameUpdateCount * 0.02f + NPC.ai[1] * MathHelper.PiOver2;
			NPC.Center = parent.Center + angle.ToRotationVector2() * 150f;
			NPC.velocity = Vector2.Zero;
			NPC.ai[2]++;
			if (NPC.ai[2] % 100 == NPC.ai[1] * 20 && Main.netMode != NetmodeID.MultiplayerClient) {
				Player target = Main.player[parent.target];
				Vector2 v = (target.Center - NPC.Center).SafeNormalize(Vector2.UnitY) * 7f;
				Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, v, ModContent.ProjectileType<HOrb>(), 30, 0f, Main.myPlayer, HColor.Petal);
			}
		}

		public override void FindFrame(int frameHeight) {
			NPC.frame.Y = (int)(Main.GameUpdateCount / 10 % 2) * frameHeight;
		}

		public override bool CheckActive() => false;

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server && NPC.life <= 0) {
				for (int i = 0; i < 25; i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PinkFairy, 0, 0, 100, default, 1.3f);
				}
			}
		}
	}
}

namespace NotOriginal.Content.Items.Consumables
{
	public class WindingKey : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.ClockworkTick>();
		protected override bool ValidSpot(Player player) => (NPC.downedMechBoss1 || NPC.downedMechBoss2 || NPC.downedMechBoss3) && !Main.dayTime;

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Pink;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 6).AddIngredient(ItemID.Cog, 15).AddIngredient(ItemID.Wire, 20).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class ClockworkBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.ClockworkTock>();
		protected override int MaterialType => ModContent.ItemType<Materials.CogAlloy>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.Gearsaw>(), ModContent.ItemType<Weapons.Ranged.Escapement>(),
			ModContent.ItemType<Weapons.Magic.ChronoSpark>(), ModContent.ItemType<Weapons.Summon.ClockworkSentryRod>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.Mainspring>();
	}

	public class WitheredBloom : BossSummonItem
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Heartbloom>();
		protected override bool ValidSpot(Player player) => NPC.downedPlantBoss && player.ZoneJungle && (player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight);

		public override void SetDefaults() {
			base.SetDefaults();
			Item.rare = ItemRarityID.Lime;
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.ChlorophyteBar, 6).AddIngredient(ItemID.JungleRose).AddIngredient(ItemID.LifeFruit).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class HeartbloomBag : NPCs.W6Bag
	{
		protected override int BossType => ModContent.NPCType<NPCs.Wave6.Heartbloom>();
		protected override int MaterialType => ModContent.ItemType<Materials.BloomCore>();
		protected override int[] Weapons => new[] { ModContent.ItemType<Weapons.Melee.Petalstorm>(), ModContent.ItemType<Weapons.Ranged.PollenCannon>(),
			ModContent.ItemType<Weapons.Magic.BloomheartStaff>(), ModContent.ItemType<Weapons.Summon.PodStaff>() };
		protected override int ExpertItem => ModContent.ItemType<Accessories.BloomSeed>();
	}
}

namespace NotOriginal.Content.Tiles
{
	public class ClockworkTrophy : TrophyTile { }

	public class HeartbloomTrophy : TrophyTile { }
}

namespace NotOriginal.Content.Items.Placeable
{
	public class ClockworkTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.ClockworkTrophy>();
	}

	public class HeartbloomTrophyItem : NPCs.W6TrophyItem
	{
		protected override int TileType => ModContent.TileType<Tiles.HeartbloomTrophy>();
	}
}
