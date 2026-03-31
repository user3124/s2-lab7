using System;

namespace lab7 {
  public class TreeNode<T> where T : IComparable<T> {
    public T Value { get; set; }
    public TreeNode<T> Left { get; set; }
    public TreeNode<T> Right { get; set; }
    public TreeNode<T> Parent { get; set; }

    public TreeNode(T value) {
      Value = value;
      Left = null;
      Right = null;
      Parent = null;
    }
  }
}
