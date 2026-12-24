using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Templates;
using NotOriginal.Common.Utilities;

namespace NotOriginal.Content.Items.Relics
{
	/// <summary>
	/// Summon relic. A whip: each hit adds a Verdict stack to the enemy (up to 5, for 8s), and your minions deal +3
	/// damage per stack to it. Right-click passes Judgment on every enemy with Verdict near the cursor: a golden strike
	/// of 60% weapon damage per stack, using the stacks up (6s cooldown). Every effect below is switched on by its trophy.
	/// </summary>
	public class VerdictLash : RelicWeapon
	{
		public int judgmentCooldown, swings;
		int heraldTimer;

		public int MaxStacks => Has(Trophy.EaterOfWorlds) ? 7 : 5;
		public int StackTime => Has(Trophy.Archivist) ? 960 : 480;
		public int TagPerStack => Has(Trophy.Retinazer) ? 4 : 3;
		public float RangeMultiplier => Has(Trophy.WallOfFlesh) ? 1.3f : 1f;

		public override void SetDefaults() {
			Item.DefaultToWhip(ModContent.ProjectileType<VerdictLashWhip>(), 14, 2f, 4.2f, 30);
			Item.width = 36;
			Item.height = 36;
			Item.rare = ItemRarityID.Expert;
			Item.value = Item.sellPrice(gold: 10);
		}

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (player.altFunctionUse == 2) return judgmentCooldown <= 0;
			return true;
		}

		public override bool MeleePrefix() => true;

