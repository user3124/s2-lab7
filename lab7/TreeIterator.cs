using System;
using System.Collections;
using System.Collections.Generic;

namespace lab7 {
  public class TreeIterator<T> : IEnumerator<T> where T : IComparable<T> {
    private TreeNode<T> _root;
    private TreeNode<T> _current;
    private bool _started;

    public TreeIterator(TreeNode<T> root) {
      _root = root;
      Reset();
    }

    public T Current => _current != null ? _current.Value : default;
    object IEnumerator.Current => Current;

    // Итераторы для прямого и обратного обхода дерева
    public bool MoveNext() {
      if (!_started) {
        _current = _root;
        if (_current == null) return false;
        while (_current.Left != null) _current = _current.Left;
        _started = true;
        return true;
      }
      _current = Next(_current);
      return _current != null;
    }

    public bool MovePrevious() {
      if (!_started) {
        _current = _root;
        if (_current == null) return false;
        while (_current.Right != null) _current = _current.Right;
        _started = true;
        return true;
      }
      _current = Previous(_current);
      return _current != null;
    }

    public void Reset() {
      _current = null;
      _started = false;
    }

    public static TreeIterator<T> operator ++(TreeIterator<T> iter) {
      iter.MoveNext();
      return iter;
    }

    public static TreeIterator<T> operator --(TreeIterator<T> iter) {
      iter.MovePrevious();
      return iter;
    }

    // Конкретный алгоритм поиска следующего узла для прямого обхода
    public TreeNode<T> Next(TreeNode<T> node) {
      if (node.Right != null) {
        TreeNode<T> temp = node.Right;
        while (temp.Left != null) temp = temp.Left;
        return temp;
      }
      TreeNode<T> parent = node.Parent;
      while (parent != null && node == parent.Right) {
        node = parent;
        parent = parent.Parent;
      }
      return parent;
    }

    // Алгоритм поиска предыдущего узла для обратного обхода
    public TreeNode<T> Previous(TreeNode<T> node) {
      if (node.Left != null) {
        TreeNode<T> temp = node.Left;
        while (temp.Right != null) temp = temp.Right;
        return temp;
      }
      TreeNode<T> parent = node.Parent;
      while (parent != null && node == parent.Left) {
        node = parent;
        parent = parent.Parent;
      }
      return parent;
    }

    public void Dispose() { }
  }
}
