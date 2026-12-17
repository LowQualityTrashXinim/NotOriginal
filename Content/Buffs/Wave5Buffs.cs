using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Content.Projectiles.Friendly;

namespace NotOriginal.Content.Buffs
{
	// ------------------------------------------------------------------ enemy debuffs
	/// <summary>Inkwell puddles: non-boss enemies are slowed.</summary>
	public class Inked : NPCDebuff { }

	/// <summary>Hunter's Snare: non-boss enemies are held in place.</summary>
	public class Snared : NPCDebuff { }

	/// <summary>Bubble Prison: non-boss enemies float helplessly upward.</summary>
	public class Bubbled : NPCDebuff { }

	/// <summary>Meteor Anklet: non-boss enemies are driven into the ground.</summary>
	public class Slammed : NPCDebuff { }

	// ------------------------------------------------------------------ whip tags
	public abstract class W5Tag : ModBuff
	{
		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	/// <summary>Mycelial Lash: +4 minion damage; minion hits shed spores.</summary>
	public class MycelialTag : W5Tag
	{
		public const int TagDamage = 4;
		public const int SporeDamage = 12;
	}

	/// <summary>Chorus Lash: +8 minion damage; minion hits also strike a second enemy for half.</summary>
	public class ChorusTag : W5Tag
	{
		public const int TagDamage = 8;
	}

	/// <summary>Fortissimo: +18 minion damage; every 8th minion hit sets off a crescendo.</summary>
	public class FortissimoTag : W5Tag
	{
		public const int TagDamage = 18;
		public const int CrescendoDamage = 160;
	}

	// ------------------------------------------------------------------ minion buffs
	public class OwletBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<OwletMinion>();
	}

