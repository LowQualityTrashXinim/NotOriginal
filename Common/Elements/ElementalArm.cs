using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using NotOriginal.Common.Players;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles.Elements;
using NotOriginal.Common.Effects;

namespace NotOriginal.Common.Elements
{
	/// <summary>Fists strike like a melee weapon but deal magic damage.</summary>
	public enum Grip { Sword, Greatsword, Spear, Bow, Tome, Fists }

	/// <summary>
	/// A weapon with an element and a whole kit: a combo (attack), a charged attack (Down + attack), a plunge (Down + attack in
	/// the air, melee only), a skill (right-click) and a burst (its own key). Override what the weapon does differently.
	/// <para>Items hold no state: everything that lasts lives in the player's <see cref="ArmState"/> for this weapon, and
	/// cooldowns keep running while another weapon is out, so elements can be mixed by switching.</para>
	/// </summary>
	public abstract class ElementalArm : ModItem
	{
		public abstract Element Element { get; }
		public abstract Grip Grip { get; }
		/// <summary>5, 4 or 3. More stars mean a bigger kit, not more damage.</summary>
		public virtual int Stars => 5;
		public abstract ArmStyle Style { get; }
		protected abstract int Speed { get; }
		/// <summary>
		/// Every elemental weapon is as strong as an early Hardmode one. The 12 is what an enemy with 24 defense takes off each hit,
		/// so fast and slow weapons really deal the same per second against the enemies of that time.
		/// </summary>
		public static int BaseDamage(int speed) => 12 + (int)System.Math.Round(31f * speed / 18f);
		/// <summary>Seconds.</summary>
		protected abstract float SkillCooldown { get; }
		protected abstract float BurstCooldown { get; }
		/// <summary>Attacks in the combo.</summary>
		public virtual int Combo => 5;
		protected virtual int ChargedMana => 8;
		/// <summary>Charged attacks take this many times as long.</summary>
		protected virtual float ChargedTime => 1.3f;
		/// <summary>For weapons whose charged attacks are quicker at times.</summary>
		protected virtual float ChargedPace(Player p, ArmState s) => ChargedTime;
		protected virtual bool CanPlunge => Melee;
		/// <summary>Turns some of your reactions into their moonlit or starlit versions.</summary>
		public virtual Light Light => Light.None;

		public bool Melee => Grip <= Grip.Spear || Grip == Grip.Fists;
		public bool Heavy => Grip == Grip.Greatsword;

		/// <summary>How much larger its sprite is while swinging. Reach, slash and hitbox go with it.</summary>
		protected virtual float BladeSize => Grip switch { Grip.Sword => 1.6f, Grip.Greatsword => 1.45f, _ => 1f };
		/// <summary>How far from you the slash of a cut flies, in tiles. 0: it doesn't send one.</summary>
		public virtual float SlashTiles => Grip switch { Grip.Sword => 18f, Grip.Greatsword => 16f, _ => 0f };

		public sealed override void SetDefaults() {
			Item.width = Item.height = 40;
			Item.damage = BaseDamage(Speed);
			Item.crit = ArmStyles.Crit(Style);
			Item.DamageType = Grip switch { Grip.Bow => DamageClass.Ranged, Grip.Tome or Grip.Fists => DamageClass.Magic, _ => DamageClass.Melee };
			Item.knockBack = Heavy ? 7f : 4f;
			Item.useTime = Item.useAnimation = Speed;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.noUseGraphic = Melee;
			Item.autoReuse = true;
			Item.shoot = Melee ? ModContent.ProjectileType<ArmSwing>() : ModContent.ProjectileType<ArmBolt>();
			Item.shootSpeed = 12f;
			Item.UseSound = Grip switch { Grip.Bow => SoundID.Item5, Grip.Tome => SoundID.Item20, _ => SoundID.Item1 };
			Item.rare = Stars switch { 5 => ItemRarityID.Orange, 4 => ItemRarityID.LightPurple, _ => ItemRarityID.Blue };
			Item.value = Item.sellPrice(silver: Stars switch { 5 => 500, 4 => 100, _ => 20 });
		}

