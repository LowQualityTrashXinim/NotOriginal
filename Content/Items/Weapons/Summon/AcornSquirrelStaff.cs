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
	/// <summary>Squirrel minion; keeps 8 tiles from its target and lobs acorns (gravity, one bounce) every 40 ticks.</summary>
	public class AcornSquirrelStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(7, ModContent.BuffType<SquirrelBuff>(), ModContent.ProjectileType<FlyingSquirrel>(), ItemRarityID.White, Item.sellPrice(silver: 20));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.Acorn, 10).AddRecipeGroup(RecipeGroupID.Wood, 10).AddTile(TileID.WorkBenches).Register();
		}
	}

	public class SquirrelBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<FlyingSquirrel>();
	}

	public class FlyingSquirrel : W7Minion
	{
		protected override int BuffType => ModContent.BuffType<SquirrelBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 20;
		}

		public override bool? CanDamage() => false;

		protected override void Attack(Player owner, NPC target) {
			Vector2 spot = target.Center + new Vector2(Math.Sign(Projectile.Center.X - target.Center.X) * 130f, -70f);
			MoveTowards(spot, 9f, 15f);
			Projectile.spriteDirection = target.Center.X > Projectile.Center.X ? 1 : -1;
			if (Timer >= 40) {
				Timer = 0;
				Vector2 to = target.Center - Projectile.Center;
				Fire(new Vector2(to.X / 30f, to.Y / 30f - 4.5f), ModContent.ProjectileType<LobbedAcorn>());
			}
		}
	}

	public class LobbedAcorn : ModProjectile
	{
		public override string Texture => "Terraria/Images/Item_" + ItemID.Acorn;

		public override void SetStaticDefaults() => ProjectileID.Sets.MinionShot[Type] = true;

		public override void SetDefaults() {
			Projectile.width = 12;
			Projectile.height = 12;
			Projectile.friendly = true;
			Projectile.DamageType = DamageClass.Summon;
			Projectile.penetrate = 2;
			Projectile.timeLeft = 120;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override void AI() {
			Projectile.velocity.Y = Math.Min(Projectile.velocity.Y + 0.3f, 12f);
			Projectile.rotation += 0.2f;
		}

		public override bool OnTileCollide(Vector2 oldVelocity) {
			if (++Projectile.ai[0] > 1) {
				return true;
			}
			Projectile.velocity.Y = -oldVelocity.Y * 0.5f;
			return false;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Projectile.velocity = new Vector2(-Projectile.velocity.X * 0.5f, -4f);
	}
}
