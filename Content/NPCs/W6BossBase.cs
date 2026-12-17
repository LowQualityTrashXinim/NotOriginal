using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Systems;
using NotOriginal.Common.Utilities;
using NotOriginal.Content.Projectiles.Hostile;

namespace NotOriginal.Content.NPCs
{
	/// <summary>
	/// Shared setup for the ten wave 6 bosses: loot, treasure bag, defeated flag, bestiary and dialogue.
	/// Each boss supplies its numbers and attacks.
	/// </summary>
	public abstract class W6BossBase : BossBase
	{
		protected abstract W6Boss BossId { get; }
		protected abstract int MaterialType { get; }
		protected virtual int MaterialMin => 18;
		protected virtual int MaterialMax => 26;
		protected abstract int[] Weapons { get; }
		protected abstract int BagType { get; }
		protected abstract int TrophyType { get; }
		protected virtual int HealPotion => ItemID.HealingPotion;
		protected virtual IBestiaryInfoElement Biome => BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface;
		/// <summary>Colour of the boss's dialogue lines (null = no dialogue).</summary>
		protected virtual Color? DialogueColor => null;

		public override void SetStaticDefaults() {
			NPCID.Sets.MPAllowedEnemies[Type] = true;
			NPCID.Sets.BossBestiaryPriority.Add(Type);
			NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Confused] = true;
		}

		/// <summary>Common defaults for a flying boss. Call from SetDefaults, then set size and stats.</summary>
		protected void BossDefaults(int life, int defense, int damage, int music, int valueGold) {
			NPC.lifeMax = life;
			NPC.defense = defense;
			NPC.damage = damage;
			NPC.knockBackResist = 0f;
			NPC.noGravity = true;
			NPC.noTileCollide = true;
			NPC.boss = true;
			NPC.npcSlots = 12f;
			NPC.aiStyle = -1;
			NPC.value = Item.buyPrice(gold: valueGold);
			NPC.HitSound = SoundID.NPCHit1;
			NPC.DeathSound = SoundID.NPCDeath1;
			if (!Main.dedServ) {
				Music = music;
			}
		}

		public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry) {
			bestiaryEntry.Info.AddRange(new List<IBestiaryInfoElement> {
				Biome,
				new FlavorTextBestiaryInfoElement("Mods.NotOriginal.Bestiary." + Name),
			});
		}

		public override void ModifyNPCLoot(NPCLoot npcLoot) {
			npcLoot.Add(ItemDropRule.Common(TrophyType, 10));
			npcLoot.Add(ItemDropRule.BossBag(BagType));
			LeadingConditionRule notExpert = new LeadingConditionRule(new Conditions.NotExpert());
			notExpert.OnSuccess(ItemDropRule.Common(MaterialType, 1, MaterialMin, MaterialMax));
			notExpert.OnSuccess(ItemDropRule.OneFromOptions(1, Weapons));
			npcLoot.Add(notExpert);
		}

		public override void BossLoot(ref int potionType) {
			potionType = HealPotion;
		}

		public override void OnKill() {
			if (DialogueColor.HasValue) {
				BossText.Say($"Mods.NotOriginal.NPCs.{Name}.Dialogue.Death", DialogueColor.Value);
			}
			Wave6Downed.Mark(BossId);
		}

		protected void Say(string key) {
			if (DialogueColor.HasValue && IsServer) {
				BossText.Say($"Mods.NotOriginal.NPCs.{Name}.Dialogue.{key}", DialogueColor.Value);
			}
		}

		/// <summary>Fires a ring of <paramref name="count"/> bolts.</summary>
		protected void Ring(Vector2 from, int count, float speed, int damage, int color, float offset = 0f, int behaviour = 0, bool shards = false) {
			int type = shards ? ModContent.ProjectileType<HShard>() : ModContent.ProjectileType<HOrb>();
			for (int i = 0; i < count; i++) {
				Shoot(from, (offset + MathHelper.TwoPi * i / count).ToRotationVector2() * speed, type, damage, color, behaviour);
			}
		}

		/// <summary>Fires a fan of bolts at a point.</summary>
		protected void Fan(Vector2 from, Vector2 at, int count, float spread, float speed, int damage, int color, int behaviour = 0, bool shards = true) {
			int type = shards ? ModContent.ProjectileType<HShard>() : ModContent.ProjectileType<HOrb>();
			float baseAngle = (at - from).ToRotation();
			for (int i = 0; i < count; i++) {
				float a = count == 1 ? baseAngle : baseAngle - spread / 2f + spread * i / (count - 1);
				Shoot(from, a.ToRotationVector2() * speed, type, damage, color, behaviour);
			}
		}

		protected void Beam(Vector2 from, float angle, int damage, int color, float turnSpeed = 0f, bool follow = false, float length = 0f) {
			Shoot(from, new Vector2(turnSpeed, length), ModContent.ProjectileType<HBeam>(), damage, angle, color, follow ? NPC.whoAmI + 1 : 0);
		}

		protected void Zone(Vector2 at, float radius, int delay, int damage, int color) {
			Shoot(at, Vector2.Zero, ModContent.ProjectileType<HZone>(), damage, color, radius, delay);
		}

		protected void Falling(Vector2 at, int warning, int damage, int color) {
			Shoot(at, Vector2.Zero, ModContent.ProjectileType<HFalling>(), damage, color, warning);
		}

		protected void ShockRing(Vector2 at, float growth, float maxRadius, int damage, int color) {
			Shoot(at, Vector2.Zero, ModContent.ProjectileType<HRing>(), damage, color, growth, maxRadius);
		}

		protected void GroundWave(Vector2 at, float speed, int damage, int color) {
			Shoot(at, new Vector2(speed, 0), ModContent.ProjectileType<HWave>(), damage, color);
		}

		public override void FindFrame(int frameHeight) {
			if (++NPC.frameCounter >= 6) {
				NPC.frameCounter = 0;
				NPC.frame.Y = (NPC.frame.Y + frameHeight) % (frameHeight * Math.Max(1, Main.npcFrameCount[Type]));
			}
		}
	}

	/// <summary>Treasure bag base for wave 6 bosses.</summary>
	public abstract class W6Bag : ModItem
	{
		protected abstract int BossType { get; }
		protected abstract int MaterialType { get; }
		protected abstract int[] Weapons { get; }
		protected abstract int ExpertItem { get; }

		public override void SetStaticDefaults() {
			ItemID.Sets.BossBag[Type] = true;
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.width = 24;
			Item.height = 24;
			Item.rare = ItemRarityID.Purple;
			Item.expert = true;
		}

		public override bool CanRightClick() => true;

		public override void ModifyItemLoot(ItemLoot itemLoot) {
			itemLoot.Add(ItemDropRule.Common(MaterialType, 1, 24, 32));
			itemLoot.Add(ItemDropRule.OneFromOptionsNotScalingWithLuck(1, Weapons));
			itemLoot.Add(ItemDropRule.Common(ExpertItem));
			itemLoot.Add(ItemDropRule.CoinsBasedOnNPCValue(BossType));
		}
	}

	/// <summary>Trophy item base for wave 6 bosses.</summary>
	public abstract class W6TrophyItem : ModItem
	{
		protected abstract int TileType { get; }

		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(TileType);
			Item.width = 32;
			Item.height = 32;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(gold: 1);
		}
	}
}