		public override Vector2? HoldoutOffset() => Grip == Grip.Bow ? new Vector2(-4f, 0f) : null;

		// ------------------------------------------------------------------ using it

		protected static ElementPlayer E(Player p) => p.GetModPlayer<ElementPlayer>();
		protected ArmState S(Player p) => E(p).State(Type);

		public override bool AltFunctionUse(Player player) => true;

		public override bool CanUseItem(Player player) {
			if (E(player).plunging) return false;
			if (player.altFunctionUse == 2) return SkillReady(player, S(player));
			return player.ownedProjectileCounts[ModContent.ProjectileType<ArmSwing>()] == 0;
		}

		/// <summary>Whether right-click does something now (weapons with charges or a second step override it).</summary>
		protected virtual bool SkillReady(Player p, ArmState s) => Charges > 1 ? s.charges < Charges : s.skill <= 0;

		/// <summary>Uses of the skill that can be saved up. Above 1, s.charges counts the ones used.</summary>
		public virtual int Charges => 1;
		public int Recharge(Player p) => Cool(p, SkillCooldown);
		/// <summary>For skills with charges: uses one up.</summary>
		protected void Spend(Player p, ArmState s) {
			if (s.charges++ == 0) s.skill = Recharge(p);
		}

		/// <summary>What its melee attacks look like (pointing up-right).</summary>
		public virtual Texture2D SwingSprite => Terraria.GameContent.TextureAssets.Item[Type].Value;

		static bool Charging(Player p) => p.altFunctionUse != 2 && p.controlDown;

		public override float UseSpeedMultiplier(Player player) => (Charging(player) ? 1f / ChargedPace(player, S(player)) : 1f) * (player.altFunctionUse == 2 ? 1f : Pace(player, S(player)));

		/// <summary>Attack speed multiplier.</summary>
		protected virtual float Pace(Player p, ArmState s) => 1f;

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback) {
			ElementPlayer e = E(player);
			ArmState s = S(player);
			Vector2 aim = Aim(player);
			if (player.altFunctionUse == 2) {
				Fx.Cast(player, ElementInfo.ColorOf(Element), Palette.Of(Element), false, Type);
				Skill(player, s, aim, player.controlDown);
				e.Artifacts.OnSkill();
				return false;
			}
			if (Charging(player) && CanPlunge && player.velocity.Y != 0f && !player.mount.Active) {
				e.Plunge();
				Swing(player, Vector2.UnitY, SwingMode.Plunge, 1f, Attack.Plunge, 240);
				return false;
			}
			if (Charging(player) && (e.freeCharge || FreeCharge(player, s) || player.CheckMana(ChargedMana, true))) {
				e.combo = 0;
				player.manaRegenDelay = (int)player.maxRegenDelay;
				Charged(player, s, aim);
				return false;
			}
			int step = e.combo % Combo;
			e.combo = (step + 1) % Combo;
			e.comboTime = 75;
			Normal(player, s, aim, step);
			return false;
		}

		public virtual void TryBurst(Player p) {
			ArmState s = S(p);
			if (s.burst > 0) return;
			s.burst = Cool(p, BurstCooldown);
			Fx.Cast(p, ElementInfo.ColorOf(Element), Palette.Of(Element), true, Type);
			Fx.Shake(p.Center, 5f);
			Burst(p, s, Aim(p));
			E(p).Artifacts.OnBurst();
		}

		/// <summary>Seconds to ticks, shortened by cooldown reduction (at most 40%).</summary>
		protected static int Cool(Player p, float seconds) => (int)(seconds * 60f * (1f - Math.Min(0.4f, E(p).cooldown)));

		// ------------------------------------------------------------------ the kit

		/// <summary>The element of ordinary attacks: none for melee and bows unless something infuses them.</summary>
		protected virtual Element Infusion(Player p, ArmState s) => Grip is Grip.Tome or Grip.Fists ? Element : Element.None;

