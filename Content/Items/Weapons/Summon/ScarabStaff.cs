using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class ScarabStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 34;
			Item.damage = 13;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 1);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<ScarabBuff>();
			Item.shoot = ModContent.ProjectileType<ScarabMinion>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<MirageSilk>(12).AddTile(TileID.Anvils).Register();
		}
	}

	public class ScarabBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<ScarabMinion>();
	}

	/// <summary>Scarab Staff minion: a scarab that charges through enemies.</summary>
	public class ScarabMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<ScarabBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 2;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 40f, 26f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 600f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 600 ? 14f : 7f, 18f);
			}
			else if (Projectile.ai[1] % 50 < 20) {
				MoveTowards(target.Center, 13f, 5f);
			}
			else {
				MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 120f, 9f, 14f);
			}
			Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
			Projectile.frame = (int)(Projectile.ai[1] / 4) % 2;
		}
	}
}
