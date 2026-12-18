using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Templates;
using NotOriginal.Content.Items.Materials;

namespace NotOriginal.Content.Items.Weapons.Summon
{
	public class PaperCraneStaff : W5MinionStaff
	{
		public override void SetDefaults() => Staff(62, ModContent.BuffType<PaperCraneBuff>(), ModContent.ProjectileType<PaperCrane>(), ItemRarityID.Lime, Item.sellPrice(gold: 7));

		public override void AddRecipes() {
			CreateRecipe().AddIngredient<ArchiveFragment>(12).AddIngredient(ItemID.Book).AddTile(TileID.MythrilAnvil).Register();
		}
	}

	public class PaperCraneBuff : MinionBuff
	{
		protected override int MinionType => ModContent.ProjectileType<PaperCrane>();
	}

	/// <summary>Paper Crane: flies in a V behind you, then dives at enemies every second and a half.</summary>
	public class PaperCrane : FloatingMinion
	{
		protected override int BuffType => ModContent.BuffType<PaperCraneBuff>();

		public override void SetDefaults() {
			base.SetDefaults();
			Projectile.width = 24;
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
			int slot = Projectile.minionPos;
			int row = slot / 2 + 1;
			float sideSign = slot % 2 == 0 ? 1 : -1;
			Vector2 formation = owner.Center + new Vector2(-owner.direction * row * 22f, -60f - row * 12f) + new Vector2(sideSign * row * 10f, 0);
			KeepTidy(owner, formation);
			NPC target = FindTarget(owner, 600f);
			Projectile.ai[1]++;
			if (target == null) {
				MoveTowards(formation, 10f, 12f);
				Projectile.ai[0] = 0;
			}
			else {
				Projectile.ai[0]++;
				float phase = (Projectile.ai[0] + slot * 15) % 90;
				if (phase < 25) {
					MoveTowards(target.Center, 18f, 4f); // dive
				}
				else {
					MoveTowards(target.Center + new Vector2(sideSign * 80f, -130f), 10f, 12f); // climb back up
				}
			}
			Projectile.rotation = Projectile.velocity.X * 0.04f;
			Projectile.spriteDirection = Projectile.velocity.X > 0 ? 1 : -1;
		}
	}
}
