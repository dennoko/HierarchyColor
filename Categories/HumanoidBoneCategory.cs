using HierarchyColor.Core;
using UnityEngine;

namespace HierarchyColor.Categories
{
    /// <summary>
    /// ヒューマノイドボーンカテゴリ
    /// Animatorで定義されたヒューマノイドボーンを検出
    /// </summary>
    public class HumanoidBoneCategory : IHierarchyCategory
    {
        public string Name => "Humanoid Bone";
        
        // 最高優先度
        public int Priority => 100;
        
        // オレンジ色（目立つ色）
        public Color IconColor => new Color(1f, 0.584f, 0f, 1f); // #FF9500

        public bool Matches(GameObject gameObject)
        {
            if (gameObject == null)
                return false;

            // Animatorで定義されたボーン、またはボーン名パターンにマッチ
            return HierarchyColorCache.IsHumanoidBone(gameObject.transform) ||
                   BoneNameMatcher.IsHumanoidBoneName(gameObject.name);
        }
    }
}
