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
	/// <summary>Meteor minion: circles above its target and slams down every 60 ticks; contact makes a small fire burst.</summary>
	public class MeteorShardStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(18, ModContent.BuffType<MeteorShardBuff>(), ModContent.ProjectileType<MeteorShardMinion>(), ItemRarityID.Blue, Item.sellPrice(gold: 1));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.MeteoriteBar, 12).AddTile(TileID.Anvils).Register();
		}
	}

	public class MeteorShardBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<MeteorShardMinion>();
	}

	public class MeteorShardMinion : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<MeteorShardBuff>();

		// Minions only deal contact damage when this returns true (tModLoader's default is false).
		public override bool MinionContactDamage() => true;

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 30;
		}

		protected override void Attack(Player owner, NPC target) {
			if (Timer < 50) {
				MoveTowards(target.Center + new Vector2((float)Math.Sin(Timer * 0.1f) * 60f, -140f), 11f, 12f);
			}
			else if (Timer == 50) {
				Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitY) * 17f;
				Projectile.netUpdate = true;
			}
			else if (Timer > 75) {
				Timer = 0;
			}
			Projectile.rotation += 0.2f;
			Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.Torch, 0, 0, 100, default, 1f).noGravity = true;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(BuffID.OnFire, 120);
			if (Projectile.owner == Main.myPlayer && Timer > 50) {
				W5.Burst(Projectile.GetSource_FromThis(), Projectile.Center, 50f, Projectile.damage / 2, 2f, Projectile.owner, W5Style.Fire, DamageClass.Summon, target.whoAmI);
				Timer = 0;
				Projectile.velocity = new Vector2(0, -8f);
			}
		}
	}
}
