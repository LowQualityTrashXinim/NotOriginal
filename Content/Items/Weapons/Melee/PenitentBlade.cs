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
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Melee
{
	/// <summary>Hits start a 2 s judgment on the target (if none is running); damage you deal meanwhile is tallied and 30% of it falls as a light blade.</summary>
	public class PenitentBlade : W5Sword
	{
		public override void SetDefaults() => Sword(58, 20, 5f, ItemRarityID.Pink, Item.sellPrice(gold: 5), 52);

		public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone) {
			Wave7NPC m = Wave7NPC.Of(target);
			if (m.judgment <= 0) {
				m.judgment = 120;
				m.judgmentOwner = player.whoAmI;
				m.judgmentDamage = damageDone;
				SoundEngine.PlaySound(SoundID.Item4 with { Volume = 0.5f }, target.Center);
			}
		}

		public override void HoldItem(Player player) {
			if (Main.rand.NextBool(3)) {
				foreach (NPC npc in Main.ActiveNPCs) {
					Wave7NPC m = Wave7NPC.Of(npc);
					if (m.judgment > 0 && m.judgmentOwner == player.whoAmI) {
						Dust.NewDustPerfect(npc.Top + new Vector2(Main.rand.NextFloat(-12f, 12f), -10f), DustID.GoldFlame, new Vector2(0, -1.5f), 100, default, 1f).noGravity = true;
					}
				}
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.HallowedBar, 12).AddIngredient(ItemID.SoulofLight, 6).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	/// <summary>Penitent Blade: the falling blade of judgment. ai[0] = the judged NPC; it drops onto it and ends there.</summary>
	public class JudgmentBlade : ModProjectile
	{
		public override void SetDefaults() {
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Melee;
			Projectile.penetrate = -1;
			Projectile.timeLeft = 40;
			Projectile.tileCollide = false;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override void AI() {
			NPC t = Main.npc[(int)Projectile.ai[0]];
			if (t.active) {
				Projectile.velocity.X = (t.Center.X - Projectile.Center.X) * 0.3f;
				if (Projectile.Center.Y > t.Center.Y) {
					Projectile.Kill();
				}
			}
			Projectile.rotation = MathHelper.PiOver4 * 3f;
			Lighting.AddLight(Projectile.Center, 1f, 0.9f, 0.5f);
		}

		public override void OnKill(int timeLeft) {
			SoundEngine.PlaySound(SoundID.Item122 with { Volume = 0.6f }, Projectile.Center);
			for (int i = 0; i < 20; i++) {
				Dust.NewDustPerfect(Projectile.Center, DustID.GoldFlame, Main.rand.NextVector2Circular(6f, 6f), 100, default, 1.5f).noGravity = true;
			}
		}

		public override bool PreDraw(ref Color lightColor) {
			R2.Glow(Projectile, new Color(255, 230, 150));
			return false;
		}
	}

	/// <summary>PenitentBlade's Terra Blade style slash (see <see cref="SwordSlash"/>).</summary>
	public class PenitentBladeSlash : SwordSlash
	{
		public override int Sword => ModContent.ItemType<PenitentBlade>();

		protected override Color BackColor => new Color(150, 120, 40);
		protected override Color MiddleColor => new Color(255, 220, 120);
		protected override Color FrontColor => new Color(255, 250, 220);
	}
}
