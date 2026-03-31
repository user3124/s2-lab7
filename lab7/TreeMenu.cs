using System;
using System.Linq;

namespace lab7 {
  using System;

  public class TreeMenu {
    // BinaryTree<T> позволяет создавать дерево для int, float, string
    // Для примера используем int
    private BinaryTree<int> _tree = new BinaryTree<int>();

    public void Show() {
      while (true) {
        Console.Clear();
        Console.WriteLine("  [ Меню бинарного дерева ]  ");
        Console.WriteLine("[1] Добавить узел");
        Console.WriteLine("[2] Удалить узел");
        Console.WriteLine("[3] Найти узел");
        Console.WriteLine("[4] Обход в порядке In-Order");
        Console.WriteLine("[5] Обратный обход");
        Console.WriteLine("[0] Выйти");
        Console.Write("Выбор: ");
        string input = Console.ReadLine();

        switch (input) {
          case "1":
            Console.Write("Введите значение для добавления: ");
            int valAdd = int.Parse(Console.ReadLine());
            _tree.Add(valAdd);
            break;
          case "2":
            Console.Write("Введите значение для удаления: ");
            int valRemove = int.Parse(Console.ReadLine());
            _tree.Remove(valRemove);
            break;
          case "3":
            Console.Write("Введите значение для поиска: ");
            int valFind = int.Parse(Console.ReadLine());
            bool found = _tree.Contains(valFind);
            Console.WriteLine(found ? "Найдено!" : "Не найдено");
            Console.ReadKey();
            break;
          case "4":
            Console.WriteLine("Элементы дерева (In-Order):");
            foreach (var v in _tree.InOrderTraversal())
              Console.Write(v + " ");
            Console.ReadKey();
            break;
          case "5":
            Console.WriteLine("Элементы дерева (Обратный порядок):");
            var list = _tree.InOrderTraversal();
            foreach (var v in list.Reverse())
              Console.Write(v + " ");
            Console.ReadKey();
            break;
          case "0":
            return;
        }
      }
    }
  }
}
