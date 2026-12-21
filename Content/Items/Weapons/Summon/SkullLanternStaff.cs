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
	/// <summary>Skull minion: charges at the target every 40 ticks and sets it on fire.</summary>
	public class SkullLanternStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(26, ModContent.BuffType<SkullLanternBuff>(), ModContent.ProjectileType<SkullLanternMinion>(), ItemRarityID.Green, Item.sellPrice(gold: 1));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<CursedMarrow>(6).AddIngredient(ItemID.Bone, 30).AddIngredient(ItemID.Torch, 10).AddTile(TileID.Anvils).Register();
		}
	}

	public class SkullLanternBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<SkullLanternMinion>();
	}

	public class SkullLanternMinion : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<SkullLanternBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 22;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		protected override void Attack(Player owner, NPC target) {
			if (Timer >= 40) {
				Timer = 0;
				Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 15f;
				Projectile.netUpdate = true;
			}
			else if (Timer > 20) {
				MoveTowards(target.Center, 8f, 20f);
			}
			Projectile.spriteDirection = Projectile.velocity.X >= 0 ? 1 : -1;
			Projectile.rotation = Projectile.velocity.X * 0.03f;
			if (Main.rand.NextBool(2)) {
				Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, -1f, 100, default, 1.2f).noGravity = true;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => target.AddBuff(BuffID.OnFire, 180);
	}
}
