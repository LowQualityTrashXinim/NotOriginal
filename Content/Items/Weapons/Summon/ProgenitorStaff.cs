using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class ProgenitorStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(200, ModContent.BuffType<ProgenitorBuff>(), ModContent.ProjectileType<ProgenitorMinion>(), ItemRarityID.Purple, Item.sellPrice(gold: 30));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<OriginFragment>(16).AddIngredient(ItemID.LunarBar, 10).AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class ProgenitorBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ProgenitorMinion>();
	}

	/// <summary>Progenitor: grows one stage every 10 seconds it stays out (up to 4), hitting harder each stage.</summary>
	public class ProgenitorMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<ProgenitorBuff>();
		public int Stage => Math.Min(4, 1 + (int)(Projectile.localAI[0] / 600));

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 30;
			Projectile.height = 30;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			int before = Stage;
			Projectile.localAI[0]++;
			if (Stage > before) {
				SoundEngine.PlaySound(SoundID.Item29 with { Volume = 0.5f, Pitch = -0.3f + Stage * 0.15f }, Projectile.Center);
				for (int i = 0; i < 20; i++) {
					Dust.NewDustPerfect(Projectile.Center, DustID.RainbowMk2, Main.rand.NextVector2Circular(5f, 5f), 100, Main.hslToRgb(i / 20f, 0.8f, 0.7f), 1.2f).noGravity = true;
				}
			}
			Projectile.scale = 0.7f + 0.15f * Stage;
			Vector2 idle = IdlePosition(owner, 60f, 40f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 700f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, 12f, 16f);
			}
			else if (Projectile.ai[1] % 45 < 15) {
				MoveTowards(target.Center, 18f + Stage * 2f, 4f);
			}
			else {
				MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 140f, 12f, 12f);
			}
			Projectile.rotation += 0.05f * Stage;
			Lighting.AddLight(Projectile.Center, 0.3f * Stage, 0.3f * Stage, 0.3f * Stage);
		}

		public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers) => modifiers.SourceDamage *= 0.7f + 0.3f * Stage;

		public override Color? GetAlpha(Color lightColor) => Color.Lerp(lightColor, Color.White, 0.6f);
	}
}