		public override float UseSpeedMultiplier(Player player) => base.UseSpeedMultiplier(player) * (Has(Trophy.Clockwork) ? 1.1f : 1f);

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			if (player.altFunctionUse == 2) {
				Judgment(player);
				return false;
			}
			swings++;
			if (Has(Trophy.Cantor)) {
				NPC t = Judged(player.Center, 30f).Find(n => true);
				if (t != null) Bolt(player, player.MountedCenter, t.Center, WeaponDamage(player) / 3, W5Style.Music, 1, 9f);
			}
			return true;
		}

		// ------------------------------------------------------------------ verdict and judgment

		static VerdictNPC V(NPC n) => n.GetGlobalNPC<VerdictNPC>();

		/// <summary>Enemies with Verdict within tiles of a point, closest first.</summary>
		static List<NPC> Judged(Vector2 at, float tiles) => Near(at, tiles).FindAll(n => V(n).stacks > 0);

		public void AddStacks(NPC target, int n) {
			VerdictNPC v = V(target);
			v.stacks = Math.Min(MaxStacks, v.stacks + n);
			v.time = StackTime;
		}

		void Judgment(Player p) {
			List<NPC> judged = Judged(Main.MouseWorld, Has(Trophy.Cartographer) ? 45f : 30f);
			if (judged.Count == 0) return;
			judgmentCooldown = 360;
			SoundEngine.PlaySound(SoundID.Item122 with { Pitch = -0.3f }, Main.MouseWorld);
			int wd = WeaponDamage(p);
			float per = Has(Trophy.Original) ? 1f : 0.6f;
			if (Has(Trophy.Skeletron)) per *= 1.5f;
			int healed = 0;
			foreach (NPC n in judged) {
				int stacks = V(n).stacks;
				V(n).stacks = 0;
				int dmg = (int)(wd * per * stacks);
				Lightning(p, n.Center, dmg / 4, W5Style.Brass);
				Strike(p, n, dmg);
				for (int i = 0; i < 16; i++) Dust.NewDustPerfect(n.Center, DustID.GoldFlame, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.5f).noGravity = true;
				if (Has(Trophy.Mirrin)) { NPC t = n; Later(p, 24, () => { if (t.active) Strike(p, t, dmg / 2); }); }
				if (Has(Trophy.EyeOfCthulhu) && stacks >= 3) Bolt(p, n.Center, n.Center + Main.rand.NextVector2Unit(), wd / 2, W5Style.Light, 1, 9f);
				if (Has(Trophy.Burrowmother) && !n.boss && n.knockBackResist > 0f) n.velocity += (Main.MouseWorld - n.Center).SafeNormalize(Vector2.Zero) * 8f;
				if (Has(Trophy.Deerclops)) Burst(p, n.Bottom, 3f, wd / 2, W5Style.Ice);
				if (Has(Trophy.QueenSlime) && stacks >= 5) for (int i = 0; i < 3; i++) Shot(p, ProjectileID.CrystalShard, n.Center, Main.rand.NextVector2Circular(6f, 6f), wd / 3);
				if (Has(Trophy.SkeletronPrime)) Bolt(p, p.Center, n.Center, wd / 2, W5Style.Steel, 9, 10f);
				if (Has(Trophy.Golem)) Burst(p, n.Center, 4f, dmg / 3, W5Style.Brass);
				if (Has(Trophy.LunaticCultist)) { NPC t = n; Later(p, 12, () => { if (t.active) Lightning(p, t.Center, wd, W5Style.Electric); }); }
				if (Has(Trophy.MoonLord) && stacks >= 5) for (int i = 0; i < 3; i++) Bolt(p, n.Center, n.Center + (MathHelper.TwoPi * i / 3).ToRotationVector2(), wd / 2, W5Style.Lunar, 1, 8f);
				healed += stacks;
			}
			if (Has(Trophy.Heartbloom)) p.Heal(Math.Min(10, healed));
			if (Has(Trophy.DukeFishron)) Twister(p, Main.MouseWorld, Vector2.Zero, wd / 3, W5Style.Water);
			if (Has(Trophy.Unwritten)) { Vector2 at = Main.MouseWorld; for (int i = 1; i <= 6; i++) Later(p, i * 30, () => Burst(p, at, 5f, wd / 2, W5Style.Void)); }
		}

		// ------------------------------------------------------------------ effects

		public override void RelicUpdate(Player player, bool held) {
			if (judgmentCooldown > 0) judgmentCooldown--;
			if (heraldTimer > 0) heraldTimer--;
			if (held && Has(Trophy.Colossus)) player.statDefense += 6;
		}

		public override void ModifyRelicHit(Player player, NPC target, ref NPC.HitModifiers modifiers, Projectile proj) {
			if (Has(Trophy.Penumbra) && target.life < target.lifeMax / 4) modifiers.FinalDamage *= 1.3f;
		}

		public override void OnRelicHit(Player player, NPC target, NPC.HitInfo hit, int damageDone, Projectile proj) {
			if (proj == null || proj.type != ModContent.ProjectileType<VerdictLashWhip>()) return;
			int add = Has(Trophy.EmpressOfLight) && Main.dayTime ? 2 : 1;
			if (Has(Trophy.Mimesis) && Main.rand.NextBool(7)) add++;
			AddStacks(target, add);
			int dmg = WeaponDamage(player);
			if (Has(Trophy.KingSlime) && swings % 2 == 0) Bolt(player, target.Center, target.Center + new Vector2(Main.rand.NextFloat(-1f, 1f), -1f), dmg / 4, W5Style.Water, 2, 7f);
			if (Has(Trophy.BrainOfCthulhu) && V(target).stacks >= MaxStacks) target.AddBuff(BuffID.Confused, 120);
			if (Has(Trophy.QueenBee) && Main.rand.NextBool(3)) Shot(player, ProjectileID.Bee, target.Center, Main.rand.NextVector2Circular(4f, 4f), dmg / 4);
			if (Has(Trophy.Cinderbell)) target.AddBuff(BuffID.OnFire3, 180);
			if (Has(Trophy.Spazmatism)) target.AddBuff(BuffID.CursedInferno, 180);
			if (Has(Trophy.Rimeheart)) target.AddBuff(BuffID.Frostburn2, 180);
			if (Has(Trophy.Refractor) && hit.Crit) {
				List<NPC> others = Near(target.Center, 18f, target.whoAmI);
				for (int i = 0; i < Math.Min(2, others.Count); i++) Beam(player, target.Center, others[i].Center, dmg / 2, W5Style.Light);
			}
		}

		public override void OnRelicKill(Player player, NPC target, int damageDone, Projectile proj) => Killed(player, target);

		void Killed(Player player, NPC target) {
			if (V(target).stacks <= 0) return;
			if (Has(Trophy.Matriarch)) player.Heal(3);
			if (Has(Trophy.Herald) && heraldTimer <= 0) { judgmentCooldown = 0; heraldTimer = 180; }
		}

		/// <summary>A minion's (or sentry's) hit on an enemy with Verdict. Called by VerdictNPC.</summary>
		public void MinionModify(Player p, NPC target, Projectile proj, ref NPC.HitModifiers modifiers) {
			if (Has(Trophy.Sovereign)) modifiers.SourceDamage *= 1.08f;
			if (Has(Trophy.Rootwarden) && p.velocity.LengthSquared() < 0.01f) modifiers.SourceDamage *= 1.1f;
			if (Has(Trophy.Lanternkeeper) && Main.rand.NextBool(10)) modifiers.SetCrit();
			if (Has(Trophy.Penumbra) && target.life < target.lifeMax / 4) modifiers.FinalDamage *= 1.3f;
		}

		public void MinionHit(Player p, NPC target, Projectile proj, int stacks) {
			if (p.whoAmI != Main.myPlayer) return;
			int dmg = WeaponDamage(p);
			if (Has(Trophy.Gloomcap) && Main.rand.NextBool(10)) Shot(p, ProjectileID.SporeCloud, target.Center, Vector2.Zero, dmg / 4);
			if (Has(Trophy.Destroyer) && Main.rand.NextBool(10)) Lightning(p, target.Center, dmg / 2, W5Style.Electric);
			if (Has(Trophy.Plantera) && stacks >= MaxStacks && Main.rand.NextBool(5)) Bolt(p, target.Center, target.Center + Main.rand.NextVector2Unit(), dmg / 3, W5Style.Leaf, 1, 8f);
			if (target.life <= 0) Killed(p, target);
		}

		public bool Glows => Has(Trophy.Lanternkeeper);
	}

	/// <summary>Verdict stacks on an enemy.</summary>
	public class VerdictNPC : GlobalNPC
	{
		public int stacks, time, owner = -1;

		public override bool InstancePerEntity => true;

		public override void PostAI(NPC npc) {
			if (time > 0 && --time == 0) stacks = 0;
			if (stacks > 0 && Main.rand.NextBool(Math.Max(2, 12 - stacks * 2))) {
				Dust.NewDustPerfect(npc.Top + new Vector2(Main.rand.NextFloat(-npc.width / 2f, npc.width / 2f), -4f), DustID.GoldFlame, new Vector2(0f, -1f), 0, default, 0.8f).noGravity = true;
			}
			if (stacks > 0 && Lash(Main.LocalPlayer)?.Glows == true) Lighting.AddLight(npc.Center, 0.8f, 0.65f, 0.3f);
		}

		static VerdictLash Lash(Player p) {
			if (p == null || !p.active) return null;
			return p.GetModPlayer<RelicPlayer>().Find(ModContent.ItemType<VerdictLash>()) as VerdictLash;
		}

		static bool Minion(Projectile p) => p.minion || p.sentry || ProjectileID.Sets.MinionShot[p.type] || ProjectileID.Sets.SentryShot[p.type];

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers) {
			if (stacks <= 0 || !Minion(projectile)) return;
			Player p = Main.player[projectile.owner];
			VerdictLash lash = Lash(p);
			if (lash == null) return;
			modifiers.FlatBonusDamage += stacks * lash.TagPerStack * ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
			lash.MinionModify(p, npc, projectile, ref modifiers);
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone) {
			if (stacks <= 0 || !Minion(projectile)) return;
			Player p = Main.player[projectile.owner];
			Lash(p)?.MinionHit(p, npc, projectile, stacks);
		}
	}

	/// <summary>The lash itself (vanilla whip AI).</summary>
	public class VerdictLashWhip : ModProjectile
	{
		public override void SetStaticDefaults() => ProjectileID.Sets.IsAWhip[Type] = true;

		public override void SetDefaults() {
			Projectile.DefaultToWhip();
			Projectile.WhipSettings.Segments = 22;
			Projectile.WhipSettings.RangeMultiplier = 1.25f;
		}

		float Timer => Projectile.ai[0];

		public override void OnSpawn(IEntitySource source) {
			if (Main.player[Projectile.owner].HeldItem.ModItem is VerdictLash lash) Projectile.WhipSettings.RangeMultiplier *= lash.RangeMultiplier;
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {
			Main.player[Projectile.owner].MinionAttackTargetNPC = target.whoAmI;
			Projectile.damage = (int)(Projectile.damage * 0.8f);
		}

		public override bool PreDraw(ref Color lightColor) {
			List<Vector2> list = new List<Vector2>();
			Projectile.FillWhipControlPoints(Projectile, list);
			Texture2D px = TextureAssets.FishingLine.Value;
			Vector2 pos = list[0];
			for (int i = 0; i < list.Count - 1; i++) {
				Vector2 diff = list[i + 1] - list[i];
				Color c = Lighting.GetColor(list[i].ToTileCoordinates(), new Color(255, 210, 120));
				Main.EntitySpriteDraw(px, pos - Main.screenPosition, null, c, diff.ToRotation() - MathHelper.PiOver2, new Vector2(px.Width / 2f, 2f), new Vector2(1f, (diff.Length() + 2f) / px.Height), SpriteEffects.None);
				pos += diff;
			}
			SpriteEffects flip = Projectile.spriteDirection < 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
			Texture2D tex = TextureAssets.Projectile[Type].Value;
			pos = list[0];
			for (int i = 0; i < list.Count - 1; i++) {
				Rectangle frame = new Rectangle(0, 0, 10, 26);
				Vector2 origin = new Vector2(5, 8);
				float scale = 1f;
				if (i == list.Count - 2) {
					frame.Y = 74;
					frame.Height = 18;
					Projectile.GetWhipSettings(Projectile, out float timeToFlyOut, out int _, out float _);
					float t = Timer / timeToFlyOut;
					scale = MathHelper.Lerp(0.5f, 1.5f, Terraria.Utils.GetLerpValue(0.1f, 0.7f, t, true) * Terraria.Utils.GetLerpValue(0.9f, 0.7f, t, true));
				}
				else if (i > 14) { frame.Y = 58; frame.Height = 16; }
				else if (i > 7) { frame.Y = 42; frame.Height = 16; }
				else if (i > 0) { frame.Y = 26; frame.Height = 16; }
				Vector2 diff = list[i + 1] - list[i];
				Color color = Lighting.GetColor(list[i].ToTileCoordinates());
				Main.EntitySpriteDraw(tex, pos - Main.screenPosition, frame, color, diff.ToRotation() - MathHelper.PiOver2, origin, scale, flip);
				pos += diff;
			}
			return false;
		}
	}
}
