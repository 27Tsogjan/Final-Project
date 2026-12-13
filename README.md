# Vengeance — Game Project

## Overview

**Vengeance** is a Unity-based game developed in C#. It features player combat, enemy encounters, inventory and equipment management, boss battles, and story progression.

Players explore the game world, fight enemies, collect items, upgrade their equipment, complete objectives, and progress through the mid-boss and final-boss encounters.

## Game Features

- **Combat System:** Player attacks, blocking, dodging, and enemy melee and ranged attacks.
- **Health System:** Tracks player health, incoming damage, healing, and health regeneration.
- **Inventory System:** Categorized inventory for Items, Food, Equipment, Monster Drops, and Key Items.
- **Equipment System:** Head, chest, shield, and weapon equipment that can provide Health and Attack bonuses.
- **Shop System:** A buy-only shop with categorized, predetermined stock.
- **Enemy Encounters:** Basic and elite enemies with different combat behaviors.
- **Boss Encounters:** Mid-boss and final-boss battles.
- **Monster Drops:** Enemies can drop monster materials, food, and recovery items.
- **Room-Clear Rewards:** Cleared rooms can award randomized gold and optional item rewards, with a configurable notification.
- **Story Progression:** Progress through the forest, castle, and boss encounters.
- **Objective Tracking:** Displays objectives as the player progresses.
- **Audio System:** Background music and sound effects.
- **Menu System:** Character selection, pause, game-over, and victory screens.

## Game Controls
| Key | Action |
|---|---|
| W / A / S / D | Move the character |
| ↑ / ← / ↓ / → | Move the character |
| Space | Attack |
| R | Block |
| Q | Dodge |
| I | Open / Close Inventory |
| U | Open / Close Shop |
| Esc | Open / Close Pause Menu |

### Inventory
The inventory is divided into five categories:

- **Items:** General usable items.
- **Food:** Food and consumables.
- **Equipment:** Weapons and armor.
- **Monster Drops:** Materials and loot obtained from enemies.
- **Key Items:** Important quest and progression items.

Selecting an item displays its icon, name, description, and quantity. Available actions depend on the selected category.

| Category | Use | Equip | Sell |
|---|---|---|---|
| Items | Yes | No | Yes |
| Food | Yes | No | Yes |
| Equipment | No | Yes | Yes |
| Monster Drops | No | No | Yes |
| Key Items | No | No | No |

## Equipment System

Equipment can be assigned to four slots:

- **Head:** Hats
- **Chest:** Armor
- **Shield:** Shields
- **Weapon:** Bows or swords

Equipped items can provide bonuses to:

- Health
- Attack

## Shop System

The shop is a buy-only system that operates independently of the Pause Menu.

- Players access the shop through its designated trigger area.
- Shop stock is predetermined rather than randomized.
- Items are organized into categories for browsing.
- Players can purchase available items and equipment using gold.
- Selling items is handled through the inventory, not the shop.

## Monster Drops

Enemies can drop items when defeated. Drops can include monster materials, valuables, food, and recovery items.

The existing monster drop item pool includes:

### Monster Materials and Valuables

- Bone
- Feather
- Gear
- Monster Egg
- Monster Eye
- Monster Meat
- Rune Stone
- Skull
- Slime Gel

### Food and Consumables

- Apple
- Beer
- Bread
- Cheese
- Egg
- Fish Steak
- Green Apple
- Meat
- Mushroom
- Wine

### Recovery Items

- Small Health Potion
- Medium Health Potion
- Large Health Potion
- Small Regen Potion
- Medium Regen Potion
- Large Regen Potion

Not every food or recovery item needs to be available as an enemy drop. The items available from enemies can vary depending on the enemy type.

### Recovery Item Effects

**Health Potions**

- **Small Health Potion:** Restores a small amount of player health immediately.
- **Medium Health Potion:** Restores a moderate amount of player health immediately.
- **Large Health Potion:** Restores a large amount of player health immediately.

