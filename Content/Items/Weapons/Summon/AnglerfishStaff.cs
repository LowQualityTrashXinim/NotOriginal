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
	/// <summary>Anglerfish minion: lunges to bite every 35 ticks; enemies within 6 tiles of it are lured (+10% summon damage).</summary>
	public class AnglerfishStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(60, ModContent.BuffType<AnglerfishBuff>(), ModContent.ProjectileType<AnglerfishMinion>(), ItemRarityID.Yellow, Item.sellPrice(gold: 4));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<TempestFin>(6).AddIngredient<SirenScale>(12).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class AnglerfishBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<AnglerfishMinion>();
	}

	public class AnglerfishMinion : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<AnglerfishBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 28;
			Projectile.height = 22;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 25;
		}

		protected override void Attack(Player owner, NPC target) {
			if (Timer >= 35) {
				Timer = 0;
				Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 14f;
				Projectile.netUpdate = true;
			}
			else if (Timer > 15) {
				MoveTowards(target.Center + new Vector2(Math.Sign(Projectile.Center.X - target.Center.X) * 70f, 0), 9f, 12f);
			}
			Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
			foreach (NPC n in Main.ActiveNPCs) {
				if (n.CanBeChasedBy() && n.Distance(Projectile.Center) < 96f) {
					Wave7NPC.Of(n).lured = 10;
				}
			}
		}

		protected override void Animate() {
			Vector2 lure = Projectile.Center + new Vector2(Projectile.spriteDirection * 14f, -12f);
			Lighting.AddLight(lure, 0.4f, 0.7f, 0.8f);
			if (Main.rand.NextBool(4)) {
				Dust.NewDustPerfect(lure, DustID.BlueTorch, Vector2.Zero, 100, default, 0.9f).noGravity = true;
			}
		}
	}
}