		protected virtual void Normal(Player p, ArmState s, Vector2 aim, int step) {
			bool last = step == Combo - 1;
			switch (Grip) {
				case Grip.Bow:
					Bolt(p, p.MountedCenter + aim * 20f, aim * 14f, last ? 1.3f : 1f, Attack.Normal, Infusion(p, s), Look.Arrow, Fly.Arrow);
					break;
				case Grip.Spear:
					Swing(p, aim, step % 3 == 2 ? SwingMode.Down : last ? SwingMode.Spin : SwingMode.Thrust, last ? 1.3f : 1f, Attack.Normal);
					break;
				case Grip.Fists:
					Swing(p, aim, last ? SwingMode.Up : SwingMode.Thrust, last ? 1.5f : 1f, Attack.Normal);
					break;
				default:
					Swing(p, aim, last && !Heavy ? SwingMode.Thrust : step % 2 == 0 ? SwingMode.Down : SwingMode.Up, last ? 1.4f : 1f, Attack.Normal);
					break;
			}
		}

		protected virtual bool FreeCharge(Player p, ArmState s) => false;

		protected virtual void Charged(Player p, ArmState s, Vector2 aim) {
			if (Grip == Grip.Bow) Bolt(p, p.MountedCenter + aim * 20f, aim * 19f, 2.2f, Attack.Charged, Element, Look.Arrow, Fly.Straight, pierce: 2, strong: true);
			else Swing(p, aim, Heavy ? SwingMode.Spin : SwingMode.Down, 1.6f, Attack.Charged);
		}

		/// <summary>Right-click. Set s.skill to start the cooldown.</summary>
		protected abstract void Skill(Player p, ArmState s, Vector2 aim, bool down);
		protected abstract void Burst(Player p, ArmState s, Vector2 aim);

		/// <summary>A plunge hits the ground.</summary>
		public virtual void Land(Player p) => Slam(p, 6f, 2f);

		protected void Slam(Player p, float tiles, float mult) {
			Blast(p, p.Bottom, tiles, mult, Attack.Plunge, Infusion(p, S(p)), 8f);
			Main.instance.CameraModifiers.Add(new Terraria.Graphics.CameraModifiers.PunchCameraModifier(p.Bottom, Vector2.UnitY, 5f, 8f, 14, 800f, "Plunge"));
		}

		/// <summary>What it saves up, shown under you while held: pips up to 7, a bar with a number above that. A max of 0 hides it.</summary>
		public virtual (int now, int max) Gauge(Player p, ArmState s) => (0, 0);

		/// <summary>You just took it out, after this many seconds without it.</summary>
		public virtual void SwitchedIn(Player p, ArmState s, float away) { }
		/// <summary>You just switched to something else.</summary>
		public virtual void SwitchedOut(Player p, ArmState s) { }
		/// <summary>Every tick while held, after equipment.</summary>
		public virtual void HoldArm(Player p, ArmState s) { }
		public virtual void StanceEnd(Player p, ArmState s) { }
		/// <summary>Hit while holding it.</summary>
		public virtual void OnHurt(Player p, ArmState s, Player.HurtInfo info) { }
		/// <summary>A shield from an elemental weapon took a hit while holding it.</summary>
		public virtual void OnAbsorb(Player p, ArmState s, int damage) { }
		/// <summary>About to die while holding it: true if it saves you.</summary>
		public virtual bool LastChance(Player p, ArmState s) => false;
		// These three also run for attacks still out after you switch weapons. p's held item may be another one, so use the shot's own power.
		public virtual void ModifyArmHit(Player p, NPC target, ElementShot shot, ref NPC.HitModifiers m) { }
		public virtual void OnArmHit(Player p, NPC target, ElementShot shot, NPC.HitInfo hit, int damage) { }
		public virtual void OnReaction(Player p, Reaction r, Element with, NPC target, ElementShot shot) { }
		/// <summary>Any reaction you cause, with whichever weapon.</summary>
		public virtual void AnyReaction(Player p, ArmState s, Reaction r, Element with, NPC target) { }
		/// <summary>You picked up a crystal shard.</summary>
		public virtual void OnShard(Player p, ArmState s) { }

