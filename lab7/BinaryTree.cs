using System;
using System.Collections;
using System.Collections.Generic;

namespace lab7 {
  // Обобщенный класс-коллекция для бинарного дерева
  public class BinaryTree<T> : IEnumerable<T> where T : IComparable<T> {
    private TreeNode<T> _root;

    public BinaryTree() { _root = null; }

    public void Add(T value) {
      if (_root == null) {
        _root = new TreeNode<T>(value);
        return;
      }
      AddNode(_root, value);
    }

    private void AddNode(TreeNode<T> current, T value) {
      if (value.CompareTo(current.Value) < 0) {
        if (current.Left == null) {
          current.Left = new TreeNode<T>(value) { Parent = current };
        } else AddNode(current.Left, value);
      } else {
        if (current.Right == null) {
          current.Right = new TreeNode<T>(value) { Parent = current };
        } else AddNode(current.Right, value);
      }
    }

    public bool Contains(T value) => FindNode(_root, value) != null;

    private TreeNode<T> FindNode(TreeNode<T> current, T value) {
      if (current == null) return null;
      int cmp = value.CompareTo(current.Value);
      if (cmp == 0) return current;
      if (cmp < 0) return FindNode(current.Left, value);
      return FindNode(current.Right, value);
    }

    public void Remove(T value) => _root = RemoveNode(_root, value);

    private TreeNode<T> RemoveNode(TreeNode<T> current, T value) {
      if (current == null) return null;
      int cmp = value.CompareTo(current.Value);
      if (cmp < 0) current.Left = RemoveNode(current.Left, value);
      else if (cmp > 0) current.Right = RemoveNode(current.Right, value);
      else {
        if (current.Left == null) return current.Right;
        if (current.Right == null) return current.Left;
        current.Value = MinValue(current.Right);
        current.Right = RemoveNode(current.Right, current.Value);
      }
      return current;
    }

    private T MinValue(TreeNode<T> node) {
      TreeNode<T> current = node;
      while (current.Left != null) current = current.Left;
      return current.Value;
    }

    public TreeIterator<T> GetIterator() => new TreeIterator<T>(_root);

    public IEnumerator<T> GetEnumerator() => new TreeIterator<T>(_root);
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // Внешний лямбда-итератор (In-order)
    public IEnumerable<T> InOrderTraversal() {
      List<T> result = new List<T>();
      Action<TreeNode<T>> traverse = null;
      traverse = node =>
      {
        if (node == null) return;
        traverse(node.Left);
        result.Add(node.Value);
        traverse(node.Right);
      };
      traverse(_root);
      return result;
    }
  }
}
