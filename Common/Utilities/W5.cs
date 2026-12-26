using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Common.Utilities
{
	public static class W5
	{
		public static NPC ClosestExcept(Vector2 from, float range, int exceptWhoAmI) {
			NPC best = null;
			float bestDist = range;
			foreach (NPC npc in Main.ActiveNPCs) {
				if (npc.whoAmI == exceptWhoAmI || !npc.CanBeChasedBy()) {
					continue;
				}
				float d = Vector2.Distance(from, npc.Center);
				if (d < bestDist) {
					bestDist = d;
					best = npc;
				}
			}
			return best;
		}

		/// <summary>Spawns a circular burst that hits every enemy inside it once. Call only on the owner's client.</summary>
		public static Projectile Burst(IEntitySource source, Vector2 center, float radius, int damage, float knockback, int owner, W5Style style,
			DamageClass damageClass, int excludeNPC = -1) {
			Projectile p = Projectile.NewProjectileDirect(source, center, Vector2.Zero, ModContent.ProjectileType<W5Burst>(), Math.Max(1, damage), knockback,
				owner, radius, (int)style, excludeNPC + 1);
			p.DamageType = damageClass;
			return p;
		}

		/// <summary>Spawns a beam from start to end that hits every enemy on the line once.</summary>
		public static Projectile Beam(IEntitySource source, Vector2 start, Vector2 end, int damage, int owner, W5Style style, DamageClass damageClass, int life = 12) {
			Projectile p = Projectile.NewProjectileDirect(source, start, end - start, ModContent.ProjectileType<W5Beam>(), Math.Max(1, damage), 0f,
				owner, (int)style, life);
			p.DamageType = damageClass;
			return p;
		}

		public static Color ColorOf(W5Style style) => style switch {
			W5Style.Fire => new Color(255, 140, 50),
			W5Style.Ice => new Color(150, 220, 255),
			W5Style.Ink => new Color(90, 60, 140),
			W5Style.Star => new Color(255, 230, 140),
			W5Style.Light => new Color(255, 250, 220),
			W5Style.Void => new Color(120, 60, 200),
			W5Style.Water => new Color(80, 180, 230),
			W5Style.Electric => new Color(140, 230, 255),
			W5Style.Music => new Color(255, 150, 220),
			W5Style.Steel => new Color(210, 215, 230),
			W5Style.Spore => new Color(90, 156, 255),
			W5Style.Lunar => new Color(120, 255, 210),
			W5Style.Bone => new Color(230, 225, 200),
			W5Style.Petal => new Color(255, 140, 200),
			W5Style.Brass => new Color(255, 190, 80),
			W5Style.Leaf => new Color(130, 230, 90),
			W5Style.Wind => new Color(110, 240, 190),
			W5Style.Stone => new Color(240, 190, 70),
			W5Style.Volt => new Color(190, 120, 255),
			_ => new Color(230, 200, 130),
		};

		public static int DustOf(W5Style style) => style switch {
			W5Style.Fire => DustID.Torch,
			W5Style.Ice => DustID.IceTorch,
			W5Style.Ink => DustID.Shadowflame,
			W5Style.Star => DustID.YellowStarDust,
			W5Style.Light => DustID.GoldFlame,
			W5Style.Void => DustID.PurpleTorch,
			W5Style.Water => DustID.DungeonWater,
			W5Style.Electric => DustID.Electric,
			W5Style.Music => DustID.PinkTorch,
			W5Style.Steel => DustID.Silver,
			W5Style.Spore => DustID.GlowingMushroom,
			W5Style.Lunar => DustID.Vortex,
			W5Style.Bone => DustID.Bone,
			W5Style.Petal => DustID.PinkFairy,
			W5Style.Brass => DustID.Copper,
			W5Style.Leaf => DustID.JungleGrass,
			W5Style.Wind => DustID.GreenFairy,
			W5Style.Stone => DustID.GoldCoin,
			W5Style.Volt => DustID.WitherLightning,
			_ => DustID.Sand,
		};

		/// <summary>Applies the debuff that goes with a style, if any.</summary>
		public static void ApplyStyleDebuff(NPC target, W5Style style) {
			switch (style) {
				case W5Style.Fire:
					target.AddBuff(BuffID.OnFire, 180);
					break;
				case W5Style.Ice:
					target.AddBuff(ModContent.BuffType<Chilled>(), 120);
					break;
				case W5Style.Ink:
					target.AddBuff(ModContent.BuffType<Inked>(), 120);
					break;
				case W5Style.Lunar:
					target.AddBuff(BuffID.Daybreak, 120);
					break;
			}
		}

		public static void DrawLine(Vector2 start, Vector2 end, Color color, float width) {
			Texture2D pixel = TextureAssets.MagicPixel.Value;
			Vector2 diff = end - start;
			Main.EntitySpriteDraw(pixel, start - Main.screenPosition, new Rectangle(0, 0, 1, 1), color, diff.ToRotation(), new Vector2(0f, 0.5f),
				new Vector2(diff.Length(), width), SpriteEffects.None, 0);
		}

		public static bool CircleHitsRect(Vector2 center, float radius, Rectangle rect) {
			float cx = MathHelper.Clamp(center.X, rect.Left, rect.Right);
			float cy = MathHelper.Clamp(center.Y, rect.Top, rect.Bottom);
			return Vector2.DistanceSquared(center, new Vector2(cx, cy)) <= radius * radius;
		}
	}
}
