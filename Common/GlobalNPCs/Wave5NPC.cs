using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Weapons.Magic;
using NotOriginal.Content.Items.Weapons.Melee;
using NotOriginal.Content.Items.Weapons.Summon;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.GlobalNPCs
{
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
			Texture2D tex = ModContent.Request<Texture2D>("NotOriginal/Content/Items/Weapons/Magic/PrisonBubble").Value;
			float size = System.Math.Max(npc.width, npc.height) * 1.5f + 16f;
			float scale = size / tex.Width;
			spriteBatch.Draw(tex, npc.Center - screenPos, null, Color.White * 0.6f, 0f, tex.Size() / 2f, scale, SpriteEffects.None, 0f);
		}
	}
}
