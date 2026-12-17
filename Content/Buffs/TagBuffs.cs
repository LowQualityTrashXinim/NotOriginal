using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NotOriginal.Content.Buffs
{
	/// <summary>Briar Whip tag: minions deal +3 damage to the enemy.</summary>
	public class BriarTag : ModBuff
	{
		public const int TagDamage = 3;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	/// <summary>Erratum tag: minions deal +12 damage to the enemy.</summary>
	public class ErratumTag : ModBuff
	{
		public const int TagDamage = 12;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	/// <summary>Scrivener set tag, applied by minion hits: minions deal +10 damage to the enemy.</summary>
	public class Inscribed : ModBuff
	{
		public const int TagDamage = 10;

		public override void SetStaticDefaults() {
			BuffID.Sets.IsATagBuff[Type] = true;
		}
	}

	/// <summary>Applied by the Echolocation Potion's pulse. The enemy glows so you can see it in the dark.</summary>
	public class Echolocated : ModBuff
	{
		public override void SetStaticDefaults() {
			Main.debuff[Type] = true;
		}
	}

	public class TagAndRevealNPC : GlobalNPC
	{
		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated) {
				return;
			}
			float mult = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			if (npc.HasBuff<BriarTag>()) {
				modifiers.FlatBonusDamage += BriarTag.TagDamage * mult;
			}
			if (npc.HasBuff<ErratumTag>()) {
				modifiers.FlatBonusDamage += ErratumTag.TagDamage * mult;
			}
			if (npc.HasBuff<Inscribed>()) {
				modifiers.FlatBonusDamage += Inscribed.TagDamage * mult;
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (npc.HasBuff<Echolocated>()) {
				// Never darker than a soft cyan, so revealed enemies are visible even in pitch darkness.
				drawColor = new Color(
					System.Math.Max(drawColor.R, (byte)110),
					System.Math.Max(drawColor.G, (byte)200),
					System.Math.Max(drawColor.B, (byte)255),
					drawColor.A);
			}
		}
	}
}
