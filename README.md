# # Game Character & Battle System (CET2007)

A C# console-based turn-based RPG character management and battle simulator built using Object-Oriented Programming (OOP) principles, the Factory design pattern, JSON data persistence, file logging, and MSTest unit testing.

## Features
- *Character Classes & Special Abilities:* Play as a Knight, Assassin, Archer, or Mage, each with unique stats and special abilities.
- *Turn-Based Combat Engine:* Fight against an enemy opponent with options to attack, defend, use a special ability, or exit combat.
- *Character Management:* View all characters, search by name or ID using a manual linear search, and sort characters by health or name using manual bubble sort algorithms.
- *Data Persistence & Logging:* Automatically saves and loads character rosters via JSON (characters.json) and logs every combat action to battle_log.txt.
- *Unit Testing:* Includes an MSTest suite (Battle_Simulator.tests) covering character creation, combat mechanics, searching, and sorting.

## Project Structure
text
```
Battle_Simulator/
|-- Interfaces/
│   +-- IAbilityUser.cs          # Contract for character special abilities
|-- Models/
│   |-- Character.cs             # Abstract base class for all characters
│   |-- Knight.cs                # Knight subclass (Heavy Strike ability)
│   |-- Assassin.cs              # Assassin subclass (Backstab ability)
│   |-- Archer.cs                # Archer subclass (Piercing Shot ability)
│   +--  Mage.cs                  # Mage subclass (Arcane Heal ability)
|-- Services/
│   |-- BattleEngine.cs          # Turn-based combat loop
│   |-- BattleLogger.cs          # Appends battle events to battle_log.txt
│   |-- CharacterFactory.cs      # Factory pattern for instantiating characters
│   |-- CharacterRepository.cs   # JSON serialization and deserialization
│   +--  CharacterService.cs      # Manual linear search and bubble sort methods
|-- UI/
│   +--  GameTitle.cs             # Console title banner
+--  Program.cs                   # Main application entry point and menu

Battle_Simulator.tests/          # MSTest unit test project
```

## How to Run
1. Open the solution (.sln) in *Visual Studio 2026*.
2. Set Battle_Simulator as the startup project and press *F5* (or Ctrl + F5) to run the console application.
3. To run the unit tests, open *Test Explorer* (Test > Test Explorer) and click *Run All Tests*.

## Design Pattern & OOP Justification

### Design Pattern: Factory Pattern (CharacterFactory)
For my design pattern, I used the *Factory Pattern* through the CharacterFactory class (CreateCharacter). Rather than instantiating Knight, Mage, Archer, or Assassin directly inside BattleEngine and CharacterRepository, the program passes a character type string and the character's stats into the factory, which returns a Character object. This keeps all object creation in one place, provides a safe default (Knight) if an invalid character type is passed in, and makes it much easier to add new character classes in the future without having to rewrite the battle logic.

### Object-Oriented Programming (OOP) Principles
- **Inheritance & Abstraction:** I made Character.cs an abstract base class to hold all the common properties (Id, Name, Type, Health, MaxHealth, AttackPower, Defence, IsDefending) and shared methods like Attack. The four subclasses (Knight, Assassin, Archer, and Mage) inherit from Character.cs, which avoids repeating the same fields and attack code across four separate files.
- **Polymorphism & Interfaces:** Character.cs implements the IAbilityUser interface so that every character is guaranteed to have a UseSpecialAbility(Character target) method. Each subclass overrides this method to do something unique—Knight, Assassin, and Archer deal extra attack damage, while Mage heals itself up to MaxHealth. During combat, BattleEngine.cs simply calls player.UseSpecialAbility(enemy) on the base Character object, and C# automatically runs the right version for whichever character class the player picked.
- **Encapsulation & Separation of Concerns:** Instead of putting everything into Program.cs, I split the system into separate classes with clear responsibilities. BattleEngine.cs controls the turn-based combat loop, CharacterService.cs handles the manual linear search (ManualLinearSearch) and bubble sorts (ManualBubbleSortByHealth, ManualBubbleSortByName), CharacterRepository manages loading and saving the JSON data, and BattleLogger.cs keeps the battle_log.txt file path private while writing battle events to the log file.
