using UnityEngine;

namespace HierarchyColor
{
    /// <summary>
    /// ヒエラルキーカテゴリの共通インターフェース
    /// 新しいカテゴリを追加する場合はこのインターフェースを実装する
    /// </summary>
    public interface IHierarchyCategory
    {
        /// <summary>
        /// カテゴリ名
        /// </summary>
        string Name { get; }

        /// <summary>
        /// 優先度（高いほど優先）
        /// </summary>
        int Priority { get; }

        /// <summary>
        /// アイコンの色
        /// </summary>
        Color IconColor { get; }

        /// <summary>
        /// 指定したGameObjectがこのカテゴリに該当するかどうか
        /// </summary>
        bool Matches(GameObject gameObject);
    }
}
