using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NotOriginal.Common.Global;
using NotOriginal.Common.GlobalProjectiles;
using NotOriginal.Common.Players;

namespace NotOriginal.Common.Templates
{
	/// <summary>
	/// A glyph: an accessory that inscribes a behaviour onto every shot of the weapon you hold, using
	/// <see cref="ProjectileAIModify"/> from the stat system. Only one glyph works at a time.
	/// </summary>
	public abstract class Glyph : ModItem
	{
		/// <summary>Multiplies the damage of eligible weapons (see <see cref="GlyphPlayer.Eligible"/>).</summary>
		public virtual float DamageMult => 1f;
		protected virtual int Rarity => ItemRarityID.Orange;

		/// <summary>Adds this glyph's modifiers to a freshly fired projectile.</summary>
		public abstract void Inscribe(Projectile projectile);

		protected static void Add<T>(Projectile projectile) where T : ProjectileAIModify {
			RoguelikeGlobalProjectile.Add_projectileAImodify(ProjectileAIModify.Get_ModifyType<T>(), ref projectile);
		}

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = Rarity;
			Item.value = Item.sellPrice(gold: 2);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			GlyphPlayer g = player.GetModPlayer<GlyphPlayer>();
			g.glyph ??= this;
		}

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
			!(equippedItem.ModItem is Glyph && incomingItem.ModItem is Glyph);
	}

	/// <summary>A splitter: makes the held weapon fire extra copies of its shots (stat system shoot requests). One at a time.</summary>
	public abstract class Splitter : ModItem
	{
		public abstract float DamageMult { get; }
		public abstract void Request(PlayerStatsHandle stats);

		public override void SetDefaults() {
			Item.width = 26;
			Item.height = 26;
			Item.accessory = true;
			Item.rare = ItemRarityID.LightRed;
			Item.value = Item.sellPrice(gold: 4);
		}

		public override void UpdateAccessory(Player player, bool hideVisual) {
			GlyphPlayer g = player.GetModPlayer<GlyphPlayer>();
			g.splitter ??= this;
		}

		public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem, Player player) =>
			!(equippedItem.ModItem is Splitter && incomingItem.ModItem is Splitter);
	}
}
