using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Projectiles;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class FirstSummoning : MinionStaff
	{
		public override void SetDefaults() {
			Item.width = 40;
			Item.height = 40;
			Item.damage = 170;
			Item.knockBack = 3f;
			Item.mana = 10;
			Item.useTime = 30;
			Item.useAnimation = 30;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.value = Item.sellPrice(gold: 30);
			Item.rare = ItemRarityID.Purple;
			Item.UseSound = SoundID.Item44;
			Item.noMelee = true;
			Item.DamageType = DamageClass.Summon;
			Item.buffType = ModContent.BuffType<OriginMinionBuff>();
			Item.shoot = ModContent.ProjectileType<OriginMinion>();
		}
	}

	public class OriginMinionBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<OriginMinion>();
	}

	/// <summary>First Summoning minion: every 5 seconds it takes the form of an earlier mod minion and fights like it.</summary>
	public class OriginMinion : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<OriginMinionBuff>();
		private int Mode => (int)(Projectile.ai[2] / 300) % 4;

		public override void SetStaticDefaults() {
			base.SetStaticDefaults();
			Main.projFrames[Type] = 4; // one frame per form
		}

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 26;
			Projectile.height = 26;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 12;
		}

		public override bool MinionContactDamage() => Mode == 2;

		public override void AI() {
			Player owner = Main.player[Projectile.owner];
			if (!CheckActive(owner)) {
				return;
			}
			Projectile.ai[2]++;
			Projectile.ai[1]++;
			Projectile.frame = Mode;
			Vector2 idle = IdlePosition(owner, 60f, 34f);
			KeepTidy(owner, idle);
			NPC target = FindTarget(owner, 900f);
			if (target == null) {
				MoveTowards(idle, Vector2.Distance(idle, Projectile.Center) > 600 ? 18f : 8f, 16f);
				return;
			}
			if (Mode == 2) {
				// Mirror shard form: dash through.
				if (Projectile.ai[1] % 40 < 16) {
					MoveTowards(target.Center, 24f, 4f);
				}
				else {
					MoveTowards(target.Center + (Projectile.Center - target.Center).SafeNormalize(Vector2.UnitY) * 150f, 16f, 10f);
				}
				return;
			}
			MoveTowards(target.Center + new Vector2(Projectile.Center.X < target.Center.X ? -180 : 180, -100), 14f, 14f);
			int interval = Mode == 3 ? 20 : 30;
			if (Projectile.ai[1] % interval == 0 && Projectile.owner == Main.myPlayer) {
				int type = Mode switch {
					0 => ModContent.ProjectileType<SproutSeed>(),
					1 => ModContent.ProjectileType<FriendlySpore>(),
					_ => ModContent.ProjectileType<SonicNote>(),
				};
				Projectile p = Projectile.NewProjectileDirect(Projectile.GetSource_FromThis(), Projectile.Center,
					(target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 12f, type, Projectile.damage, 1f, Projectile.owner);
				p.DamageType = DamageClass.Summon;
			}
			Lighting.AddLight(Projectile.Center, 0.5f, 0.5f, 0.5f);
		}

		public override Color? GetAlpha(Color lightColor) => Color.White;
	}
}