**Regeneration Potions**

- **Small Regen Potion:** Gradually restores a small amount of player health over time.
- **Medium Regen Potion:** Gradually restores a moderate amount of player health over time.
- **Large Regen Potion:** Gradually restores a large amount of player health over time.

The exact health amounts and regeneration durations depend on the implemented potion values.

### Drop Table Information

Each enemy can have its own predetermined drop table, with different possible items and drop chances.

**Drop-table note:** Exact drop percentages and the assignment of individual drops to each enemy have not yet been finalized. These details should be added after the drop tables have been finalized and implemented, rather than documenting proposed values as existing game behavior.

The Demon Lord does not require an item drop because defeating the final boss ends the game.

## Room-Clear Rewards and Notifications

When a room's enemies have all been defeated, the room can award a randomized amount of gold. The gold range is configured on the room's `Room` component using `minGoldReward` and `maxGoldReward`.

Rooms can also have an optional item reward:

- `possibleRewardItems` defines the items that can be awarded.
- `itemRewardChance` sets the percentage chance of receiving an item.
- `minItemQuantity` and `maxItemQuantity` set the quantity range.
- Items that cannot be added to the inventory are excluded from the available reward choices.

After the enemies are defeated, the room waits briefly before giving the reward. The room-clear notification can display a custom message and the amount of gold earned. The notification panel pauses gameplay until the player presses its **Okay** button, then restores the previous time scale.

Notification settings are configured per room in the `Room` component:

- `disableClearNotification` disables the notification for that room (for example, the Demon Lord room).
- `clearNotificationMessage` sets the message for that room.

The notification UI is managed by `RewardNotification.cs`. Its component GameObject must remain active; only the notification panel should start inactive. Assign the panel, message text, and Okay button in the Inspector.

## Scene Structure

The project uses six scenes in the following build order:

| Build Index | Scene |
|---|---|
| 0 | Title |
| 1 | Character Select |
| 2 | Forest Area |
| 3 | Game Over |
| 4 | Win |
| 5 | Castle Area |

## Main Scripts

### Game Management

- `GameManager.cs` — Manages game state, story progression, game-over conditions, and victory.
- `MenuManager.cs` — Handles menu navigation.
- `PauseMenu.cs` — Handles pausing and pause-menu actions.
- `GameOverScreen.cs` — Handles the game-over screen.
- `WinScreen.cs` — Handles the victory screen.
- `SoundManager.cs` — Manages audio playback.

### Player Systems

- `PlayerHealth.cs` — Manages player health, damage, healing, and health bonuses from equipment.
- `PlayerMovement.cs` — Controls player movement.
- `Evade.cs` — Handles the player's evade ability.
- `Block.cs` — Handles blocking.
- `Attack.cs` — Handles player attacks.
- `CharacterSelection.cs` — Handles character selection.

### Inventory and Equipment

- `Inventory.cs` — Manages inventory items, equipment, gold, and equipment bonuses.
- `InventoryToggle.cs` — Controls the inventory interface, category navigation, item selection, and available actions.
- `InventoryItem.cs` — Handles individual inventory items and health potion usage.
- `InventorySlot.cs` — Handles inventory slot display and interactions.
- `EquipmentPoints.cs` — Provides equipment attachment points.
- `Item.cs` — Defines item data and categories.
- `RewardNotification.cs` — Displays the room-clear reward message and handles pausing until the player presses Okay.

### Shop System

- `OpenShop.cs` — Handles shop access through its designated trigger area.
- `ShopSlot.cs` — Handles individual selectable shop items.


### Enemies and Combat