	public class EmberBatBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<EmberBat>();
	}

	public class JellyfishBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<JellyfishMinion>();
	}

	public class PaperCraneBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<PaperCrane>();
	}

	public class StarlingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<StarlingMinion>();
	}

	public class TwinMirrorBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MirrorHalf>();
	}

	public class ProgenitorBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ProgenitorMinion>();
	}

	// ------------------------------------------------------------------ potion buffs
	public abstract class W5PotionBuff : ModBuff
	{
		public override void Update(Player player, ref int buffIndex) {
			Apply(player.GetModPlayer<Wave5Player>());
		}

		protected abstract void Apply(Wave5Player p);
	}

	public class BreadcrumbBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.breadcrumb = true;
	}

	public class ShroudBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.shroud = true;
	}

	public class OverkillBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.overkill = true;
	}

	public class RippleBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.ripple = true;
	}

	public class RewindBuff : W5PotionBuff
	{
		protected override void Apply(Wave5Player p) => p.rewind = true;
	}

	public class RewindCooldown : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}
	}

	/// <summary>Frozen Tear: frozen solid. You can't move, but nothing can hurt you.</summary>
	public class Encased : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
			Main.buffNoSave[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) {
			player.frozen = true;
			player.velocity = Vector2.Zero;
			player.GetModPlayer<Wave5Player>().encased = true;
		}
	}

	// ------------------------------------------------------------------ NPC-side effects
	/// <summary>Wave 5 NPC-side effects: movement debuffs, whip tags and a few per-enemy counters.</summary>
	public class Wave5NPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		/// <summary>Tinder Box: this enemy has already been lit by the local player.</summary>
		public bool tinderedByMe;
		/// <summary>Fortissimo notes (counted on the attacking player's client).</summary>
		public int notes;
		/// <summary>Bubble Prison: damage of the pop when the bubble ends (set on the caster's client only).</summary>
		public int bubblePopDamage;
		private bool wasBubbled;
		private int tagCooldown;

		private static bool Movable(NPC npc) => !npc.boss && npc.knockBackResist > 0f && !NPCID.Sets.ShouldBeCountedAsBoss[npc.type];

		public override void PostAI(NPC npc) {
			if (tagCooldown > 0) {
				tagCooldown--;
			}
			bool bubbled = npc.HasBuff<Bubbled>();
			if (wasBubbled && !bubbled && bubblePopDamage > 0) {
				W5.Burst(npc.GetSource_FromThis(), npc.Center, 70f, bubblePopDamage, 2f, Main.myPlayer, W5Style.Water, DamageClass.Magic);
				bubblePopDamage = 0;
			}
			wasBubbled = bubbled;
			if (!Movable(npc)) {
				return;
			}
			if (npc.HasBuff<Snared>()) {
				npc.velocity = Vector2.Zero;
			}
			else if (npc.HasBuff<Bubbled>()) {
				npc.velocity = new Vector2(npc.velocity.X * 0.8f, -1.4f);
			}
			else if (npc.HasBuff<Slammed>()) {
				npc.velocity.Y = System.Math.Max(npc.velocity.Y, 14f);
			}
			if (npc.HasBuff<Inked>()) {
				npc.position -= npc.velocity * 0.4f;
			}
		}

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated) {
				return;
			}
			float mult = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (npc.HasBuff<MycelialTag>()) {
				modifiers.FlatBonusDamage += MycelialTag.TagDamage * mult;
			}
			if (npc.HasBuff<ChorusTag>()) {
				modifiers.FlatBonusDamage += ChorusTag.TagDamage * mult;
			}
			if (npc.HasBuff<FortissimoTag>()) {
				modifiers.FlatBonusDamage += FortissimoTag.TagDamage * mult;
			}
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			if (!projectile.IsMinionOrSentryRelated || projectile.npcProj || projectile.owner != Main.myPlayer) {
				return;
			}
			var src = projectile.GetSource_FromThis();
			if (npc.HasBuff<MycelialTag>() && tagCooldown <= 0) {
				tagCooldown = 30;
				for (int i = 0; i < 2; i++) {
					NPC other = W5.ClosestExcept(npc.Center, 500f, npc.whoAmI);
					Vector2 dir = other != null ? (other.Center - npc.Center).SafeNormalize(Vector2.UnitY) : Main.rand.NextVector2Unit();
					Projectile p = Projectile.NewProjectileDirect(src, npc.Center, dir.RotatedByRandom(0.4f) * 9f, ModContent.ProjectileType<FriendlySpore>(),
						MycelialTag.SporeDamage, 0f, projectile.owner);
					p.DamageType = DamageClass.Summon;
				}
			}
			if (npc.HasBuff<ChorusTag>()) {
				NPC other = W5.ClosestExcept(npc.Center, 400f, npc.whoAmI);
				if (other != null) {
					Projectile p = Projectile.NewProjectileDirect(src, other.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
						System.Math.Max(1, hit.Damage / 2), 0f, projectile.owner, other.whoAmI);
					p.DamageType = DamageClass.Summon;
				}
			}
			if (npc.HasBuff<FortissimoTag>() && ++notes >= 8) {
				notes = 0;
				W5.Burst(src, npc.Center, 120f, FortissimoTag.CrescendoDamage, 4f, projectile.owner, W5Style.Music, DamageClass.Summon);
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (npc.HasBuff<Inked>()) {
				drawColor = Color.Lerp(drawColor, new Color(60, 40, 90), 0.45f);
			}
			if (npc.HasBuff<Snared>() && Main.rand.NextBool(6)) {
				Dust.NewDustDirect(npc.BottomLeft - new Vector2(0, 6), npc.width, 6, DustID.WoodFurniture, 0, -1f).noGravity = true;
			}
			if (npc.HasBuff<FortissimoTag>() && notes > 0 && Main.rand.NextBool(12 - notes)) {
				Dust.NewDustPerfect(npc.Top + new Vector2(Main.rand.NextFloat(-10, 10), -4), DustID.PinkTorch, new Vector2(0, -1.5f), 100, default, 1f).noGravity = true;
			}
		}

		public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor) {
			if (!npc.HasBuff<Bubbled>() || !Movable(npc)) {
				return;
			}
			Texture2D tex = ModContent.Request<Texture2D>("NotOriginal/Content/Projectiles/Friendly/PrisonBubble").Value;
			float size = System.Math.Max(npc.width, npc.height) * 1.5f + 16f;
			float scale = size / tex.Width;
			spriteBatch.Draw(tex, npc.Center - screenPos, null, Color.White * 0.6f, 0f, tex.Size() / 2f, scale, SpriteEffects.None, 0f);
		}
	}
}
