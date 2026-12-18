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

namespace NotOriginal.Common.GlobalNPCs
{
	/// <summary>Per-NPC marks for wave 7 weapons. Marks are set and read on the attacking player's client.</summary>
	public class Wave7NPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public int fracture;
		public int fractureTime;
		public int wicks;
		public int frost;
		public int frostTime;
		public int frozen;
		public int footnotes;
		public int colors;
		public int colorTime;
		public int judgment;
		public int judgmentOwner = -1;
		public int judgmentDamage;
		public int eclipse;
		public int undertow;
		public int gel;
		public int stings;
		public int stingTime;
		public int halos;
		public int seeds;
		public int seedTime;
		public int seedDamage;
		public int seedOwner = -1;
		public int annotated;
		public int nectar;
		public int sand;
		public int bubbled;
		public int erased;
		public int erasedTime;
		public int webbed;
		public int lured;
		public int cursed;
		public int pinned;
		public int bellHits;
		public int pricked;
		public int spores;
		public int sporeTime;
		public bool chilledOnce;

		public override bool PreAI(NPC npc) {
			if (bubbled > 0) {
				bubbled--;
				if (!npc.boss) {
					npc.velocity = new Vector2(0, -1.5f);
					if (Main.rand.NextBool(4)) {
						Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.BubbleBurst_Blue, 0, -1f, 100, default, 1f).noGravity = true;
					}
					return false;
				}
			}
			if (frozen > 0) {
				frozen--;
				if (!npc.boss) {
					npc.velocity = Vector2.Zero;
					if (Main.rand.NextBool(6)) {
						Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.IceTorch, 0, 0, 100, default, 1f).noGravity = true;
					}
					return false;
				}
			}
			return true;
		}

		public override void PostAI(NPC npc) {
			if (fractureTime > 0 && --fractureTime == 0) {
				fracture = 0;
			}
			if (frostTime > 0 && --frostTime == 0) {
				frost = 0;
			}
			if (colorTime > 0 && --colorTime == 0) {
				colors = 0;
			}
			if (undertow > 0) {
				undertow--;
			}
			if (stingTime > 0 && --stingTime == 0) {
				stings = 0;
			}
			if (annotated > 0) {
				annotated--;
			}
			if (nectar > 0) {
				nectar--;
			}
			if (erasedTime > 0 && --erasedTime == 0) {
				erased = 0;
			}
			if (webbed > 0) {
				webbed--;
				if (!npc.boss) {
					npc.velocity *= 0.9f;
				}
			}
			if (lured > 0) {
				lured--;
			}
			if (cursed > 0) {
				cursed--;
			}
			if (pinned > 0) {
				pinned--;
			}
			if (pricked > 0) {
				pricked--;
			}
			if (sporeTime > 0 && --sporeTime == 0) {
				spores = 0;
			}
			if (seedTime > 0 && --seedTime == 0 && seedOwner == Main.myPlayer && seeds > 0) {
				Player sp = Main.player[seedOwner];
				W5.Burst(sp.GetSource_FromThis("Overgrowth"), npc.Center, 50f + seeds * 6f, Math.Max(1, seedDamage), 3f, seedOwner, W5Style.Leaf, DamageClass.Ranged);
				SoundEngine.PlaySound(SoundID.Grass, npc.Center);
				seeds = 0;
				seedDamage = 0;
				seedOwner = -1;
			}
			if (sand > 0 && !npc.boss) {
				npc.velocity.X *= 1f - 0.02f * sand;
			}
			if (judgment > 0 && --judgment == 0 && judgmentOwner == Main.myPlayer) {
				int dmg = Math.Clamp((int)(judgmentDamage * 0.3f), 1, 4000);
				Player p = Main.player[judgmentOwner];
				Projectile.NewProjectile(p.GetSource_FromThis("Judgment"), npc.Center - new Vector2(0, 420), new Vector2(0, 24f),
					ModContent.ProjectileType<Content.Items.Weapons.Melee.JudgmentBlade>(), dmg, 4f, judgmentOwner, npc.whoAmI);
				judgmentDamage = 0;
				judgmentOwner = -1;
			}
		}

		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone) => Judge(player.whoAmI, damageDone);

		public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers) => modifiers.ArmorPenetration += erased;

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			modifiers.ArmorPenetration += erased;
			if (bubbled > 0 && projectile.CountsAsClass(DamageClass.Magic)) {
				modifiers.SourceDamage *= 1.2f;
			}
			if (nectar > 0 && projectile.CountsAsClass(DamageClass.Ranged)) {
				modifiers.SourceDamage *= 1.15f;
			}
			if (projectile.IsMinionOrSentryRelated) {
				float bonus = 1f + (webbed > 0 ? 0.15f : 0f) + (lured > 0 ? 0.1f : 0f) + (cursed > 0 ? 0.1f : 0f) + (pinned > 0 ? 0.15f : 0f);
				modifiers.SourceDamage *= bonus;
				for (int i = 0; i < npc.buffType.Length; i++) {
					if (npc.buffTime[i] > 0 && BuffLoader.GetBuff(npc.buffType[i]) is ISummonTag tag) {
						tag.ModifyMinionHit(npc, projectile, ref modifiers);
					}
				}
			}
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			if (projectile.IsMinionOrSentryRelated && projectile.owner == Main.myPlayer) {
				for (int i = 0; i < npc.buffType.Length; i++) {
					if (npc.buffTime[i] > 0 && BuffLoader.GetBuff(npc.buffType[i]) is ISummonTag tag) {
						tag.OnMinionHit(npc, projectile, hit, damageDone);
					}
				}
			}
			Judged(npc, projectile, damageDone);
		}

		private void Judged(NPC npc, Projectile projectile, int damageDone) {
			if (projectile.friendly && projectile.owner >= 0 && projectile.owner < Main.maxPlayers
				&& projectile.type != ModContent.ProjectileType<Content.Items.Weapons.Melee.JudgmentBlade>()) {
				Judge(projectile.owner, damageDone);
				Player owner = Main.player[projectile.owner];
				if (npc.life <= 0 && projectile.owner == Main.myPlayer && projectile.CountsAsClass(DamageClass.Magic)
					&& owner.HeldItem.type == ModContent.ItemType<Content.Items.Weapons.Magic.SeanceTome>()
					&& projectile.type != ModContent.ProjectileType<Content.Items.Weapons.Magic.SeanceBolt>()) {
					Projectile.NewProjectile(owner.GetSource_FromThis("Seance"), npc.Center, new Vector2(0, -6f),
						ModContent.ProjectileType<Content.Items.Weapons.Magic.SeanceBolt>(), owner.GetWeaponDamage(owner.HeldItem), 2f, projectile.owner, 1f);
				}
			}
		}

		private void Judge(int player, int damage) {
			if (judgment > 0 && player == judgmentOwner) {
				judgmentDamage += damage;
			}
		}

		public override void UpdateLifeRegen(NPC npc, ref int damage) {
			if (spores > 0) {
				if (npc.lifeRegen > 0) {
					npc.lifeRegen = 0;
				}
				npc.lifeRegen -= spores * 6;
				damage = Math.Max(damage, spores);
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor) {
			if (spores > 0 && Main.rand.NextBool(8)) {
				Dust.NewDustDirect(npc.position, npc.width, npc.height, DustID.GlowingMushroom, 0, -1f, 100, default, 0.8f).noGravity = true;
			}
			if (frozen > 0 && !npc.boss) {
				drawColor = Color.Lerp(drawColor, new Color(150, 220, 255), 0.6f);
			}
		}

		/// <summary>Bump a counter mark, returning the new count.</summary>
		public static Wave7NPC Of(NPC npc) => npc.GetGlobalNPC<Wave7NPC>();
	}
}