- `Enemy.cs` — Shared enemy behavior.
- `EnemyMeleeCombat.cs` — Handles enemy melee combat.
- `EnemyRangedCombat.cs` — Handles enemy ranged attacks.
- `BasicMeleeMonster.cs` — Basic melee enemy behavior.
- `BasicRangedMonster.cs` — Basic ranged enemy behavior.
- `EliteMeleeMonster.cs` — Elite melee enemy behavior.
- `EliteRangedMonster.cs` — Elite ranged enemy behavior.
- `EnemyProjectile.cs` — Handles enemy projectiles.
- `AcidEffect.cs` — Handles the acid effect.
- `MonsterGrenade.cs` — Handles the monster grenade attack.
- `MidbossCombat.cs` — Handles mid-boss combat.
- `FinalBossCombat.cs` — Handles final-boss combat
- `FinalBoss.cs` — Handles final-boss behavior.

### World and Story Progression

- `MidBoss.cs` — Handles mid-boss defeat and the boss-key reward.
- `Room.cs` — Handles room spawning, waits for enemies to be defeated, and awards room-clear rewards.
- `RoomManager.cs` — Manages room progression and room loading.
- `Door.cs` — Handles door interactions and key requirements.
- `Collectible.cs` — Handles collectible items.
- `ObjectiveTracker.cs` — Displays and updates objectives.
- `DialogueManager.cs` — Handles dialogue.
- `FeedbackNotification.cs` — Displays gameplay feedback notifications.

## Enemy Information

The dungeon contains several enemy types with different difficulty levels, combat behaviors, and gold rewards.

### Regular Enemies

| Enemy | Type | Description | Gold Reward |
|---|---|---|---:|
| Chort | Elite ranged enemy | More challenging enemy with stronger stats | 10 |
| Goblin | Basic melee enemy | Attacks the player at close range | 3 |
| Ice Zombie | Basic ranged enemy | Attacks the player from a distance | 6 |
| Imp | Basic melee enemy | Attacks the player at close range | 3 |
| Ogre | Elite melee enemy | More challenging melee enemy | 10 |
| Sludge | Basic ranged enemy | Attacks the player from a distance | 4 |

### Special Enemies

| Enemy | Description | Gold Reward |
|---|---|---:|
| Mimic | Treasure chest monster | 50 |

### Bosses

| Enemy | Description | Gold Reward |
|---|---|---:|
| Mid-Boss | Major encounter with increased difficulty, drops key to boss room | 50 |
| Demon Lord | Final boss; defeating it ends the game | 100 |

### Gold Rewards

Players earn gold by defeating enemies. Gold can be used to purchase equipment and items from the shop.
*Note: Gold rewards are initial balancing values and may change during development.*

## Story Progression

The main progression sequence is:

1. Travel through the forest (combat tutorial)
2. Defeat demons outside the Castle (combat tutorial)
3. Enter the castle and defeat the mid-boss.
4. Obtain the Boss Room Key.
5. Use the key to access the final-boss area.
6. Defeat the final boss.
7. Complete the game and reach the victory screen.

If the player's inventory is full when the mid-boss is defeated, the boss-key reward remains pending. The game attempts to award the key again after the player uses a health potion and frees an inventory slot.

## Audio

The game uses background music and sound effects throughout gameplay.

Audio includes:

- Main menu music
- Exploration music
- Game-over music
- Victory music
- Button click sounds
- Inventory equip and unequip sounds
- Shop opening and closing sounds
- Enemy and boss attack sounds

## Development Information

- **Developers:** Rachel Lutsky and Janice Tsobge
- **Game Engine:** Unity
- **Programming Language:** C#
- **Project Type:** 3D game using pixel art with UI-based inventory and menu systems

### Original Work
- **Inventory UI:** Designed and implemented by Rachel Lutsky.
- **Shop UI:** Designed and implemented by Rachel Lutsky.

## Asset Credits

The following third-party assets were used in the development of Vengeance:

