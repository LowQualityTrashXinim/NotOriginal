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

namespace NotOriginal.Content.Items.Weapons.Ranged
{
	/// <summary>Six-round cylinder (40-tick reload). A beat ticks every 30 ticks; shots within 6 ticks of it crit. The 6th shot pierces.</summary>
	public class PocketwatchRevolver : W5Gun, IAmmoHooks
	{
		public override void SetDefaults() => Gun(52, 14, AmmoID.Bullet, 14f, ItemRarityID.LightPurple, Item.sellPrice(gold: 5), SoundID.Item41, 34, 22);

		private static bool OnBeat => Main.GameUpdateCount % 30 < 6 || Main.GameUpdateCount % 30 > 26;

		public override bool CanUseItem(Player player) => player.GetModPlayer<Wave7Player>().reload <= 0;

		public override void HoldItem(Player player) {
			if (Main.GameUpdateCount % 30 == 0 && player.whoAmI == Main.myPlayer) {
				SoundEngine.PlaySound(SoundID.MenuTick with { Volume = 0.5f }, player.Center);
				Dust.NewDustPerfect(player.Top - new Vector2(0, 10), DustID.GoldFlame, Vector2.Zero, 100, default, 1.2f).noGravity = true;
			}
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			Wave7Player w = player.GetModPlayer<Wave7Player>();
			Projectile p = Projectile.NewProjectileDirect(source, position, velocity, type, damage, knockback, player.whoAmI);
			Wave7AmmoProjectile g = Wave7AmmoProjectile.Of(p);
			g.generation = OnBeat ? 1 : 0;
			if (++w.revolverShots >= 6) {
				w.revolverShots = 0;
				w.reload = 40;
				p.penetrate = 4;
				p.usesLocalNPCImmunity = true;
				p.localNPCHitCooldown = -1;
				SoundEngine.PlaySound(SoundID.Item149, player.Center);
			}
			return false;
		}

		public void AmmoModifyHit(Projectile p, NPC target, ref NPC.HitModifiers modifiers) {
			if (Wave7AmmoProjectile.Of(p).generation == 1) {
				modifiers.SetCrit();
			}
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CogAlloy>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}
}