		// ------------------------------------------------------------------ helpers

		protected static Vector2 Aim(Player p) => (Main.MouseWorld - p.MountedCenter).SafeNormalize(Vector2.UnitX * p.direction);
		protected static bool Mine(Player p) => p.whoAmI == Main.myPlayer;
		protected static bool Boss(NPC n) => n.boss || NPCID.Sets.ShouldBeCountedAsBoss[n.type];
		protected static List<NPC> Near(Vector2 at, float tiles, int except = -1) => SpellGearPlayer.Near(at, tiles, except);
		protected int Power(Player p) => p.GetWeaponDamage(p.HeldItem.type == Type ? p.HeldItem : Item);
		IEntitySource Src(Player p) => p.HeldItem.type == Type ? p.GetSource_ItemUse(p.HeldItem, "Arm") : p.GetSource_Misc("Element");

		/// <summary>The cursor, at most this many tiles away.</summary>
		protected static Vector2 Cursor(Player p, float tiles) {
			Vector2 off = Main.MouseWorld - p.Center;
			return off.Length() <= tiles * 16f ? Main.MouseWorld : p.Center + off.SafeNormalize(Vector2.Zero) * tiles * 16f;
		}

		protected void Swing(Player p, Vector2 aim, SwingMode mode, float mult, Attack kind, int time = 0, float reach = 1f, Element? element = null, bool strong = false) {
			int power = Power(p);
			Projectile s = Projectile.NewProjectileDirect(Src(p), p.MountedCenter, aim, ModContent.ProjectileType<ArmSwing>(), Math.Max(1, (int)(power * mult)), Item.knockBack, p.whoAmI,
				(int)mode, time > 0 ? time : Math.Max(8, p.itemAnimationMax), Math.Min(2.2f, reach * BladeSize) * p.GetAdjustedItemScale(p.HeldItem));
			s.DamageType = Item.DamageType;
			s.GetGlobalProjectile<ElementShot>().Set(element ?? Infusion(p, S(p)), kind, power, Type, strong);
		}

		protected ArmBolt Bolt(Player p, Vector2 from, Vector2 velocity, float mult, Attack kind, Element element, Look look, Fly fly = Fly.Straight, float burst = 0f, float burstMult = 1f, int pierce = 1, bool strong = false) {
			int power = Power(p);
			Projectile s = Projectile.NewProjectileDirect(Src(p), from, velocity, ModContent.ProjectileType<ArmBolt>(), Math.Max(1, (int)(power * mult)), Item.knockBack, p.whoAmI, (int)look, (int)fly, burst);
			s.DamageType = Item.DamageType;
			s.penetrate = pierce;
			s.GetGlobalProjectile<ElementShot>().Set(element, kind, power, Type, strong);
			ArmBolt b = (ArmBolt)s.ModProjectile;
			b.burstMult = burstMult;
			return b;
		}

		protected Projectile Blast(Player p, Vector2 at, float tiles, float mult, Attack kind, Element element, float knockback = 4f) {
			int power = Power(p);
			Projectile b = W5.Burst(Src(p), at, tiles * 16f, Math.Max(1, (int)(power * mult)), knockback, p.whoAmI, ElementInfo.StyleOf(element), Item.DamageType);
			b.GetGlobalProjectile<ElementShot>().Set(element, kind, power, Type, true);
			return b;
		}

		/// <summary>Puts one of the things in Content/Projectiles/Elements into the world. mult is its contact damage, if it has any.</summary>
		protected T Summon<T>(Player p, Vector2 at, Vector2 velocity, float mult, Attack kind, Element? element = null, bool one = true) where T : ArmEntity {
			int type = ModContent.ProjectileType<T>(), power = Power(p);
			if (one) foreach (Projectile old in Main.ActiveProjectiles) if (old.type == type && old.owner == p.whoAmI) old.Kill();
			Projectile s = Projectile.NewProjectileDirect(p.GetSource_Misc("Element"), at, velocity, type, Math.Max(1, (int)(power * mult)), 3f, p.whoAmI);
			s.DamageType = Item.DamageType;
			s.GetGlobalProjectile<ElementShot>().Set(element ?? Element, kind, power, Type, true);
			return (T)s.ModProjectile;
		}

