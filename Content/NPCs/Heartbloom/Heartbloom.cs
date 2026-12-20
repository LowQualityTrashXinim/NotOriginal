using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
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

namespace NotOriginal.Content.NPCs.Heartbloom
{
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
			bool shielded = Shielded;
			Regrow(shielded);
			if (late && !shielded) {
				FullBloom(player);
			}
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

		// Expert: once the pods are gone after the 66% wave, they grow back 10s later, once (twice in Master Mode).
		private void Regrow(bool shielded) {
			if (!Main.expertMode || Phase < 1 || shielded) {
				NPC.localAI[1] = 0f;
				return;
			}
			int max = Main.masterMode ? 2 : 1;
			if (NPC.localAI[2] < max && ++NPC.localAI[1] >= 600f) {
				NPC.localAI[1] = 0f;
				NPC.localAI[2]++;
				SpawnPods();
			}
		}

		// Full Bloom: below 33% with no pods left, her heartbeat sends a shockwave every 1.5s, down to every 0.75s
		// near death, and roots burst up under the player every 0.67s.
		private void FullBloom(Player player) {
			NPC.localAI[3]++;
			float hp = NPC.life / (NPC.lifeMax * 0.33f);
			int beat = (int)MathHelper.Lerp(45f, 90f, MathHelper.Clamp(hp, 0f, 1f));
			if (NPC.localAI[3] % beat == 0) {
				ShockRing(NPC.Center, 8f, 1100f, 70, HColor.Petal);
				SoundEngine.PlaySound(SoundID.Item62 with { Pitch = -0.5f, Volume = 0.7f }, NPC.Center);
			}
			if (NPC.localAI[3] % (Main.masterMode ? 30 : 40) == 0) {
				Zone(player.Bottom + new Vector2(player.velocity.X * 20f, 0f), 56f, 40, 70, HColor.Leaf);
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
}
