using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class EchoLegionStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 110;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 15);
			Item.rare = ItemRarityID.Red;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<EchoKnightBuff>();
			Item.shoot = ModContent.ProjectileType<EchoKnight>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient(ItemID.LunarBar, 14).AddIngredient(ItemID.FragmentStardust, 12).AddIngredient<PrismShard>(10)
				.AddTile(TileID.LunarCraftingStation).Register();
		}
	}

	public class EchoKnightBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<EchoKnight>();
	}

	/// <summary>Echo Legion knight: dashes at whatever its owner last hit, otherwise at the nearest enemy.</summary>
	public class EchoKnight : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<EchoKnightBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
			Projectile.height = 34;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 50f, 30f);
			KeepTidy(owner, idle);
			NPC target = owner.GetModPlayer<WeaponStatePlayer>().RecentTarget ?? FindTarget(owner, 900f);
			Projectile.ai[1]++;
			if (target == null) {
				Projectile.ai[0] = 0;
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 600 ? 18f : 8f, 16f);
			}
			else if (Projectile.ai[0] == 0) {
				MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 140f, 18f, 8f);
				if (Projectile.ai[1] > 18) {
					Projectile.ai[0] = 1;
					Projectile.ai[1] = 0;
					Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 26f;
					Projectile.netUpdate = true;
				}
			}
			else if (Projectile.ai[1] > 14) {
				Projectile.ai[0] = 0;
				Projectile.ai[1] = 0;
				Projectile.velocity *= 0.3f;
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			Lighting.AddLight(Projectile.Center, 0.35f, 0.3f, 0.55f);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(220, 210, 255, 160), Projectile.ai[0] == 1 ? 0.5f : 0.15f, 0.06f);
			return false;
		}
	}
}