		protected static T Find<T>(Player p) where T : ModProjectile {
			foreach (Projectile o in Main.ActiveProjectiles) if (o.owner == p.whoAmI && o.ModProjectile is T t) return t;
			return null;
		}

		/// <summary>Whether constellation n (1 to 6) is on. 3 and 5 only raise skill and burst damage, which happens by itself.</summary>
		protected bool C(Player p, int n) => E(p).Star(Type, n);

		/// <summary>Makes an enemy take 25% more damage of one element.</summary>
		protected static void Weaken(NPC n, Element e, int ticks) {
			ElementNPC k = ElementNPC.Of(n);
			k.weak = e;
			k.weakTime = ticks;
		}

		protected static void Mana(Player p, int amount) => p.statMana = Math.Min(p.statManaMax2, p.statMana + amount);
		protected static void Cut(ref int cooldown, float seconds) {
			// Never quite to 0 here: the last tick is what gives a charge back.
			if (cooldown > 1) cooldown = Math.Max(1, cooldown - (int)(seconds * 60f));
		}

		/// <summary>One tick of floating: Up, Down and Jump steer.</summary>
		protected static void Hover(Player p, float speed = 6f) {
			p.gravity = 0f;
			p.noFallDmg = true;
			p.fallStart = (int)(p.position.Y / 16f);
			float want = p.controlUp || p.controlJump ? -speed : p.controlDown ? speed : 0f;
			p.velocity.Y = MathHelper.Lerp(p.velocity.Y, want, 0.18f);
			p.moveSpeed += 0.3f;
			p.runAcceleration *= 1.6f;
		}

		/// <summary>Coming down from it without a hard landing.</summary>
		protected static void Alight(Player p) {
			p.fallStart = (int)(p.position.Y / 16f);
			p.AddBuff(BuffID.Featherfall, 90);
		}

		/// <summary>One of the four elements found on enemies nearby, or another one if there is none.</summary>
		protected static Element Found(Vector2 at, float tiles, Element otherwise) {
			foreach (NPC n in Near(at, tiles)) {
				Element e = ElementNPC.Of(n).aura;
				if (e is Element.Fire or Element.Water or Element.Ice or Element.Lightning) return e;
			}
			return otherwise;
		}

		/// <summary>Drags ordinary enemies toward a point.</summary>
		public static void Pull(Vector2 to, float tiles, float speed) {
			foreach (NPC n in Near(to, tiles)) {
				if (!Boss(n) && n.knockBackResist > 0f) n.velocity = Vector2.Lerp(n.velocity, (to - n.Center).SafeNormalize(Vector2.Zero) * speed, 0.35f);
			}
		}

		/// <summary>Throws ordinary enemies up.</summary>
		protected static void Launch(Vector2 at, float tiles, float speed) {
			foreach (NPC n in Near(at, tiles)) if (!Boss(n) && n.knockBackResist > 0f) n.velocity.Y = -speed;
		}

		protected static void Later(Player p, int ticks, Action act) => Arms.Later(p, ticks, act);
		protected static void Sound(SoundStyle s, Vector2 at) => SoundEngine.PlaySound(s, at);

		// ------------------------------------------------------------------ breaking spares

		/// <summary>Gilded Dust from breaking it.</summary>
		int Worth => Stars switch { 5 => 40, 4 => 10, _ => 3 };

		/// <summary>5 stars are too rare to lose by accident: only a second copy can be broken.</summary>
		bool Spare => !Item.favorited && (Stars < 5 || Main.LocalPlayer.CountItem(Type, 2) >= 2);

