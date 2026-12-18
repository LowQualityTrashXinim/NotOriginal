using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Content.Buffs;

namespace NotOriginal.Content.Projectiles.Friendly
{
	/// <summary>
	/// Shared whip projectile. Sprite layout (facing down, 10 px wide like ExampleMod):
	/// handle 0-26, segments 26-42 / 42-58 / 58-74, tip 74-92.
	/// </summary>
	public abstract class WhipProjectile : ModProjectile
	{
		protected abstract int TagBuff { get; }
		protected virtual Color LineColor => Color.White;

		public override void SetStaticDefaults() {
			ProjectileID.Sets.IsAWhip[Type] = true;
		}

		public override void SetDefaults() {
			Projectile.DefaultToWhip();
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(TagBuff, 240);
			Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
			Projectile.damage = (int)(Projectile.damage * 0.6f); // multi-hit falloff, like vanilla whips
		}

		private void DrawLine(List<Vector2> list) {
			Texture2D texture = TextureAssets.FishingLine.Value;
			Rectangle frame = texture.Frame();
			Vector2 origin = new Vector2(frame.Width / 2, 2);
			Vector2 pos = list[0];
			for (int i = 0; i < list.Count - 1; i++) {
				Vector2 element = list[i];
				Vector2 diff = list[i + 1] - element;
				float rotation = diff.ToRotation() - MathHelper.PiOver2;
				Color color = Lighting.GetColor(element.ToTileCoordinates(), LineColor);
				Vector2 scale = new Vector2(1, (diff.Length() + 2) / frame.Height);
				Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, SpriteEffects.None, 0);
				pos += diff;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			List<Vector2> list = new List<Vector2>();
			Projectile.FillWhipControlPoints(Projectile, list);
			DrawLine(list);
			SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
			Texture2D texture = TextureAssets.Projectile[Type].Value;
			Vector2 pos = list[0];
			for (int i = 0; i < list.Count - 1; i++) {
				Rectangle frame = new Rectangle(0, 0, 10, 26);
				Vector2 origin = new Vector2(5, 8);
				float scale = 1;
				if (i == list.Count - 2) {
					frame.Y = 74;
					frame.Height = 18;
					Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out int _, out float _);
					float t = Projectile.ai[0] / timeToFlyOut;
					scale = MathHelper.Lerp(0.5f, 1.5f, Utils.GetLerpValue(0.1f, 0.7f, t, true) * Utils.GetLerpValue(0.9f, 0.7f, t, true));
				}
				else if (i > 10) {
					frame.Y = 58;
					frame.Height = 16;
				}
				else if (i > 5) {
					frame.Y = 42;
					frame.Height = 16;
				}
				else if (i > 0) {
					frame.Y = 26;
					frame.Height = 16;
				}
				Vector2 element = list[i];
				Vector2 diff = list[i + 1] - element;
				float rotation = diff.ToRotation() - MathHelper.PiOver2;
				Color color = Lighting.GetColor(element.ToTileCoordinates());
				Main.EntitySpriteDraw(texture, pos - Main.screenPosition, frame, color, rotation, origin, scale, flip, 0);
				pos += diff;
			}
			return false;
		}
	}

	public class BriarWhipProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<BriarTag>();
		protected override Color LineColor => new Color(90, 140, 60);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 14;
			Projectile.WhipSettings.RangeMultiplier = 0.85f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			base.OnHitNPC(target, hit, damageDone);
			if (Projectile.owner != Main.myPlayer) {
				return;
			}
			// The briar sheds two splinters at the nearest other enemies.
			for (int i = 0; i < 2; i++) {
				NPC next = W5.ClosestExcept(target.Center, 400f, target.whoAmI);
				Vector2 dir = next != null ? (next.Center - target.Center).SafeNormalize(Vector2.UnitY) : Main.rand.NextVector2CircularEdge(1f, 1f);
				Projectile s = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), target.Center, dir.RotatedByRandom(0.3f) * 9f, ModContent.ProjectileType<Splinter>(),
					System.Math.Max(1, damageDone / 3), 0f, Projectile.owner);
				s.DamageType = DamageClass.Summon;
			}
		}
	}

	public class ErratumProjectile : WhipProjectile
	{
		protected override int TagBuff => ModContent.BuffType<ErratumTag>();
		protected override Color LineColor => new Color(80, 50, 110);

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.WhipSettings.Segments = 20;
			Projectile.WhipSettings.RangeMultiplier = 1.25f;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			// The correction echoes: the struck enemy is hit again a moment later.
			if (Projectile.owner == Main.myPlayer) {
				Projectile.NewProjectile(Projectile.GetSource_FromThis(), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoStrike>(),
					(int)(hit.SourceDamage * 0.5f), 0f, Projectile.owner, target.whoAmI);
			}
			base.OnHitNPC(target, hit, damageDone);
		}
	}
}
