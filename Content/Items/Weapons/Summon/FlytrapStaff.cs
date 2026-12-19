using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using NotOriginal.Common.GlobalNPCs;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	/// <summary>Ground sentry: snaps at the nearest enemy within 12 tiles every 40 ticks (a bite burst at the target). Kills heal 5.</summary>
	public class FlytrapStaff : W5SentryStaff
	{
		public override void SetDefaults() => Sentry(68, ModContent.ProjectileType<FlytrapSentry>(), ItemRarityID.Lime, Item.sellPrice(gold: 6));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<BulbPetal>(6).AddIngredient(ItemID.ChlorophyteBar, 12).AddIngredient(ItemID.Vine, 3).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class FlytrapSentry : W5GroundSentry
	{
		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 40;
		}

		private Vector2 bite;

		public override void AI() {
			Settle();
			if (Projectile.ai[1] > 0) {
				Projectile.ai[1]--;
			}
			NPC t = SentryTarget(192f);
			if (t != null && ++Projectile.ai[0] >= 40) {
				Projectile.ai[0] = 0;
				Projectile.ai[1] = 12;
				bite = t.Center;
				Projectile.spriteDirection = t.Center.X > Projectile.Center.X ? 1 : -1;
				SoundEngine.PlaySound(SoundID.Item95 with { Volume = 0.6f }, t.Center);
			}
		}

		public override bool? CanDamage() => Projectile.ai[1] > 6 ? null : false;

		public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox) => W5.CircleHitsRect(bite, 30f, targetHitbox);

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			if (target.life <= 0 && Projectile.owner == Main.myPlayer) {
				Main.player[Projectile.owner].Heal(5);
			}
		}

		public override void PostDraw(Color lightColor) {
			if (Projectile.ai[1] > 0) {
				W5.DrawLine(Projectile.Top, bite, new Color(90, 200, 70) * 0.8f, 5f);
			}
		}
	}
}