		// The same as artifacts: Ctrl + right-click, and never a favorited one.
		public override bool CanRightClick() => Spare && Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftControl);

		public override void RightClick(Player player) {
			player.QuickSpawnItem(player.GetSource_OpenItem(Type), ModContent.ItemType<Content.Items.Artifacts.GildedDust>(), Worth);
			SoundEngine.PlaySound(SoundID.Shatter);
		}

		// ------------------------------------------------------------------ tooltip

		/// <summary>One line with the six partner items, or what each one does while Shift is held.</summary>
		void AddStars(List<TooltipLine> tooltips) {
			if (!Constellations.Table.TryGetValue(Type, out int[] partners)) return;
			ElementPlayer e = E(Main.LocalPlayer);
			Color on = new(255, 210, 120), off = new(130, 130, 140);
			bool shift = Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftShift);
			string row = "";
			int count = 0;
			for (int n = 1; n <= 6; n++) {
				bool active = e.Star(Type, n);
				if (active) count++;
				row += $"[i:{partners[n - 1]}] ";
				if (!shift) continue;
				string text = Language.GetTextValue(n switch { 3 => "Mods.NotOriginal.Elements.StarSkill", 5 => "Mods.NotOriginal.Elements.StarBurst", _ => $"Mods.NotOriginal.Items.{Name}.C{n}" });
				tooltips.Add(new TooltipLine(Mod, "Star" + n, TextWrap.Wrap(Language.GetTextValue("Mods.NotOriginal.Elements.Star", n, partners[n - 1], Lang.GetItemNameValue(partners[n - 1]), text))) { OverrideColor = active ? on : off });
			}
			if (!shift) tooltips.Add(new TooltipLine(Mod, "Stars", Language.GetTextValue("Mods.NotOriginal.Elements.Stars", count, row)) { OverrideColor = count > 0 ? on : off });
		}

		public override void ModifyTooltips(List<TooltipLine> tooltips) {
			var keys = ElementPlayer.BurstKey?.GetAssignedKeys();
			string key = keys is { Count: > 0 } ? keys[0] : Language.GetTextValue("Mods.NotOriginal.Elements.Unbound");
			foreach (TooltipLine line in tooltips) if (line.Mod == "Terraria" && line.Name.StartsWith("Tooltip")) line.Text = line.Text.Replace("<burst>", key);
			if (Light != Light.None) tooltips.Insert(1, new TooltipLine(Mod, "Light", TextWrap.Wrap(Language.GetTextValue("Mods.NotOriginal.Elements." + Light + "light"))) { OverrideColor = Light == Light.Moon ? new Color(190, 200, 255) : new Color(170, 240, 255) });
			AddStars(tooltips);
			string grip = Language.GetTextValue("Mods.NotOriginal.Elements.Grip." + Grip);
			string kind = Element == Element.None ? grip : Language.GetTextValue("Mods.NotOriginal.Elements.Arm", ElementInfo.Name(Element), grip);
			tooltips.Insert(1, new TooltipLine(Mod, "Element", Language.GetTextValue("Mods.NotOriginal.Elements.Stars" + Stars, kind)) { OverrideColor = ElementInfo.ColorOf(Element) });
			tooltips.Insert(2, new TooltipLine(Mod, "Style", ArmStyles.Describe(Style)) { OverrideColor = new Color(200, 200, 215) });
			string N(float v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
			tooltips.Insert(3, new TooltipLine(Mod, "Growth", Language.GetTextValue("Mods.NotOriginal.Elements.Growth" + Stars, N(ArmGrowth.Now(Stars)), N(ArmGrowth.Most(Stars)))) { OverrideColor = new Color(170, 230, 170) });
			if (SlashTiles > 0f) tooltips.Insert(3, new TooltipLine(Mod, "Slash", TextWrap.Wrap(Language.GetTextValue("Mods.NotOriginal.Elements.Slash", (int)SlashTiles, (int)Math.Round(ArmWave.Share * 100f)))) { OverrideColor = new Color(200, 200, 215) });
			if (Spare && Main.LocalPlayer.HasItem(Type)) tooltips.Add(new TooltipLine(Mod, "Break", Language.GetTextValue("Mods.NotOriginal.Elements.Break", Worth)) { OverrideColor = new Color(130, 130, 140) });
		}
	}
}
