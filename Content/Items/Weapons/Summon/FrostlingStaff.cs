using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Buffs;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class FrostlingStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 38;
			Item.height = 38;
			Item.damage = 46;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 5);
			Item.rare = ItemRarityID.Pink;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<FrostlingBuff>();
			Item.shoot = ModContent.ProjectileType<Frostling>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<RimeShard>(14).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class FrostlingBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<Frostling>();
	}

	/// <summary>Frostling Staff minion: an ice wisp that dashes through enemies and chills them.</summary>
	public class Frostling : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<FrostlingBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 3;
			ProjectileID.Sets.TrailCacheLength[Type] = 6;
			ProjectileID.Sets.TrailingMode[Type] = 0;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 20;
			Projectile.height = 20;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 15;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Vector2 idle = IdlePosition(owner, 60f, 28f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 800f);
			Projectile.ai[1]++;
			if (target == null) {
				Projectile.ai[0] = 0;
				float dist = Vector2.Distance(idle, Projectile.Center);
				MoveTowards(idle, dist > 600 ? 16f : 8f, 18f);
			}
			else if (Projectile.ai[0] == 0) {
				MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 160f, 14f, 10f);
				if (Projectile.ai[1] > 24) {
					Projectile.ai[0] = 1;
					Projectile.ai[1] = 0;
					Projectile.velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 20f;
					Projectile.netUpdate = true;
				}
			}
			else if (Projectile.ai[1] > 16) {
				Projectile.ai[0] = 0;
				Projectile.ai[1] = 0;
				Projectile.velocity *= 0.3f;
			}
			if (++Projectile.frameCounter >= 6) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Lighting.AddLight(Projectile.Center, 0.2f, 0.4f, 0.55f);
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			target.AddBuff(ModContent.BuffType<Chilled>(), 120);
		}

		public override bool PreDraw(ref Color lightColor) {
			DrawHelper.DrawTrailAndSelf(Projectile, new Color(220, 245, 255, 160), Projectile.ai[0] == 1 ? 0.5f : 0.2f, 0.08f);
			return false;
		}
	}
}
