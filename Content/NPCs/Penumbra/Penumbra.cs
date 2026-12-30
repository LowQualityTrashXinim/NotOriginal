using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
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

namespace NotOriginal.Content.NPCs.Penumbra
{
	/// <summary>
	/// Penumbra, the Eclipse Moth. After the Lunatic Cultist, at night. Alternates between a light half (beams and moth dust)
	/// and a dark half, where the darkness hurts you unless you stand inside one of her two light circles.
	/// </summary>
	[AutoloadBossHead]
	public class Penumbra : W6BossBase
	{
		public const float SafeRadius = 140f;
		private const int HalfLength = 540;

		protected override W6Boss BossId => W6Boss.Penumbra;
		protected override int MaterialType => ModContent.ItemType<PenumbralSilk>();
		protected override int[] Weapons => new[] { ModContent.ItemType<UmbraEdge>(), ModContent.ItemType<CoronaRifle>(), ModContent.ItemType<DuskflareTome>(), ModContent.ItemType<MothlightStaff>() };
		protected override int BagType => ModContent.ItemType<PenumbraBag>();
		protected override int TrophyType => ModContent.ItemType<PenumbraTrophyItem>();
		protected override int HealPotion => ItemID.SuperHealingPotion;
		protected override IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime;
		protected override Color? DialogueColor => new Color(190, 150, 255);

		private bool dark;
		private Vector2 safeA;
		private Vector2 safeB;
		private int halfTimer;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.npcFrameCount[Type] = 4;
		}

		public override void SetDefaults() {
			NPC.width = 120;
			NPC.height = 80;
			BossDefaults(110000, 50, 110, MusicID.LunarBoss, 25);
			NPC.HitSound = SoundID.NPCHit32;
			NPC.DeathSound = SoundID.NPCDeath52;
		}

		// Expert: safe circles are 15% smaller.
		private float Radius => Main.expertMode ? SafeRadius * 0.85f : SafeRadius;

		// Master Mode: halfway through each dark half, one circle (picked from its position, so every client agrees) goes out.
		private bool FirstGoesOut => ((int)safeA.X & 1) == 0;
		private float OutScale => !Main.masterMode || !dark ? 1f : MathHelper.Clamp(1f - (halfTimer - HalfLength / 2f) / 60f, 0f, 1f);
		private float RadiusA => FirstGoesOut ? Radius * OutScale : Radius;
		private float RadiusB => FirstGoesOut ? Radius : Radius * OutScale;

		/// <summary>Her two circles while it is dark: x, y and radius. In her own dimension they count as lights.</summary>
		public Vector3[] Circles => dark ? new[] { new Vector3(safeA, RadiusA), new Vector3(safeB, RadiusB) } : System.Array.Empty<Vector3>();

		public override void SendExtraAI(BinaryWriter writer) {
			writer.Write(dark);
			writer.WriteVector2(safeA);
			writer.WriteVector2(safeB);
			writer.Write(halfTimer);
		}

		public override void ReceiveExtraAI(BinaryReader reader) {
			dark = reader.ReadBoolean();
			safeA = reader.ReadVector2();
			safeB = reader.ReadVector2();
			halfTimer = reader.ReadInt32();
		}

