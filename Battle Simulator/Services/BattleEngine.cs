using battle_simulator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battle_Simulator
{
    /// <summary>
    /// Manages the turn-based combat loop, player actions, enemy AI responses, and battle logging.
    /// </summary>
    public static class BattleEngine
    {
        public static void StartBattle(List<Character> characters)
        {
            if (characters == null || characters.Count == 0)
            {
                Console.WriteLine("No characters available for battle.");
                return;
            }

            Console.WriteLine("\n--- Select your Fighter ---");
            for (int i = 0; i < characters.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {characters[i].Name} ({characters[i].Type}) - HP: {characters[i].MaxHealth}, ATK: {characters[i].AttackPower}, DEF: {characters[i].Defence}");
            }

            Console.Write("Enter the number of your chosen fighter: ");
            if (!int.TryParse(Console.ReadLine(), out int Choice) || Choice < 1 || Choice > characters.Count)
            {
                Console.WriteLine("Invalid choice. Please select a valid character number.");
                return;
            }

            Character player = characters[Choice - 1];
            player.Health = player.MaxHealth; // Reset health for battle
            player.IsDefending = false; // Reset defending status

            // use CharacterFactory to instantiate the enemy opponent without hardcoding subclass constructors
            Character enemy = CharacterFactory.CreateCharacter("Knight", 999, "Dark Warden", 100, 18, 8); // Example enemy
            BattleLogger.Log($"=== BATTLE STARTED: {player.Name} ({player.Type}) VS. {enemy.Name} ===");

            while (player.Health > 0 && enemy.Health > 0)
            {
                Console.WriteLine($"\n{player.Name}: {player.Health}/{player.MaxHealth} HP | {enemy.Name}: {enemy.Health}/{enemy.MaxHealth} HP");
                Console.WriteLine("1. Attack");
                Console.WriteLine("2. Defend");
                Console.WriteLine("3. Use special ability");
                Console.WriteLine("4. View character Info");
                Console.WriteLine("5. Exit Battle");
                Console.Write("Choose your action: ");
                string action = Console.ReadLine();

                if (action == "1")
                {
                    int dmg = player.Attack(enemy);
                    string msg = $"{player.Name} attacks {enemy.Name} for {dmg} damage.";
                    Console.WriteLine(msg);
                    BattleLogger.Log(msg);
                }
                else if (action == "2")
                {
                    player.IsDefending = true;
                    string msg = $"{player.Name} defends and braces for the next attack!.";
                    Console.WriteLine(msg);
                    BattleLogger.Log(msg);
                }
                else if (action == "3")
                {
                    // Polymorphic call: executes the selected subclass's unique special ability at runtime
                    string msg = player.UseSpecialAbility(enemy);
                    Console.WriteLine(msg);
                    BattleLogger.Log(msg);
                }
                else if (action == "4")
                {
                    Console.WriteLine($"{player.Name} ({player.Type}) | HP: {player.Health}/{player.MaxHealth} | ATK: {player.AttackPower} | DEF: {player.Defence}");
                    continue; // Skip enemy turn to allow player to view info
                }
                else if (action == "5")
                {
                    Console.WriteLine("You retreated from battle!");
                    BattleLogger.Log($"{player.Name} quit the battle.");
                    return;
                }
                else
                {
                    Console.WriteLine("Invalid action. Please choose again.");
                    continue; // Skip enemy turn due to invalid input
                }

                // Enemy counter attack if still alive after player's turn
                if (enemy.Health > 0)
                {
                    int enemyDmg = enemy.Attack(player);
                    string enemyMsg = $"{enemy.Name} attacks {player.Name} for {enemyDmg} damage.";
                    Console.WriteLine(enemyMsg);
                    BattleLogger.Log(enemyMsg);
                }
            }
            string outcome = player.Health > 0 ? $"Victory! {player.Name} has defeated {enemy.Name}!" : $"Defeat! {enemy.Name} has defeated {player.Name}.";

            Console.WriteLine($"\n{outcome}");
            BattleLogger.Log($"=== BATTLE ENDED: {outcome} ===");
        }
    }
}