| Category | Asset | Creator |
|---|---|---|
| Character & enemy sprites | [Dungeon Tileset II](https://0x72.itch.io/dungeontileset-ii) | 0x72 |
| Dungeon assets | [Dungeon Tileset II](https://0x72.itch.io/dungeontileset-ii) | 0x72 |
| Dungeon assets | [Dungeon Tileset II - Extended](https://nijikokun.itch.io/dungeontileset-ii-extended) | nijikokun |
| Dungeon assets | [0x72 Dungeon Tileset 2 Stairs Extension](https://keymaster777.itch.io/0x72-dungeon-tileset-2-stairs-extension) | keymaster777 |
| Forest assets | [Pixel Art Forest Asset Pack](https://zedpxl.itch.io/pixelart-forest-asset-pack) | zedpxl |
| Item icons, equipment & weapons | [Pixel Art Icon Pack - RPG](https://cainos.itch.io/pixel-art-icon-pack-rpg) | Cainos |
| Menu Background | [pixel art game level background, forest, road to the castle, clouds. 8bit retro arcade game. vector illustration ](https://stock.adobe.com/images/pixel-art-game-level-background-forest-road-to-the-castle-clouds-8bit-retro-arcade-game-vector-illustration/1114790643?promoid=XKMMH7MW&xProduct=&mv=other&mv2=ahome&xProductLocation=&x-product=AdobeHome%2F2.0&x-product-location=Search%3Aasset%3AAdobe+Stock+assets%2F3.8.6&as_channel=adobe_apps&as_campclass=brand&as_source=AdobeHome&as_camptype=app&as_content=Search%3Aasset%3AAdobe+Stock+assets) | hiten666 |
| Dialogue Asset | [Pixel art wooden signs. Old road guidepost pointer, 8 bit wood style banner and app interface frames vector template set ](https://stock.adobe.com/images/pixel-art-wooden-signs-old-road-guidepost-pointer-8-bit-wood-style-banner-and-app-interface-frames-vector-template-set/601797629?promoid=XKMMH7MW&xProduct=&mv=other&mv2=ahome&xProductLocation=&x-product=AdobeHome%2F2.0&x-product-location=Search%3Aasset%3AAdobe+Stock+assets%2F3.8.6&as_channel=adobe_apps&as_campclass=brand&as_source=AdobeHome&as_camptype=app&as_content=Search%3Aasset%3AAdobe+Stock+assets) | WinWin |
| Forest assets | [Pixelated wooden signpost icons, Pixel art wooden signs, arrows, and boards, Wood direction signs, set of wooden pixel signs, 8 bit, wooden board, game development, shadow.](https://www.adobe.com/files/libraries/urn:aaid:sc:VA6C2:43e8a2a8-428a-4fb5-95ed-00d5ef310cbf/03913105-40be-4aa1-a387-35045c5bafac) | From Adobe Stock |
| Forest assets | [Retro Pixel Art Wood Texture Background Board](https://www.adobe.com/files/libraries/urn:aaid:sc:VA6C2:43e8a2a8-428a-4fb5-95ed-00d5ef310cbf/1a230519-b143-4d90-bf25-4b4a84789870) | From Adobe Stock |
| Music | [Journey Awaits (rmx)](https://opengameart.org/content/journey-awaits-rmx) | Bo Jingles |
| Music | [Running Out of Time (looping)](https://opengameart.org/content/running-out-of-time-looping) | Eric Matyas |
| Music | [Three Western Desert-like Tracks](https://opengameart.org/content/three-western-desert-like-tracks) | Bockanator |
| Sound effects | [Free UI Click Sound Pack](https://assetstore.unity.com/packages/audio/sound-fx/free-ui-click-sound-pack-244644) | SwishSwoosh |
| Animations | [Free pixel art effect library](https://pixelfx.io/effects/) | PixelFx Studio |
| Shields | [Shield Pack #1](https://tekilor.itch.io/pixel-shield-pack-1) | Tekila |

All third-party assets belong to their respective creators and are used according to their applicable licenses.

**Note on Assets:** To respect third-party licensing and redistribution terms, raw third-party asset folders (`Downloaded_Assets`, `Free UI Click Sound Effects Pack`, `Icons`, `Items`, and `Sound`) are excluded from this repository via `.gitignore`.