		public override void AI() {
			if (NPC.localAI[0] == 0f) {
				NPC.localAI[0] = 1f;
				Say("Spawn");
			}
			if (!UpdateTarget(out Player player)) {
				return;
			}
			bool phaseTwo = NPC.life < NPC.lifeMax / 2;
			if (phaseTwo && Phase == 0 && IsServer) {
				Phase = 1;
				NPC.netUpdate = true;
				Say("Phase");
			}
			halfTimer++;
			if (IsServer && halfTimer >= HalfLength) {
				halfTimer = 0;
				dark = !dark;
				if (dark) {
					safeA = player.Center + new Vector2(-280f, Main.rand.NextFloat(-60f, 60f));
					safeB = player.Center + new Vector2(280f, Main.rand.NextFloat(-60f, 60f));
				}
				SetState(0);
				NPC.netUpdate = true;
			}
			if (dark && Main.netMode != NetmodeID.Server) {
				Player me = Main.LocalPlayer;
				if (me.active && !me.dead && Vector2.Distance(me.Center, NPC.Center) < 2500f
					&& Vector2.Distance(me.Center, safeA) > RadiusA && Vector2.Distance(me.Center, safeB) > RadiusB && !Common.Dimensions.Totality.Lit(me.Center)) {
					me.AddBuff(ModContent.BuffType<Umbral>(), 2);
				}
			}

			if (dark && Phase >= 1) {
				// Phase 2: the safe circles slowly orbit their midpoint.
				Vector2 mid = (safeA + safeB) / 2f;
				safeA = mid + (safeA - mid).RotatedBy(0.004f);
				safeB = mid + (safeB - mid).RotatedBy(0.004f);
			}
			Timer++;
			if (!dark) {
				HoverTo(player.Center + new Vector2((float)System.Math.Sin(Timer * 0.02f) * 300f, -260f), 10f, 0.05f);
				int step = (int)Timer % 240;
				if (step == 30) {
					int beams = phaseTwo ? 8 : 6;
					float start = Main.rand.NextFloat(MathHelper.TwoPi);
					for (int i = 0; i < beams; i++) {
						Beam(NPC.Center, start + MathHelper.TwoPi * i / beams, 110, HColor.Eclipse, 0.01f, true, 1500f);
					}
				}
				if (phaseTwo && step == 110) {
					// Phase 2: a corona flares out between the beams and the rings.
					ShockRing(NPC.Center, 9f, 1200f, 105, HColor.Eclipse);
				}
				if (step >= 140 && step <= 200 && step % 20 == 0) {
					Ring(NPC.Center, phaseTwo ? 10 : 8, 6f, 100, HColor.Eclipse, step * 0.1f, 1);
				}
			}
			else {
				HoverTo(player.Center + new Vector2(0, -300f), 8f, 0.04f);
				if (Timer % (phaseTwo ? 45 : 60) == 30) {
					Fan(NPC.Center, player.Center, Main.masterMode ? 9 : 7, 1.1f, 9f, 100, HColor.Eclipse);
					SoundEngine.PlaySound(SoundID.Item32, NPC.Center);
				}
			}
			NPC.rotation = NPC.velocity.X * 0.02f;
			Lighting.AddLight(NPC.Center, dark ? 0.2f : 0.7f, dark ? 0.1f : 0.5f, dark ? 0.4f : 0.9f);
		}

		public override void PostDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (!dark) {
				return;
			}
			Color c = new Color(255, 230, 170, 0);
			for (int k = 0; k < 2; k++) {
				Vector2 center = k == 0 ? safeA : safeB;
				float r = k == 0 ? RadiusA : RadiusB;
				if (r < 2f) {
					continue;
				}
				for (int i = 0; i < 48; i++) {
					Vector2 a = center + (MathHelper.TwoPi * i / 48).ToRotationVector2() * r;
					Vector2 b = center + (MathHelper.TwoPi * (i + 1) / 48).ToRotationVector2() * r;
					W5.DrawLine(a, b, c * 0.8f, 3f);
				}
				Lighting.AddLight(center, 0.8f, 0.7f, 0.4f);
			}
		}

		public override void HitEffect(NPC.HitInfo hit) {
			if (Main.netMode != NetmodeID.Server) {
				for (int i = 0; i < (NPC.life <= 0 ? 60 : 3); i++) {
					Dust.NewDust(NPC.position, NPC.width, NPC.height, DustID.PurpleTorch, hit.HitDirection * 2f, -1f, 100, default, 1.2f);
				}
			}
		}
	}

	/// <summary>Penumbra's darkness: you lose life quickly unless you're inside one of her light circles.</summary>
	public class Umbral : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.GetModPlayer<UmbralPlayer>().umbral = true;
			player.blind = true;
		}
	}
}
