# dnd-battler

A C# program that simulates battles between D&D characters in a style similar to Pokémon battles.

All types are in the `DndBattler` namespace.

## Dice

The `Dice` record represents a die with a number of sides and a default modifier.

```csharp
Dice d20 = new Dice(20, 0);
Dice sword = new Dice(8, 3); // a d8 that adds 3 by default
```

### `Roll()`

Rolls the die and applies its default modifier.

```csharp
int result = sword.Roll(); // 1d8 + 3
```

### `Roll(int mod)`

Rolls the die and applies the given modifier instead of the default one.

```csharp
int result = sword.Roll(5); // 1d8 + 5
```