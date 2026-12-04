using System;
using System.Runtime.InteropServices;

namespace BasicProgram3
{
    record Option(string ID, string Text, Action CallBack)
    {
        public string ID { get; init; } = ID;
        public string Text { get; init; } = Text;
        public Action CallBack { get; init; } = CallBack;
    }

    class Menu
    {
        private readonly Dictionary<string, Option> _menuActions;
        private readonly List<Option> _optionsList;

        private const string Reset = "\u001b[0m";
        private const string BgWhite = "\u001b[47m";
        private const string FgBlack = "\u001b[30m";
        private const string FgCyan = "\u001b[36m";

        public Menu(List<string> menuNameActions, List<Action> menuActions)
        {
            _menuActions = new Dictionary<string, Option>();
            _optionsList = new List<Option>();

            if (menuNameActions.Count != menuActions.Count)
                throw new ArgumentException("Параметры меню переданы некорректно.");

            for (int i = 0; i < menuNameActions.Count; i++)
            {
                string ID = (i + 1).ToString();
                var option = new Option(ID, menuNameActions[i], menuActions[i]);
                _menuActions.Add(ID, option);
                _optionsList.Add(option);
            }
        }

        public void StartMenu()
        {
            int selectedIndex = 0;
            ConsoleKey key;

            do
            {
                Console.Clear();
                Console.WriteLine($"----- Меню -----\n");

                for (int i = 0; i < _optionsList.Count; i++)
                {
                    if (i == selectedIndex)
                    {
                        Console.WriteLine($"\t{BgWhite}{FgBlack} > {_optionsList[i].ID}. {_optionsList[i].Text} {Reset}");
                    }
                    else
                    {
                        Console.WriteLine($"\t   {_optionsList[i].ID}. {_optionsList[i].Text}");
                    }
                }

                Console.Write("\nУправление: ↑ ↓ — выбор, Enter — подтвердить");

                key = Console.ReadKey(true).Key;

                if (key == ConsoleKey.UpArrow)
                    selectedIndex = (selectedIndex - 1 + _optionsList.Count) % _optionsList.Count;
                else if (key == ConsoleKey.DownArrow)
                    selectedIndex = (selectedIndex + 1) % _optionsList.Count;

            } while (key != ConsoleKey.Enter);

            _optionsList[selectedIndex].CallBack.Invoke();
        }
    }
}