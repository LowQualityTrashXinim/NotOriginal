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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Dropped by Echo Knights. Hits within a second of each other build a combo of up to five; each hit's echo grows with it.</summary>
	public class EchoKnightsBlade : W5Sword
	{
		public override void SetDefaults() => Sword(50, 20, 5f, ItemRarityID.LightRed, Item.sellPrice(gold: 3), 46);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			if (player.whoAmI != Main.myPlayer) {
				return;
			}
			Wave6WeaponPlayer w = player.GetModPlayer<Wave6WeaponPlayer>();
			w.echoCombo = Math.Min(5, w.echoCombo + 1);
			w.echoComboTime = 60;
			float scale = 0.2f + w.echoCombo * 0.12f;
			Projectile.NewProjectile(player.GetSource_ItemUse(Item), target.Center, Vector2.Zero, ModContent.ProjectileType<EchoSlash>(),
				(int)(damageDone * scale) + 1, 0f, player.whoAmI, w.echoCombo);
			if (w.echoCombo == 5) {
				w.echoCombo = 0;
				SoundEngine.PlaySound(SoundID.Item71 with { Pitch = -0.3f }, target.Center);
			}
		}
	}

	/// <summary>Echo Knight's Blade: a spectral slash on the target. ai[0] = combo level (1–5); level 5 is a full sweeping arc.</summary>
	public class EchoSlash : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 60;
			Projectile.height = 60;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.tileCollide = false;
			Projectile.timeLeft = 16;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void OnSpawn(IEntitySource source) {
			Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
			if (Projectile.ai[0] >= 5) {
				Projectile.scale = 2f;
				Projectile.Resize(140, 140);
			}
		}

		public override bool ShouldUpdatePosition() => false;

		public override void AI() {
			Projectile.rotation += 0.25f;
			Projectile.Opacity = Projectile.timeLeft / 16f;
			Lighting.AddLight(Projectile.Center, 0.5f, 0.4f, 0.9f);
		}

		public override bool PreDraw(ref Color lightColor) {
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, null, new Color(190, 170, 255, 0) * Projectile.Opacity, Projectile.rotation,
				tex.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
			return false;
		}
	}

	/// <summary>EchoKnightsBlade's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class EchoKnightsBladeSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<EchoKnightsBlade>();

		protected override Color BackColor => new Color(50, 60, 120);
		protected override Color MiddleColor => new Color(140, 150, 230);
		protected override Color FrontColor => new Color(220, 225, 255);
	}
}
