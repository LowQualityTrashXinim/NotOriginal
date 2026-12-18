using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Hits send mossy shockwaves both ways that raise thorns. Swing while falling fast for a slam: bigger waves and thorns.</summary>
	public class Mossmaul : W5Sword
	{
		public override void SetDefaults() {
			Sword(34, 32, 7f, ItemRarityID.Orange, Item.sellPrice(gold: 2), 52);
			Item.hammer = 70;
		}

		public override void UseItemFrame(Player player) {
			if (player.whoAmI == Main.myPlayer && player.velocity.Y > 6f && player.itemAnimation == player.itemAnimationMax - 1) {
				player.velocity.Y = 14f; // commit to the slam
			}
		}

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			bool slam = player.velocity.Y > 6f;
			for (int s = -1; s <= 1; s += 2) {
				Projectile p = Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), target.Bottom + new Vector2(s * 20, -20), new Vector2(s * (slam ? 11f : 8f), 0),
					ModContent.ProjectileType<MossWave>(), damageDone / 2 + 1, 2f, player.whoAmI, HColor.Leaf, slam ? 1.6f : 1f);
				p.DamageType = DamageClass.Melee;
				if (slam) {
					p.timeLeft = 70;
				}
			}
			if (slam) {
				SoundEngine.PlaySound(SoundID.Item14, target.Center);
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<Thornhide>(14).AddTile(TileID.Anvils).Register();
		}
	}

	/// <summary>Friendly shockwave that runs along the ground. ai[0] = colour. The spawner sets DamageType.</summary>
	public class FWave : ModProjectile
	{
		public override string Texture => "NotOriginal/Content/Projectiles/HWave";

		public override void SetDefaults() {
			Projectile.width = 26;
			Projectile.height = 40;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 50;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			Projectile.velocity.Y = 0f;
			if (WorldHelper.TryFindGround(Projectile.Center.X, Projectile.Bottom.Y - 8f, out float ground)) {
				Projectile.Bottom = new Vector2(Projectile.Center.X, ground);
			}
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 6), Projectile.width, 6, DustID.Grass, 0, -3f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Projectile.Opacity = Math.Min(1f, Projectile.timeLeft / 12f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, Color.Lerp(lightColor, HColor.Of(Projectile.ai[0]), 0.6f) * Projectile.Opacity, 0f,
				tex.Size() / 2f, 1f, Projectile.spriteDirection < 0 ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>Mossmaul: a mossy shockwave that raises a thorn spike every so often as it travels.</summary>
	public class MossWave : FWave
	{
		public override string Texture => "NotOriginal/Content/Items/Weapons/Melee/MossWave";

		public override void AI() {
			base.AI();
			if (Projectile.owner == Main.myPlayer && ++Projectile.localAI[1] % 8 == 0) {
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Bottom, Vector2.Zero, ModContent.ProjectileType<MossSpike>(),
					Projectile.damage / 2 + 1, 1f, Projectile.owner, Projectile.ai[1]);
				p.DamageType = Projectile.DamageType;
			}
		}
	}

	/// <summary>A thorn that juts out of the ground and sinks back. ai[0] = size multiplier (0 counts as 1).</summary>
	public class MossSpike : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 14;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 24;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			Projectile.scale = Projectile.ai[0] > 0 ? Projectile.ai[0] : 1f;
			Vector2 bottom = Projectile.Center;
			Projectile.Bottom = bottom;
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			float life = 24 - Projectile.timeLeft;
			Projectile.Opacity = life < 4 ? life / 4f : Projectile.timeLeft / 10f;
			if (life == 1) {
				for (int i = 0; i < 4; i++) {
					Dust.NewDustDirect(Projectile.BottomLeft - new Vector2(0, 6), Projectile.width, 6, DustID.Grass, 0, -3f);
				}
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.Poisoned, 120);

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			float grow = Math.Min(1f, (24 - Projectile.timeLeft) / 4f);
			Rectangle src = new Rectangle(0, 0, tex.Width, (int)(tex.Height * grow));
			Vector2 pos = Projectile.Bottom - Main.screenPosition + new Vector2(0, 2);
			Main.EntitySpriteDraw(tex, pos, src, lightColor * Projectile.Opacity, 0f, new Vector2(tex.Width / 2f, src.Height), Projectile.scale, SpriteEffects.None, 0);
			return false;
		}
	}
}
