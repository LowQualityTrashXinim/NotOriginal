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
	public class LanternMothStaff : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 34;
			Item.height = 34;
			Item.damage = 10;
			Item.knockBack = 2f;
			Item.mana = 10;
			Item.useTime = 36;
			Item.useAnimation = 36;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(silver: 80);
			Item.rare = ItemRarityID.Green;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<LanternMothBuff>();
			Item.shoot = ModContent.ProjectileType<LanternMoth>();
		}

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<GlowcapFiber>(8).AddIngredient(ItemID.Torch, 10).AddIngredient(ItemID.Silk, 5).AddTile(TileID.Anvils).Register();
		}
	}

	public class LanternMothBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<LanternMoth>();
	}

	/// <summary>Lantern Moth minion: circles you, then dives at enemies.</summary>
	public class LanternMoth : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<LanternMothBuff>();

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 3;
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 22;
			Projectile.height = 18;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 20;
		}

		public override bool MinionContactDamage() => true;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Projectile.ai[0]++;
			NPC target = FindTarget(owner, 600f);
			if (target == null) {
				float a = Projectile.ai[0] * 0.05f + Projectile.minionPos * 1.5f;
				Vector2 idle = owner.Center + new Vector2((float)System.Math.Cos(a) * 70f, -50f + (float)System.Math.Sin(a * 2f) * 20f);
				KeepTidy(owner, idle);
				MoveTowards(idle, 9f, 15f);
			}
			else {
				// Circle the target, swooping through it every second or so.
				bool dive = Projectile.ai[0] % 60 < 18;
				Vector2 spot = dive ? target.Center : target.Center + (Projectile.ai[0] * 0.06f).ToRotationVector2() * 110f;
				MoveTowards(spot, dive ? 13f : 9f, dive ? 6f : 14f);
			}
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
			if (++Projectile.frameCounter >= 5) {
				Projectile.frameCounter = 0;
				Projectile.frame = (Projectile.frame + 1) % 3;
			}
			Lighting.AddLight(Projectile.Center, 0.6f, 0.45f, 0.15f);
		}
	}
}
