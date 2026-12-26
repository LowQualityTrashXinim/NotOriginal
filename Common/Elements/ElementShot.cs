using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace NotOriginal.Common.Elements
{
	/// <summary>
	/// What an elemental weapon's projectile carries. Only projectiles tagged with <see cref="Set"/> (and what they spawn)
	/// take part in the element system, so no other weapon ever sets off a reaction.
	/// </summary>
	public class ElementShot : GlobalProjectile
	{
		public override bool InstancePerEntity => true;

		public Element element;
		public Attack kind;
		/// <summary>The weapon's damage when the attack was made, for everything it leads to.</summary>
		public int power;
		/// <summary>Item type of the weapon.</summary>
		public int arm;
		/// <summary>Always applies its element (skills and bursts). Other hits do so every 3rd hit or 2.5 seconds per enemy.</summary>
		public bool strong;
		/// <summary>False for reaction damage, which has an element but doesn't put it on enemies.</summary>
		public bool applies = true;

		public ElementShot Set(Element e, Attack k, int power, int arm, bool strong = false, bool applies = true) {
			element = e;
			kind = k;
			this.power = power;
			this.arm = arm;
			this.strong = strong;
			this.applies = applies;
			return this;
		}

		public ElementShot Copy(ElementShot s) => Set(s.element, s.kind, s.power, s.arm, s.strong, s.applies);

		public override void OnSpawn(Projectile projectile, IEntitySource source) {
			if (source is EntitySource_Parent { Entity: Projectile parent } && parent.TryGetGlobalProjectile(out ElementShot s) && s.kind != Attack.None) Copy(s);
		}
	}
}
