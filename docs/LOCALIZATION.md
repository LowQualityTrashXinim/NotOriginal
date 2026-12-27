# Tooltip rules

The house style for every tooltip in this mod, from the Everlasting (Roguelike) rules. New and changed tooltips follow it; older ones are rewritten as they come up.

## Formats
1. **Counter:** `After every Nth attack, for the next Xs:` then `[+] effect`.
2. **Stat:** `+X% melee damage`, `+X defense`, `+X life regeneration per second`.
3. **Condition on the weapon:** `If weapon is magic damage type:` / `If weapon uses ammo:` then `[+] effect`.
4. **Chance:** `Has a 1 in N chance to ...` (or `X% chance`; pick one per tooltip).
5. **On hit:** `Hitting an enemy with X ...` / `Getting hit ...`.
6. **Cooldown:** `... (CD: Xs)` on the line it belongs to. Long cooldowns (10s or more) are also shown as a debuff.
7. **Extra shots:** `Shoot an additional X dealing Y% weapon damage` / `Replace X with Y`.
8. **Timer:** `Every Xs, ...`.

`[+]` lists what a condition gives, `[-]` a drawback.

## Words
- **+X%** is additive with your other bonuses; **xN** is multiplicative (applied on top of everything). Use `x1.25 damage` rather than "25% more damage" when the code multiplies.
- **weapon damage**: the weapon's damage with your bonuses. **the hit's damage**: the damage of the hit that triggered the effect. Accessory damage that is a fixed number says so, or says `(raised by your damage bonuses)` when it scales.
- **Taken damage**: damage received from any source, including your own, but not damage over time.
- Distances in tiles, times in seconds (never ticks or frames), speeds in mph.

## Rules
- A line is at most 76 characters, so it never fills the screen. `python tools/wrap_tooltips.py` breaks longer ones at a good place; a line that goes on in the middle of a sentence starts with 4 spaces. Lines that code builds go through `TextWrap.Wrap`.
- Anything that deals damage states how much.
- The trigger is exact: who, what kind of hit, which health threshold.
- Durations and cooldowns are stated, with when they start.
- Anything used up (mana, ammo, an item) is stated.
- Keys in recipes that aren't used up say so.
